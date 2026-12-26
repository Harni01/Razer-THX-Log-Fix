using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;

internal sealed class Database {
    internal readonly string LivePath,Vault;
    internal Action<string> Progress=delegate{};
    readonly Func<bool> busy;
    internal Database(string db,string storage,Func<bool> running){
        LivePath=Path.GetFullPath(db); Vault=Path.GetFullPath(storage); busy=running;
    }
    internal static Database Current(){
        string local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return new Database(Path.Combine(local,@"Razer\RzAppEngine\User Data\Default\IndexedDB\https_apps.razer.com_0.indexeddb.leveldb"),
            Path.Combine(local,@"THX-Log-Fix\Community\Sicherungen"),Fix.Live);
    }
    internal static long Size(string path){return Archive.List(path).Sum(f=>f.Length);}
    internal static string Human(long n){
        if(n<10000)return n.ToString("N0")+Lang.Get(" Byte");
        if(n<1000000)return (n/1000.0).ToString("N1")+" kB";
        if(n<1000000000)return (n/1000000.0).ToString("N2")+" MB";
        return (n/1000000000.0).ToString("N2")+" GB";
    }
    internal string Latest(){
        Archive.Safe(Vault);
        if(!Directory.Exists(Vault))return null;
        return Directory.GetDirectories(Vault,"THX-*").Where(d=>File.Exists(Path.Combine(d,"THX-SHA256.txt"))&&Directory.Exists(Archive.Data(d)))
            .OrderByDescending(d=>Directory.GetCreationTimeUtc(d)).FirstOrDefault();
    }
    internal void Idle(){
        Archive.Require(!busy(),Lang.Get("THX und 7.1 Surround Sound vollständig beenden. Bitte nicht während der Bearbeitung starten."));
    }
    static bool Under(string sub,string root){
        string a=Path.GetFullPath(sub).TrimEnd('\\')+"\\", b=Path.GetFullPath(root).TrimEnd('\\')+"\\";
        return a.StartsWith(b,StringComparison.OrdinalIgnoreCase);
    }
    internal static long Free(string dir){return new DriveInfo(Path.GetPathRoot(dir)).AvailableFreeSpace;}
    internal string SaveTo(string output){
        Idle(); Archive.Safe(output);Archive.Require(!Under(output,LivePath),Lang.Get("Bitte einen Ordner außerhalb der Datenbank wählen."));
        var start=Archive.List(LivePath);var slot=Archive.Slot(output,"Kopie");
        Progress(Lang.Get("Prüfe den Ausgangszustand …"));var digest=Archive.Digest(LivePath,Progress);Idle();
        Archive.CopySet(LivePath,Archive.Data(slot),Progress);
        Archive.Same(start,LivePath);Idle();
        Archive.Require(digest.SequenceEqual(Archive.Digest(Archive.Data(slot),Progress)),Lang.Get("Dateikopie fehlerhaft."));
        Archive.Seal(slot,digest);
        return slot;
    }
    internal string LastBackup;
    internal long Was,Now;
    string Stage(){return Path.Combine(Directory.GetParent(Vault).FullName,"Entwurf-"+Guid.NewGuid().ToString("N"));}
    void Swap(string ready,FileInfo[] start,string[] sums,string action){
        Idle();var slot=Archive.Slot(Vault,action);Archive.Seal(slot,sums);
        string kept=Archive.Data(slot);
        Archive.Same(start,LivePath);
        Idle();Directory.Move(LivePath,kept);
        try{
            Idle();Directory.Move(ready,LivePath);
        }catch(Exception e){
            if(!Directory.Exists(LivePath)){Directory.Move(kept,LivePath);throw new IOException(Lang.Get("Abbruch. Ausgangszustand wiederhergestellt. ")+e.Message);}
            throw new IOException(Lang.Get("THX hat den Ordner neu erstellt. Original gesichert in ")+slot+Lang.Get(". Bitte THX beenden und Sicherung zurückspielen."));
        }
        LastBackup=slot;
    }
    internal string Clean(){
        Idle();Archive.Safe(Vault);
        var start=Archive.List(LivePath);Was=start.Sum(x=>x.Length);
        Progress(Lang.Get("Prüfe Struktur und Datenbereiche …"));
        var original=Slim.Load(LivePath);
        Archive.Require(original.Skipped>0 || original.LogRows>0,Lang.Get("Keine Protokolle gefunden. Nichts zu bereinigen."));
        string stage=Stage();
        original.WriteClean(stage);
        Now=Size(stage);Archive.Require(Now<Was,Lang.Get("Keine Platzersparnis möglich."));
        Idle();var sums=Archive.Digest(LivePath,Progress);
        Archive.Same(start,LivePath);Idle();Progress(Lang.Get("Vergleiche verbleibende Daten …"));
        var validated=Slim.Load(stage);original.Match(validated);
        Archive.Require(validated.Skipped==0 && validated.LogRows==0,Lang.Get("Es sind noch Protokolle enthalten."));
        Progress(Lang.Get("Sichere Original und setze geprüfte Datenbank ein …"));
        Swap(stage,start,sums,"VorBereinigung");
        return Lang.Get("Aktiv vorher ")+Human(Was)+Lang.Get(", jetzt ")+Human(Now)+Lang.Get(".\r\nVerkleinert um ")+Human(Was-Now)+". "+original.Count+
            Lang.Get(" Schlüssel und Werte unverändert.\r\nAuf dem Laufwerk noch keine Ersparnis. Die Originaldaten liegen in der Sicherung.\r\n\r\n")+LastBackup;
    }
    internal bool LocalAuto(string slot){
        return String.Equals(Path.GetDirectoryName(Path.GetFullPath(slot).TrimEnd('\\')),Vault,StringComparison.OrdinalIgnoreCase)
            && (Path.GetFileName(slot).StartsWith("THX-VorBereinigung-")||Path.GetFileName(slot).StartsWith("THX-VorRestore-"));
    }
    internal string Restore(string slot){
        Idle();Archive.Safe(slot); Archive.Require(!Under(slot,LivePath),Lang.Get("Unzulässiger Sicherungsordner."));
        Progress(Lang.Get("Prüfe gewählte Sicherung …"));Archive.Verify(slot,Progress);Idle();
        string data=Archive.Data(slot);
        var prior=Archive.List(data);
        Slim.Load(data);
        bool move=LocalAuto(slot);
        string ready=move?data:Stage();
        if(!move){
            Archive.CopySet(data,ready,Progress);
            Archive.Require(Archive.Digest(ready,Progress).SequenceEqual(File.ReadAllLines(Path.Combine(slot,"THX-SHA256.txt"))),Lang.Get("Fehler in der Rücksicherung."));
        }
        Idle();Archive.Same(prior,data);
        if(!Directory.Exists(LivePath)){
            Archive.Safe(LivePath);Archive.Require(Directory.Exists(Path.GetDirectoryName(LivePath)),Lang.Get("Razer-Profil nicht gefunden."));
            Directory.Move(ready,LivePath);return Lang.Get("Fehlender Datenbankordner wiederhergestellt.");
        }
        var start=Archive.List(LivePath); Was=start.Sum(f=>f.Length); Now=Size(ready);
        Progress(Lang.Get("Sichere bisherigen Stand …"));var sums=Archive.Digest(LivePath,Progress);
        Archive.Same(prior,data);Idle();
        Swap(ready,start,sums,"VorRestore");
        return Lang.Get("Wiederhergestellt. Größe ")+Human(Now)+Lang.Get(".\r\nVorheriger Stand gesichert in\r\n")+LastBackup;
    }
    // Move only an automatic backup. The active database is never a source for deletion.
    internal string Export(string slot,string to){
        Archive.Require(LocalAuto(slot)&&Path.GetPathRoot(to).ToUpperInvariant()!=Path.GetPathRoot(Vault).ToUpperInvariant(),
            Lang.Get("Hierfür eine automatische Sicherung und ein anderes lokales Laufwerk auswählen."));
        Archive.Safe(slot);Archive.Safe(to);
        Archive.Require(!Under(to,LivePath),Lang.Get("Ziel nicht zulässig."));
        var d=Archive.Data(slot);var start=Archive.List(d); long bytes=start.Sum(f=>f.Length);
        Archive.Verify(slot,Progress);
        var output=Archive.Slot(to,"Kopie");
        Archive.CopySet(d,Archive.Data(output),Progress);
        var manifest=Path.Combine(slot,"THX-SHA256.txt");var sums=File.ReadAllLines(manifest);
        Archive.Seal(output,sums);Archive.Verify(output,Progress);
        Archive.Require(Archive.Digest(d,Progress).SequenceEqual(sums),Lang.Get("Die Ausgangssicherung hat sich geändert."));
        Archive.Same(start,d);
        Progress(Lang.Get("Ziel geprüft. Gebe Platz auf dem Quelllaufwerk frei …"));
        long free=Free(Vault);
        try{
            foreach(var file in start){File.Delete(file.FullName);}
            Directory.Delete(d,false);File.Delete(manifest);Directory.Delete(slot,false);
        }catch(Exception e){throw new IOException(Lang.Get("Geprüfte Kopie liegt in ")+output+Lang.Get(". Alte Sicherung nur teilweise entfernt. ")+e.Message);}
        return Lang.Get("Sicherung ausgelagert nach\r\n")+output+Lang.Get("\r\nDateigröße ")+Human(bytes)+
            Lang.Get(". Freier Platz auf ")+Path.GetPathRoot(Vault)+Lang.Get(" um ")+Human(Math.Max(0,Free(Vault)-free))+Lang.Get(" gestiegen (Momentaufnahme).");
    }
}
