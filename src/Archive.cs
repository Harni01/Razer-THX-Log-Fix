using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.Threading;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

internal class Archive {
    internal static void Require(bool ok,string msg) { if(!ok)throw new InvalidDataException(msg); }
    internal static void Safe(string path) {
        string p=Path.GetFullPath(path);
        Require(!p.StartsWith(@"\\") && new DriveInfo(Path.GetPathRoot(p)).DriveType==DriveType.Fixed,Lang.Get("Bitte ein lokales, festes Laufwerk auswählen."));
        for(;p!=null;p=Path.GetDirectoryName(p))
            if(Directory.Exists(p)||File.Exists(p))Require((File.GetAttributes(p)&FileAttributes.ReparsePoint)==0,Lang.Get("Verlinkte Ordner oder Dateien sind gesperrt."));
    }
    internal static bool ValidName(string f) {
        return Regex.IsMatch(f,@"\A(?:[0-9]{6,12}\.(?:log|ldb)|CURRENT|LOCK|LOG|LOG\.old|MANIFEST-[0-9]{6,12})\z",RegexOptions.CultureInvariant);
    }
    internal static FileInfo[] List(string dir) {
        Safe(dir);
        var d=new DirectoryInfo(dir);
        Require(d.Exists && d.GetDirectories().Length==0,Lang.Get("Unerwarteter Datenbankordner."));
        var files=d.GetFiles();
        Require(files.Length>1 && files.All(a=>ValidName(a.Name)&&(a.Attributes&FileAttributes.ReparsePoint)==0),Lang.Get("Fremde Datei oder Verknüpfung in der Datenbank."));
        return files.OrderBy(a=>a.Name,StringComparer.Ordinal).ToArray();
    }
    internal static string Hex(byte[] b) {return BitConverter.ToString(b).Replace("-","");}
    internal static string[] Digest(string dir,Action<string> progress) {
        var files=List(dir);int n=files.Length,done=0;string[] sums=new string[n];
        long total=files.Sum(a=>a.Length),count=0;
        var opt=new ParallelOptions{MaxDegreeOfParallelism=4};
        Parallel.For(0,n,opt,delegate(int i){
            var f=files[i];
            using(var h=new SHA256Cng())
            using(var s=new FileStream(f.FullName,FileMode.Open,FileAccess.Read,FileShare.Read,131072,FileOptions.SequentialScan)){
                sums[i]=Hex(h.ComputeHash(s))+" "+f.Length+" "+f.Name;
            }
            long b=Interlocked.Add(ref count,f.Length);
            if(Interlocked.Increment(ref done)%200==0)progress(Lang.Get("Prüfsummen   ")+(100*b/Math.Max(1L,total))+" %");
        });
        return sums;
    }
    internal static void Same(FileInfo[] before,string path) {
        var after=List(path);
        Require(after.Length==before.Length,Lang.Get("Dateibestand verändert."));
        for(int i=0;i<after.Length;i++)
            Require(before[i].Name==after[i].Name && before[i].Length==after[i].Length &&
                before[i].LastWriteTimeUtc==after[i].LastWriteTimeUtc,Lang.Get("Die Datenbank wurde zwischenzeitlich geändert."));
    }
    internal static string Data(string slot){return Path.Combine(slot,"Daten");}
    internal static string Slot(string root, string kind){
        Safe(root);
        string dest=Path.Combine(root,"THX-"+kind+"-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,5));
        Require(!Directory.Exists(dest)&&dest.Length<205,Lang.Get("Pfad zu lang oder belegt."));
        Directory.CreateDirectory(dest);return dest;
    }
    internal static void Seal(string slot,string[] lines) {
        using(var f=new FileStream(Path.Combine(slot,"THX-SHA256.txt"),FileMode.CreateNew,FileAccess.Write,FileShare.None)){
            var b=Encoding.ASCII.GetBytes(String.Join("\r\n",lines)+"\r\n");f.Write(b,0,b.Length);f.Flush(true);
        }
    }
    internal static void Verify(string slot, Action<string> progress) {
        string manifest=Path.Combine(slot,"THX-SHA256.txt");
        Safe(manifest);
        Require(File.Exists(manifest)&&new FileInfo(manifest).Length<=32000000,Lang.Get("Keine gültige THX-Sicherung ausgewählt."));
        var expected=File.ReadAllLines(manifest,Encoding.ASCII);
        var actual=Digest(Data(slot),progress);
        Require(expected.SequenceEqual(actual),Lang.Get("Sicherung beschädigt oder verändert. Vorgang abgebrochen."));
    }
    internal static void CopySet(string src,string dest,Action<string> progress){
        var files=List(src);Safe(dest);
        Require(!Directory.Exists(dest),Lang.Get("Ziel existiert bereits."));
        long total=files.Sum(f=>f.Length);
        Require(new DriveInfo(Path.GetPathRoot(dest)).AvailableFreeSpace>total+268435456L,Lang.Get("Zu wenig freier Speicher für eine vollständige Kopie."));
        Directory.CreateDirectory(dest);int n=0;
        foreach(var f in files){
            File.Copy(f.FullName,Path.Combine(dest,f.Name),false);
            if(++n%200==0)progress(Lang.Get("Kopiere Dateien   ")+(100*n/files.Length)+" %");
        }
        Same(files,src);
    }
}
