using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Collections.Generic;

internal sealed class Snapshot {
    internal string Folder, Stamp, Kind, Fingerprint;
    internal long Bytes;
    internal int Count;
    internal string Title {get{return Kind+"   ·   "+Stamp+"   ·   "+Database.Human(Bytes);}}
    internal string Name {get{return Path.GetFileName(Folder);}}
    static readonly Regex Pattern=new Regex(@"\ATHX-(VorBereinigung|VorRestore)-([0-9]{8}-[0-9]{6})-[0-9a-f]{5}\z",RegexOptions.CultureInvariant);
    static string Manifest(string dir){return Path.Combine(dir,"THX-SHA256.txt");}
    internal static Snapshot Read(Database db,string slot){
        string path=Path.GetFullPath(slot);
        Archive.Safe(path);
        Match m=Pattern.Match(Path.GetFileName(path));
        Archive.Require(m.Success && db.LocalAuto(path) && String.Equals(slot,path,StringComparison.OrdinalIgnoreCase),
            Lang.Get("Nur automatische Datenbanksicherungen im lokalen THX-Sicherungsordner sind zulässig."));
        DateTime date=DateTime.ParseExact(m.Groups[2].Value,"yyyyMMdd-HHmmss",CultureInfo.InvariantCulture);
        var list=new DirectoryInfo(path).GetFileSystemInfos();
        Archive.Require(list.Length==2&&list.All(x=>(x.Attributes&FileAttributes.ReparsePoint)==0)&&
            list.Any(x=>x is DirectoryInfo && x.Name=="Daten")&&list.Any(x=>x is FileInfo && x.Name=="THX-SHA256.txt"),
            Lang.Get("Die Sicherung enthält zusätzliche oder fehlende Dateien. Es wird nichts gelöscht."));
        var file=new FileInfo(Manifest(path));
        Archive.Require(file.Length>0&&file.Length<32000000,Lang.Get("Ungültige Prüfliste."));
        var buf=File.ReadAllBytes(file.FullName);
        var lines=Encoding.ASCII.GetString(buf).Split(new string[]{"\r\n"},StringSplitOptions.RemoveEmptyEntries);
        long bytes=0;
        foreach(string line in lines){
            long length=0;int end=line.IndexOf(' ',65);
            Archive.Require(line.Length>=68&&line[64]==' '&&end>65&&long.TryParse(line.Substring(65,end-65),out length)&&length>=0,Lang.Get("Ungültige Dateigröße."));
            bytes=checked(bytes+length);
        }
        Archive.Require(lines.Length>=3 && File.Exists(Path.Combine(Archive.Data(path),"CURRENT")),Lang.Get("Keine vollständige Datenbanksicherung."));
        return new Snapshot{Folder=path,Stamp=date.ToString(Lang.Get("dd.MM.yyyy   HH:mm:ss")),Kind=m.Groups[1].Value=="VorRestore"?Lang.Get("Vor Wiederherstellung"):Lang.Get("Vor Bereinigung"),
            Count=lines.Length,Bytes=bytes,Fingerprint=Fix.Hash(buf)};
    }
    internal static List<Snapshot> List(Database db,out int ignored){
        var items=new List<Snapshot>();ignored=0;Archive.Safe(db.Vault);
        if(Directory.Exists(db.Vault))foreach(var dir in Directory.GetDirectories(db.Vault,"THX-*")){
            if(!db.LocalAuto(dir)||!Directory.Exists(Archive.Data(dir)))continue;
            try{items.Add(Read(db,dir));}catch{ignored++;}
        }
        return items.OrderByDescending(x=>Directory.GetCreationTimeUtc(x.Folder)).ToList();
    }
    void Unchanged(Database db){
        var check=Read(db,Folder);
        Archive.Require(Fingerprint==check.Fingerprint,Lang.Get("Der gewählte Stand hat sich geändert. Bitte neu auswählen."));
        Archive.Safe(db.LivePath);
        string live=Path.GetFullPath(db.LivePath).TrimEnd('\\')+"\\";
        Archive.Require(!Folder.StartsWith(live,StringComparison.OrdinalIgnoreCase)&&!live.StartsWith(Folder+"\\",StringComparison.OrdinalIgnoreCase)
            &&File.Exists(Path.Combine(live,"CURRENT")),Lang.Get("Aktive Datenbank nicht gefunden oder Pfad nicht eindeutig. Sicherung bleibt erhalten."));
    }
    internal void Validate(Database db){
        Unchanged(db);
        Archive.Verify(Folder,db.Progress);
        Unchanged(db);
    }
    internal string Remove(Database db){
        // No path from a text field or manifest is used for deletion. Only enumerated files in this one slot.
        Unchanged(db);
        string data=Archive.Data(Folder);var files=Archive.List(data);
        Archive.Require(files.Length==Count&&files.Sum(f=>f.Length)==Bytes,Lang.Get("Dateibestand hat sich geändert."));
        Validate(db);
        Archive.Same(files,data);
        foreach(var f in files)Archive.Require((f.Attributes&FileAttributes.ReadOnly)==0,Lang.Get("Schreibgeschützte Datei. Abbruch."));
        Archive.Require((File.GetAttributes(Manifest(Folder))&FileAttributes.ReadOnly)==0,Lang.Get("Schreibgeschützte Prüfliste."));
        var free=Database.Free(Folder);
        int n=0;
        try{
            foreach(var f in files){
                if(n%128==0){Archive.Safe(data);db.Progress(Lang.Get("Lösche Sicherung   ·   ")+(100L*n/files.Length)+" %");}
                var current=new FileInfo(f.FullName);
                Archive.Require(current.Exists&&current.Length==f.Length&&current.LastWriteTimeUtc==f.LastWriteTimeUtc&&
                    (current.Attributes&FileAttributes.ReparsePoint)==0,Lang.Get("Datei verändert."));
                File.Delete(f.FullName);n++;
            }
            Directory.Delete(data,false);File.Delete(Manifest(Folder));Directory.Delete(Folder,false);
        }catch(Exception e){throw new IOException(Lang.Get("Abbruch nach ")+n+Lang.Get(" von ")+Count+Lang.Get(" Dateien. Die Sicherung ist eventuell unvollständig. ")+e.Message);}
        return Lang.Get("Sicherung gelöscht   ·   ")+Database.Human(Bytes)+Lang.Get("\r\nFreier Platz auf ")+Path.GetPathRoot(Folder)+
           Lang.Get(" um ")+Database.Human(Math.Max(0,Database.Free(Folder)-free))+Lang.Get(" gestiegen (Momentaufnahme).\r\nDie aktive THX-Datenbank und der Filter blieben unverändert.");
    }
}
