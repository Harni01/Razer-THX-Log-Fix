using System;using System.IO;using System.Linq;
class BackupTests{
 static void Expect(bool a){if(!a)throw new Exception("Testfehler");}
 static void Reject(Action a){try{a();}catch(Exception e){Console.WriteLine("OK blockiert: "+e.Message);return;}throw new Exception("Nicht blockiert");}
 static string Backup(string root,string mode){
  var slot=Archive.Slot(root,mode);var d=Archive.Data(slot);Directory.CreateDirectory(d);
  File.WriteAllText(Path.Combine(d,"CURRENT"),"MANIFEST-000001\n");
  File.WriteAllBytes(Path.Combine(d,"MANIFEST-000001"),new byte[62]);
  File.WriteAllBytes(Path.Combine(d,"000002.log"),new byte[41962]);
  Archive.Seal(slot,Archive.Digest(d,delegate{}));return slot;
 }
 static void Run(){
  var work=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"demo-"+Guid.NewGuid().ToString("N"));var vault=Path.Combine(work,"Sicherungen");
  string keep=Backup(vault,"VorRestore"),remove=Backup(vault,"VorBereinigung"),external=Backup(work,"VorBereinigung");
  string live=Archive.Data(Backup(work,"Kopie"));var d=new Database(live,vault,()=>true);
  int skipped=0;Expect(Snapshot.List(d,out skipped).Count==2);var entry=Snapshot.Read(d,remove);
  Reject(()=>Snapshot.Read(d,external));Reject(()=>Snapshot.Read(d,live));
  var other=Path.Combine(remove,"extra.txt");File.WriteAllText(other,"test");Reject(()=>entry.Remove(d));File.Delete(other);
  string f=Path.Combine(Archive.Data(remove),"000002.log");byte[] bytes=File.ReadAllBytes(f);bytes[12]=1;File.WriteAllBytes(f,bytes);
  Reject(()=>entry.Remove(d));Expect(Directory.GetFiles(Archive.Data(remove)).Length==3);
  bytes[12]=0;File.WriteAllBytes(f,bytes);var manifest=Path.Combine(remove,"THX-SHA256.txt");var prior=File.ReadAllBytes(manifest);
  File.AppendAllText(manifest,"\r\n");Reject(()=>entry.Remove(d));File.WriteAllBytes(manifest,prior);
  Expect(Snapshot.Read(d,remove).Fingerprint==entry.Fingerprint);
  Console.WriteLine(entry.Remove(d));Expect(!Directory.Exists(remove));Expect(Snapshot.List(d,out skipped).Count==1);
  Archive.Verify(keep,delegate{});Archive.Verify(external,delegate{});Archive.Verify(Path.GetDirectoryName(live),delegate{});
  Snapshot.Read(d,keep).Remove(d);Expect(Snapshot.List(d,out skipped).Count==0);Console.WriteLine("OK empty, untouched live, neighbour and outside.");
 }

 static void Frame(string path,byte[] b){
  var method=typeof(Slim).GetMethod("Frame",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static);
  method.Invoke(null,new object[]{path,b});
 }
 static byte[] Hex(string text){return Enumerable.Range(0,text.Length/2).Select(i=>Convert.ToByte(text.Substring(i*2,2),16)).ToArray();}
 static string BE(string text){return Archive.Hex(System.Text.Encoding.BigEndianUnicode.GetBytes(text));}
 static void TestDatabase(){
  string work=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"demo-"+Guid.NewGuid().ToString("N"));
  string path=Path.Combine(work,"live"), vault=Path.Combine(work,"private","vault");
  Directory.CreateDirectory(path);
  File.WriteAllText(Path.Combine(path,"CURRENT"),"MANIFEST-000001\n");
  Frame(Path.Combine(path,"MANIFEST-000001"),Hex("01086964625f636d7031020203030400"));
  var prefix="00000000C918"+BE("https_apps.razer.com_0@1");
  var rows=new[]{
   new[]{prefix+"07"+BE("rzrLogs"),"01"},new[]{"00010000320100",BE("logs")},
   new[]{prefix+"03"+BE("rzr"),"02"},new[]{"00020000320100",BE("auth")},
   new[]{"0000000000","01"},new[]{"0000000002","02"},new[]{"00010000320107","01"},
   new[]{"0002010101",BE("dummy")},new[]{"0002010201","01"},new[]{"0001010101",BE("remove me")}
  };
  using(var stream=new MemoryStream())using(var w=new BinaryWriter(stream)){
   w.Write((long)1);w.Write(rows.Length);
   foreach(var row in rows){
    w.Write((byte)1);
    foreach(var field in row){var b=Hex(field);Expect(b.Length<128);w.Write((byte)b.Length);w.Write(b);}
   }
   Frame(Path.Combine(path,"000002.log"),stream.ToArray());
  }
  var original=Slim.Load(path);Expect(original.LogRows==1);
  var before=Archive.Digest(path,delegate{});
  var db=new Database(path,vault,()=>false);
  Reject(()=>new Database(path,vault,()=>true).Clean());
  db.Clean();var clean=Slim.Load(path);original.Match(clean);Expect(clean.LogRows==0);
  var slot=db.LastBackup;Archive.Verify(slot,delegate{});
  Reject(()=>db.Clean());
  db.Restore(slot);Expect(before.SequenceEqual(Archive.Digest(path,delegate{})));
  Console.WriteLine("OK synthetic database cleanup, preserved keys, verified backup, exact restore.");
 }
 static int Main(){
  try{Run();TestDatabase();return 0;}catch(Exception e){Console.Error.WriteLine(e);return 1;}
 }
}
