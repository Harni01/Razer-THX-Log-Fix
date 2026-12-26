using System;
using System.Text.RegularExpressions;
using System.IO;
using System.Diagnostics;
using System.Text;
using System.Linq;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.Threading;
using System.Drawing;
using System.Windows.Forms;
using System.Reflection;
[assembly: AssemblyTitle("Razer THX Log Fix")]
[assembly: AssemblyDescription("THX Spatial Audio · Community utility / Community-Hilfsprogramm")]

internal sealed class Part {
    readonly string label;
    internal string Name {get{return Lang.Get(label);}}
    internal readonly string Route, Original, Filtered;
    internal Part(string title, string route, string original, string filtered) {
        label=title; Route=route; Original=original; Filtered=filtered;
    }
}

internal sealed class Fix {
    // SHA-256 covers only the JavaScript payload. Cache headers and response metadata vary by PC.
    internal static readonly Part[] Parts = {
        new Part("THX Spatial Audio","sophie",
            "73f4776b2deb984b9c40537ee053a6c2587078d80d532be9aefaf4ea4cdef60c",
            "c7fe36628efb2e2c166bdfecf509f760cdd5b531bed976485069f8599744b86f"),
        new Part("7.1 Surround Sound","sophie-lite",
            "64c0c5a02c543e398e7495026f7ca54b5e5b9e41f434de2129db9e978dd99aa7",
            "189423e4f078e3b8d1626c21d234a56c93208fe3f8bf7af85e9490047c1ba724"),
        new Part("App-Launcher","app-launcher/[a-zA-Z0-9_-]{1,120}",
            "00141b62b04bfad2a78faa278f41b95e87b5ad96b015a026c877fb243518f7d9",
            "236192a49cbc9e51ba4499d8b98f811273071bd13652c71ea38abdf9951b60c3"),
        new Part("Infobereich links","systray/left",
            "e2932340611d6cceb24cbfe029629e00645a89d28a8789537c22b82e4b9b8530",
            "475ace9f734e42fd324d09fef3cef34a50776b94b03876959266b8fca72ad48e"),
        new Part("Infobereich rechts","systray/right",
            "399493c7a9bcddbdda073fa33dfe5bd757bcec0572611d1d8bae9335274237f7",
            "16c246734ef47d47795262a254db12e51fba608c9253dd71c7bb7de64260a0eb"),
    };
    internal readonly string Root, Backup;
    readonly Func<bool> busy;
    readonly string[] legacy;
    internal Fix(string root,string backup,Func<bool> running,params string[] legacyFolders) {
        legacy=legacyFolders;
        Root=root; Backup=backup; busy=running;
    }
    internal static bool Live() {
        var procs=Process.GetProcessesByName("rzappengine");
        try { return procs.Length!=0; } finally { foreach(var proc in procs) proc.Dispose(); }
    }
    internal static Fix Current() {
        var folders=new List<string>();
        const string relative=@"Sicherung\Original-001";
        folders.Add(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,relative));
        var desktop=Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        if(!String.IsNullOrEmpty(desktop))folders.Add(Path.Combine(desktop,"Razer THX Log Fix V0.0.4",relative));
        return new Fix(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            @"Razer\RzAppEngine\User Data\Default\Service Worker\CacheStorage\3842aea8f625086ac73d0f8e1c00277da03b0e65"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"THX-Log-Fix\Community\Filter"),Live,folders.ToArray());
    }
    static void Check(bool yes,string msg) { if(!yes) throw new InvalidOperationException(msg); }
    static void Plain(string file) {
        for(string p=file;!String.IsNullOrEmpty(p);p=Path.GetDirectoryName(p))
            if(File.Exists(p)||Directory.Exists(p))
                Check((File.GetAttributes(p)&FileAttributes.ReparsePoint)==0,Lang.Get("Verknüpfung im Dateipfad. Abbruch: ")+p);
    }
    static byte[] Read(string file) {
        Plain(file);
        var fi=new FileInfo(file);
        Check(fi.Exists && fi.Length>0 && fi.Length<=16000000,Lang.Get("Datei fehlt oder hat unerwartete Größe: ")+file);
        return File.ReadAllBytes(file);
    }
    internal static string Hash(byte[] bytes) {
        using(var alg=SHA256.Create()) return BitConverter.ToString(alg.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();
    }
    static uint Crc(byte[] bytes,int from,int end) {
        uint crc=0xffffffff;
        for(int i=from;i<end;i++) {
            crc^=bytes[i]; for(int n=0;n<8;n++) crc=((crc&1)!=0 ? 0xedb88320u : 0u)^(crc>>1);
        }
        return ~crc;
    }

    const string Site="https://apps.razer.com/";
    const ulong EndMagic=0xf4fa6f45970d41d8UL;
    string CopyOf(Part p) {return Path.Combine(Backup,p.Original+".bak");}
    internal void VerifyBackup() {
        foreach(var p in Parts)Check(Hash(Read(CopyOf(p)))==p.Original,Lang.Get("Ungültige Filtersicherung für ")+p.Name);
    }
    internal bool HasBackup(){try{VerifyBackup();return true;}catch{return false;}}

    // Resolve only the five expected Workbox caches. Never follow arbitrary index paths.
    Dictionary<Part,string> Locate(){
        var paths=new Dictionary<Part,string>();
        string index=Encoding.ASCII.GetString(Read(Path.Combine(Root,"index.txt")));
        string prefix=Regex.Escape("workbox-precache-v2-"+Site);
        string unsupported=Lang.Get("Cache nicht unterstützt. Keine Änderung.");
        Check(index.Length<=65536 && Regex.Matches(index,prefix).Count==Parts.Length && Directory.GetDirectories(Root).Length==Parts.Length,unsupported);
        var seen=new HashSet<Guid>();
        foreach(var p in Parts){
            var m=Regex.Matches(index,prefix+"("+p.Route+@")/\x12\$([a-f0-9-]{36})");
            Guid id;
            Check(m.Count==1,unsupported);
            Check(Guid.TryParseExact(m[0].Groups[2].Value,"D",out id)&&seen.Add(id),unsupported);
            string dir=Path.Combine(Root,id.ToString("D"));
            Plain(dir);
            string pattern="^"+Regex.Escape(Site+m[0].Groups[1].Value)+@"/static/js/main\.[a-f0-9]{8}\.chunk\.js\?__WB_REVISION__=[a-f0-9]{20}\z";
            foreach(string file in Directory.GetFiles(dir,"*_0")){
                if(!Regex.IsMatch(Path.GetFileName(file),@"^[a-f0-9]{16}_0\z"))continue;
                Plain(file);
                using(var stream=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete))
                using(var reader=new BinaryReader(stream)){
                    if(stream.Length<24)continue;
                    stream.Position=12; int n=reader.ReadInt32();
                    if(n<1||n>512||n>stream.Length-24)continue;
                    stream.Position=24;
                    if(!Regex.IsMatch(Encoding.ASCII.GetString(reader.ReadBytes(n)),pattern))continue;
                }
                Check(!paths.ContainsKey(p),unsupported);
                paths.Add(p,file);
            }
            Check(paths.ContainsKey(p),Lang.Get("Kein passendes Skript für ")+p.Name);
        }
        return paths;
    }
    sealed class Entry {
        internal readonly string File,Extra;
        internal readonly byte[] Raw,Body,Side;
        internal readonly bool Active;
        readonly int start,footer;
        internal Entry(Part p,string file,bool archived=false){
            File=file;Extra=archived?null:file.Substring(0,file.Length-1)+"1";
            Raw=Read(file);
            var b=Raw;int n=b.Length;
            string msg=Lang.Get("Cacheformat oder Prüfsumme ungültig für ")+p.Name;
            Check(n>=105 && BitConverter.ToUInt64(b,0)==0xfcfb6d1ba7725c30UL && BitConverter.ToInt32(b,8)==5,msg);
            int key=BitConverter.ToInt32(b,12),meta=BitConverter.ToInt32(b,n-8);
            Check(key>0&&key<=512&&meta>=0&&meta<n-104-key,msg);
            start=24+key;footer=n-80-meta;
            Check(BitConverter.ToUInt64(b,footer)==EndMagic && BitConverter.ToInt32(b,footer+8)==1 &&
                BitConverter.ToInt32(b,footer+16)==footer-start && BitConverter.ToUInt32(b,footer+12)==Crc(b,start,footer) &&
                BitConverter.ToUInt64(b,n-24)==EndMagic && BitConverter.ToInt32(b,n-16)==3 &&
                BitConverter.ToUInt32(b,n-12)==Crc(b,footer+24,n-56),msg);
            using(var sha=SHA256.Create())Check(sha.ComputeHash(b,24,key).SequenceEqual(b.Skip(n-56).Take(32)),msg);
            Body=new byte[footer-start];Buffer.BlockCopy(b,start,Body,0,Body.Length);
            var hash=Hash(Body);Active=hash==p.Filtered;
            Check(Active||hash==p.Original,Lang.Get("Andere Skriptversion für ")+p.Name+Lang.Get(". Keine Änderung."));
            Side=!archived&&System.IO.File.Exists(Extra)?Read(Extra):null;
            SideCheck(p,Raw,Side);
        }
        internal byte[] WithBody(byte[] body){
            Check(body.Length==Body.Length,Lang.Get("Skriptlänge stimmt nicht überein."));
            byte[] updated=(byte[])Raw.Clone();
            Buffer.BlockCopy(body,0,updated,start,body.Length);
            Buffer.BlockCopy(BitConverter.GetBytes(Crc(updated,start,footer)),0,updated,footer+12,4);
            return updated;
        }
    }
    static void SideCheck(Part p,byte[] main,byte[] data) {
        if(data==null)return;
        int n=24+BitConverter.ToInt32(main,12);
        Check(data.Length>=n+24 && main.Take(n).SequenceEqual(data.Take(n)) &&
            BitConverter.ToUInt64(data,data.Length-24)==0xf4fa6f45970d41d8UL &&
            BitConverter.ToUInt32(data,data.Length-16)==1 &&
            BitConverter.ToInt32(data,data.Length-8)==data.Length-24-n &&
            BitConverter.ToUInt32(data,data.Length-12)==Crc(data,n,data.Length-24),
            Lang.Get("Unbekannter Zusatzcache: ")+p.Name);
    }

    internal int Inspect(Action<string,string> report){
        var files=Locate();int count=0;
        foreach(var p in Parts){
            var e=new Entry(p,files[p]);
            if(e.Active)count++;
            report(p.Name,e.Active?Lang.Get("Aktiv"):"Original");
        }
        return count;
    }
    static byte[] ConvertBody(Part p,byte[] source,bool activate){
        Check(Hash(source)==(activate?p.Original:p.Filtered),Lang.Get("Falsche Skriptversion."));
        string info="t.log({data:e,fromRazerApp:"+(p==Parts[0]?"a":"n")+",type:\"info\"})";
        string marker="void 0 /* THX Log Fix B */".PadRight(info.Length);
        string find=activate?info:marker;
        string text=Encoding.ASCII.GetString(source);
        int pos=text.IndexOf(find,StringComparison.Ordinal);
        Check(pos>=0&&pos==text.LastIndexOf(find,StringComparison.Ordinal),Lang.Get("Logger nicht eindeutig."));
        var result=(byte[])source.Clone();
        Buffer.BlockCopy(Encoding.ASCII.GetBytes(activate?marker:info),0,result,pos,find.Length);
        Check(Hash(result)==(activate?p.Filtered:p.Original),Lang.Get("Zielprüfung fehlgeschlagen."));
        return result;
    }
    static void Atomic(string dest,byte[] bytes,string old) {
        Plain(dest);
        string tmp=dest+".tmp-"+Guid.NewGuid().ToString("N").Substring(0,10);
        try {
            using(var f=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                f.Write(bytes,0,bytes.Length); f.Flush(true);
            }
            Check(Hash(Read(tmp))==Hash(bytes),Lang.Get("Fehler beim Schreiben."));
            if(old==null) File.Move(tmp,dest);
            else { Check(Hash(Read(dest))==old,Lang.Get("Datei während des Vorgangs geändert.")); File.Replace(tmp,dest,null); }
        } finally { if(File.Exists(tmp))File.Delete(tmp); }
    }

    // Read only the matching legacy response. Never copy user-specific metadata or compiled code.
    byte[] LegacyBody(Part p,string cacheFile){
        foreach(var dir in legacy){
            try{
                string file=Path.Combine(dir,Path.GetFileName(cacheFile)+".bak");
                Archive.Safe(file);
                if(!File.Exists(file))continue;
                var entry=new Entry(p,file,true);
                if(!entry.Active && Hash(entry.Body)==p.Original)return entry.Body;
            }catch(IOException){}catch(InvalidDataException){}catch(UnauthorizedAccessException){}
             catch(InvalidOperationException){}catch(System.Security.SecurityException){}
        }
        return null;
    }

    internal enum BackupResult { Existing, Imported, Recovered, Saved }
    internal BackupResult Save(){
        if(HasBackup())return BackupResult.Existing;
        Idle();var paths=Locate();
        var missing=new Dictionary<Part,byte[]>();
        bool imported=false,reconstructed=false;
        // Preflight every entry and existing backup before writing any missing originals.
        foreach(var p in Parts){
            var entry=new Entry(p,paths[p]);
            var dest=CopyOf(p);
            Plain(dest);
            if(File.Exists(dest)){
                Check(Hash(Read(dest))==p.Original,Lang.Get("Ungültige Filtersicherung für ")+p.Name);
                continue;
            }
            byte[] body=entry.Body;
            if(entry.Active){
                body=LegacyBody(p,paths[p]);
                if(body!=null)imported=true;
                else{
                    body=ConvertBody(p,entry.Body,false);
                    reconstructed=true;
                }
            }
            Check(Hash(body)==p.Original,Lang.Get("Zielprüfung fehlgeschlagen."));
            missing.Add(p,body);
        }
        Idle();Plain(Backup);Directory.CreateDirectory(Backup);
        foreach(var pair in missing){
            Idle();
            // Atomic create only. An existing or concurrently created file is never replaced.
            Atomic(CopyOf(pair.Key),pair.Value,null);
        }
        VerifyBackup();
        return reconstructed?BackupResult.Recovered:imported?BackupResult.Imported:BackupResult.Saved;
    }
    void Idle(){ Check(!busy(),Lang.Get("THX Spatial Audio und 7.1 Surround Sound im Infobereich ganz beenden. Synapse kann laufen bleiben.")); }
    class Change {
        public string File;
        public byte[] Before,After;
        public Change(string path,byte[] before,byte[] after){File=path;Before=before;After=after;}
        public void Write(bool forward) {
            byte[] src=forward?Before:After,dst=forward?After:Before;
            if(dst==null) {
                Check(src!=null&&Hash(Read(File))==Hash(src),Lang.Get("Zusatzcache wurde zwischenzeitlich geändert."));
                System.IO.File.Delete(File);
            } else Atomic(File,dst,src==null?null:Hash(src));
        }
    }

    internal void ChangeMode(bool useFilter){
        Idle();var files=Locate();
        if(useFilter){Check(Inspect(delegate{})==0,Lang.Get("Zuerst Originale wiederherstellen."));Save();}
        VerifyBackup();
        var plan=new List<Change>();
        foreach(var p in Parts){
            var e=new Entry(p,files[p]);
            if(!useFilter&&!e.Active)continue;
            Check(!useFilter||!e.Active,Lang.Get("Datei inzwischen geändert."));
            byte[] original=Read(CopyOf(p));
            Check(Hash(original)==p.Original,Lang.Get("Sicherung wurde verändert."));
            // Discard only the matching compiled cache entry. The app can rebuild it.
            if(e.Side!=null)plan.Add(new Change(e.Extra,e.Side,null));
            plan.Add(new Change(e.File,e.Raw,e.WithBody(useFilter?ConvertBody(p,original,true):original)));
        }
        var again=Locate();
        Check(files.All(x=>again[x.Key]==x.Value),Lang.Get("Cache wurde geändert."));
        int done=0;
        try{
            foreach(var ch in plan){
                Idle();
                if(ch.File.EndsWith("_0",StringComparison.Ordinal))
                    Check(!File.Exists(ch.File.Substring(0,ch.File.Length-1)+"1"),Lang.Get("Zusatzcache wurde neu erstellt."));
                ch.Write(true);done++;
            }
            Check(Inspect(delegate{})==(useFilter?Parts.Length:0),Lang.Get("Endkontrolle fehlgeschlagen."));
        }catch(Exception ex){
            bool failed=false;
            for(int j=done-1;j>=0;j--)try{Idle();plan[j].Write(false);}catch{failed=true;}
            throw new Exception(ex.Message+(failed?Lang.Get("\r\nRücknahme unvollständig. THX beenden und Fix entfernen."):Lang.Get("\r\nAlle Änderungen dieses Versuchs wurden zurückgenommen.")));
        }
    }
}
