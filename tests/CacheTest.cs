using System;
using System.IO;
using System.Linq;
using System.Text;

class CacheTest {
    static void Check(bool yes,string msg){if(!yes)throw new Exception(msg);Console.WriteLine("OK "+msg);}
    static void Block(Action a,string msg){
        try{a();}catch(InvalidOperationException){Console.WriteLine("OK blocked "+msg);return;}
        throw new Exception("Protection missing: "+msg);
    }
    static string Sum(string file){return Fix.Hash(File.ReadAllBytes(file));}
    static string All(string dir){
        return String.Join("|",Directory.GetFiles(dir,"*",SearchOption.AllDirectories).OrderBy(f=>f).Select(Sum));
    }
    [STAThread] static int Main(string[] args){
        try{Run(args);return 0;}catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
    static void Run(string[] args){
        if(args.Length<1)throw new ArgumentException("Supply an isolated original cache fixture.");
        string fixture=Path.GetFullPath(args[0]);
        string work=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"fixture-"+Guid.NewGuid().ToString("N").Substring(0,12));
        var cache=Path.Combine(work,"cache");Directory.CreateDirectory(cache);
        Encoding latin=Encoding.GetEncoding(28591);
        string index=latin.GetString(File.ReadAllBytes(Path.Combine(fixture,"index.txt")));
        foreach(string src in Directory.GetDirectories(fixture)){
            string id=Guid.NewGuid().ToString("D");
            index=index.Replace(Guid.Parse(Path.GetFileName(src)).ToString("D"),id);
            string dest=Path.Combine(cache,id);
            Directory.CreateDirectory(dest);
            foreach(string file in Directory.GetFiles(src)){
                string name=Path.GetFileName(file);
                if(System.Text.RegularExpressions.Regex.IsMatch(name,"^[a-f0-9]{16}_[01]$"))
                    File.Copy(file,Path.Combine(dest,name));
            }
        }
        string ip=Path.Combine(cache,"index.txt");
        File.WriteAllBytes(ip,latin.GetBytes(index));
        string backup=Path.Combine(work,"filter");
        Lang.Load(Path.Combine(work,"language.txt"),"en");
        var fix=new Fix(cache,backup,()=>false);
        Check(fix.Inspect(delegate{})==0,"random folder IDs");
        string[] main=Directory.GetFiles(cache,"*_0",SearchOption.AllDirectories).OrderBy(x=>x).ToArray();
        var legacy=Path.Combine(work,"legacy");Directory.CreateDirectory(legacy);
        foreach(var file in main)File.Copy(file,Path.Combine(legacy,Path.GetFileName(file)+".bak"));
        var original=main.Select(Sum).ToArray();var before=All(cache);
        Block(()=>new Fix(cache,backup,()=>true).ChangeMode(true),"audio process");
        var buf=File.ReadAllBytes(main[0]);buf[600]^=1;File.WriteAllBytes(main[0],buf);
        Block(()=>fix.ChangeMode(true),"corrupt script");
        buf[600]^=1;File.WriteAllBytes(main[0],buf);
        File.WriteAllBytes(ip,latin.GetBytes(index.Replace("sophie/","otherx/")));
        Block(()=>fix.ChangeMode(true),"unknown index");
        File.WriteAllBytes(ip,latin.GetBytes(index));
        Check(All(cache)==before&&!fix.HasBackup(),"no writes after rejection");
        fix.Save();fix.VerifyBackup();
        int calls=0;
        BlockOrFail(new Fix(cache,backup,()=>++calls==5));
        Check(All(cache)==before,"rollback after interruption");
        fix.ChangeMode(true);Check(fix.Inspect(delegate{})==5,"all five active");
        var after=All(cache);
        var recovered=new Fix(cache,Path.Combine(work,"recovered"),()=>false);
        recovered.Save();recovered.VerifyBackup();
        Check(All(cache)==after,"reconstruct verified originals without changing cache");
        if(args.Length==2){
            Check(LanguageTests.Main(new[]{cache,backup,args[1]})==0,"bilingual UI on active fixture");
        }
        string oldContents=All(legacy);
        var imported=new Fix(cache,Path.Combine(work,"imported"),()=>false,legacy);
        Check(imported.Save()==Fix.BackupResult.Imported&&imported.HasBackup(),"legacy backup import");
        Check(All(legacy)==oldContents&&All(cache)==after,"legacy and active files unchanged");
        // A bad old response must not be trusted. Recover that script from the verified cache.
        var brokenOld=Directory.GetFiles(legacy)[0];
        File.AppendAllText(brokenOld,"bad");
        var mixed=new Fix(cache,Path.Combine(work,"mixed"),()=>false,legacy);
        Check(mixed.Save()==Fix.BackupResult.Recovered&&mixed.HasBackup(),"corrupt old source fallback");
        if(args.Length==2){
            LanguageTests.TestRecovery(work,cache,legacy,backup,args[1]);
            Check(All(cache)==after,"UI recovery leaves active cache untouched");
        }
        string sample=Directory.GetFiles(backup)[0];
        File.AppendAllText(sample,"bad");
        Block(()=>fix.ChangeMode(false),"corrupt backup");Check(All(cache)==after,"no partial restore");
        recovered.ChangeMode(false);
        Check(main.Select(Sum).SequenceEqual(original),"byte identical original responses");
        recovered.ChangeMode(true);recovered.ChangeMode(false);
        Check(main.Select(Sum).SequenceEqual(original),"round trip without compiled cache");
        Console.WriteLine("Temporary private fixture: "+work);
    }
    static void BlockOrFail(Fix f){
        try{f.ChangeMode(true);}catch(Exception e){if(e.Message.Contains("rolled back"))return;throw;}
        throw new Exception("Interruption missed");
    }
}
