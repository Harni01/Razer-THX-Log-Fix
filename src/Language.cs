using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;

// Only UI text is translated. Cache names, checksums and backup paths stay identical.
internal static class Lang {
    internal static readonly Dictionary<string,string> English = new Dictionary<string,string>(StringComparer.Ordinal) {
        {"Sicherung löschen", "Delete backup"},
        {"Abbrechen", "Cancel"},
        {"Endgültig löschen", "Delete permanently"},
        {"Sicherung endgültig löschen?", "Permanently delete this backup?"},
        {" Dateien", " files"},
        {"Dieser Stand kann danach nicht mehr wiederhergestellt werden. Die Dateien werden ohne Papierkorb gelöscht.", "You cannot restore this backup after deletion. The files will bypass the Recycle Bin."},
        {"Die aktive Datenbank und die Filtersicherung bleiben erhalten.", "Your active database and filter backup will be kept."},
        {"Aktualisieren", "Refresh"},
        {"Log-Filter", "Log filter"},
        {"Datenbank", "Database"},
        {"Sicherungen", "Backups"},
        {"Fix entfernen", "Remove fix"},
        {"Sicherung prüfen", "Verify backup"},
        {"Filtersicherung", "Filter backup"},
        {"Alle fünf Originalskripte sind geprüft.", "All five original scripts have been verified."},
        {"Bereinigen", "Clean up"},
        {"Separat sichern", "Save a copy"},
        {"Sicherungen anzeigen", "View backups"},
        {"Ordner öffnen", "Open folder"},
        {"Externe Kopie laden", "Load external copy"},
        {"Prüfen", "Verify"},
        {"Wiederherstellen", "Restore"},
        {"Auslagern", "Move to drive"},
        {"Löschen", "Delete"},
        {"Löscht nur die ausgewählte lokale Datenbanksicherung nach Bestätigung.", "Deletes only the selected local database backup after confirmation."},
        {"Eine separat gespeicherte oder ausgelagerte Datenbank wiederherstellen.", "Restore a separate copy or a backup moved to another drive."},
        {"Lokale Sicherungen", "Local backups"},
        {"Die App-Datenbank fehlt. Bitte eine Sicherung wiederherstellen.", "The app database is missing. Please restore a backup."},
        {"Fix aktivieren", "Apply fix"},
        {"Erneut versuchen", "Retry"},
        {"Audio-Apps beenden. Fehlende Originale werden dann automatisch gesichert.", "Quit the audio apps to back up missing originals automatically."},
        {"Entfernen gesperrt. „Erneut versuchen“ zeigt den Fehler der Filtersicherung an.", "Removal blocked. Select Retry to see the filter backup error."},
        {"Originale aus der alten Filtersicherung übernommen und geprüft. Der Fix bleibt aktiv.", "Originals imported from the previous filter backup and verified. The fix is still active."},
        {"Fehlende Originale rekonstruiert und geprüft. Der Fix bleibt aktiv.", "Missing originals recovered and verified. The fix is still active."},
        {"Automatisch nach App-Ende", "Automatic when the app closes"},
        {"Sicherung konnte nicht geprüft werden", "Could not verify backup"},
        {"Originale sichern", "Back up originals"},
        {"Audio-App läuft", "Audio app running"},
        {"App beendet", "Audio app closed"},
        {"Zum Ändern des Filters THX und 7.1 Surround Sound im Infobereich beenden.", "To change the filter, quit THX and 7.1 Surround Sound from the system tray."},
        {"Der Filter bleibt beim Neustart aktiv. Nach Razer-Updates den Status prüfen.", "The filter stays active after a restart. Check it after Razer updates."},
        {"Für Änderungen THX und 7.1 Surround Sound beenden. Synapse kann geöffnet bleiben.", "Quit THX and 7.1 Surround Sound before making changes. Synapse can stay open."},
        {"THX erst wieder starten, wenn der Vorgang abgeschlossen ist.", "Restart THX only after the operation is complete."},
        {"Prüfen und Löschen sind möglich. Zum Wiederherstellen die Audio-App beenden.", "You can verify or delete backups. Quit the audio app before restoring."},
        {"Wiederherstellen ersetzt die App-Datenbank. Der aktuelle Stand wird vorher gesichert.", "Restoring replaces the app database. The current state will be backed up first."},
        {"Fix ist aktiv", "Fix is active"},
        {"Fix nicht installiert", "Fix not installed"},
        {"Prüfung erforderlich", "Check required"},
        {"Fix unvollständig", "Fix partially applied"},
        {"Info-Filter aktiv. Warnungen und Fehler bleiben möglich.", "Info messages are filtered. Warnings and errors can still be logged."},
        {"Die Originaldateien sind aktiv.", "The original scripts are active."},
        {"Zuerst die Originaldateien wiederherstellen.", "Restore the original scripts first."},
        {"Komponenten", "Components"},
        {"Aktiv", "Active"},
        {"Ungeprüft", "Unchecked"},
        {"5 von 5 Originalskripten geprüft", "5 of 5 original scripts verified"},
        {"Automatisch beim Aktivieren", "Created automatically when applied"},
        {"Keine geprüfte Sicherung", "No verified backup"},
        {"Einmal aktivieren genügt", "Apply once"},
        {"Nur nach Updates oder geleertem Cache den Filter erneut prüfen.", "Check the filter after updates or clearing the cache."},
        {"Aktive Datenbank", "Active database"},
        {"Sicherungen lokal", "Local backups"},
        {"Frei auf ", "Free on "},
        {"Alte Protokolle entfernen", "Remove old logs"},
        {"Zusätzliche Kopie erstellen", "Save a separate copy"},
        {"Bereinigung gesperrt. Bitte zuerst den Log-Filter prüfen.", "Cleanup unavailable. Check the log filter first."},
        {"Das Original wird gesichert. Anschließend Ton und Einstellungen testen.", "The original will be backed up. Test your sound and settings afterwards."},
        {"Eine vollständige Kopie im Ordner deiner Wahl speichern und prüfen.", "Save and verify a full copy in a folder of your choice."},
        {"Erst durch Löschen oder Auslagern einer Sicherung wird Platz auf dem Laufwerk frei.", "To free up space, delete a backup or move it to another drive."},
        {" Sicherung", " backup"},
        {" Sicherungen", " backups"},
        {"Keine lokale Sicherung verfügbar", "No local backups available"},
        {"Unvollständige Ordner werden ausgeblendet. Bitte den Ordner prüfen.", "Incomplete folders are hidden. Check your backup folder."},
        {"Vor der nächsten Bereinigung legt das Tool automatisch eine Sicherung an. Eine externe Kopie kannst du oben laden.", "A backup will be created before cleanup. You can also load an external copy using the button above."},
        {"Anlass", "Reason"},
        {"Datum und Uhrzeit", "Date and time"},
        {"Dateien", "Files"},
        {"Größe", "Size"},
        {"Wähle eine Sicherung aus.", "Select a backup."},
        {" unvollständige Ordner ausgeblendet.", " incomplete folders hidden."},
        {"Die aktive Datenbank und die Filtersicherung sind vom Löschen ausgenommen.", "The active database and the filter backup are protected from deletion."},
        {" gestartet.", " started."},
        {"Die fünf Skripte sichern und den Filter aktivieren?", "Back up the five scripts and apply the filter?"},
        {"Die fünf Originalskripte aus der geprüften Sicherung wiederherstellen?", "Restore the five original scripts from the verified backup?"},
        {"\r\nDie Datenbank bleibt erhalten.", "\r\nYour database will stay unchanged."},
        {"Fix aktiviert.", "Fix applied."},
        {"Fix entfernt.", "Fix removed."},
        {" THX kann wieder gestartet werden.", " You can restart THX now."},
        {"Datenbank bereinigen", "Clean up database"},
        {"Alle bisherigen Protokolle einschließlich alter Warnungen und Fehler entfernen?\r\n\r\nDas Original wird automatisch auf demselben Laufwerk gesichert. THX bis zur Abschlussmeldung geschlossen lassen.", "Remove all existing logs, including past warnings and errors?\r\n\r\nThe original database will be backed up on the same drive. Keep THX closed until the operation finishes."},
        {"Bereinigung", "Cleanup"},
        {"Privaten Zielordner für die zusätzliche Datenbanksicherung auswählen", "Select a private folder for your extra database backup"},
        {"Vollständige Kopie (", "Create and verify a full copy ("},
        {") anlegen und prüfen?\r\n", ") in this folder?\r\n"},
        {"Datenbank sichern", "Back up database"},
        {"Separate Sicherung erstellt und geprüft.\r\n", "Separate backup created and verified.\r\n"},
        {"Ordner THX-Kopie-… mit THX-SHA256.txt zum Wiederherstellen wählen", "Select a THX-Kopie-… folder containing THX-SHA256.txt to restore"},
        {"Keine THX-Sicherung ausgewählt.", "No THX backup selected."},
        {"Datenbank wiederherstellen", "Restore database"},
        {"\r\n\r\nDie gesamte App-Datenbank einschließlich ihrer Anmeldedaten durch den gewählten Stand ersetzen? Der bisherige Stand wird separat gesichert.\r\n\r\n", "\r\n\r\nReplace the entire app database, including sign-in data, with this backup? The current database will be backed up separately.\r\n\r\n"},
        {"Die gewählte Sicherung wird wieder zur aktiven Datenbank.", "The selected backup will become the active database."},
        {"Die separate Kopie bleibt erhalten.", "The separate copy will be kept."},
        {"Wiederherstellung", "Restore"},
        {"Privaten Ordner auf einem anderen lokalen Laufwerk wählen", "Select a private folder on another local drive"},
        {"Sicherung auslagern", "Move backup"},
        {"\r\n\r\nNach ", "\r\n\r\nMove to "},
        {" verschieben? Die lokale Sicherung wird nach erfolgreicher Prüfung der Zielkopie entfernt.", "? The local backup will be deleted after the destination copy has been verified."},
        {"Auslagerung", "Moving backup"},
        {"\r\nAlle ", "\r\nAll "},
        {" Dateien sind geprüft.", " files verified."},
        {"Löschung bestätigt: ", "Deletion confirmed: "},
        {"fehlt oder ungeprüft", "missing or unverified"},
        {"/5, Originalsicherung ", "/5, original backup "},
        {", Datenbank ", ", database "},
        {"fehlt", "missing"},
        {", lokale Sicherungen ", ", local backups "},
        {"), übersprungen ", "), skipped "},
        {"Bitte die bereits geöffnete Version von THX Log Fix zuerst schließen.", "Close the other instance of THX Log Fix first."},
        {"App-Launcher", "App launcher"},
        {"Infobereich links", "System tray (left)"},
        {"Infobereich rechts", "System tray (right)"},
        {"Verknüpfung im Dateipfad. Abbruch: ", "Link in file path. Stopped at "},
        {"Datei fehlt oder hat unerwartete Größe: ", "File missing or unexpected size: "},
        {"Ungültige Filtersicherung für ", "Invalid filter backup for "},
        {"Cache nicht unterstützt. Keine Änderung.", "Unsupported cache. No changes made."},
        {"Kein passendes Skript für ", "No matching script for "},
        {"Cacheformat oder Prüfsumme ungültig für ", "Invalid cache format or checksum for "},
        {"Andere Skriptversion für ", "Unsupported script version for "},
        {". Keine Änderung.", ". No changes made."},
        {"Skriptlänge stimmt nicht überein.", "Script length mismatch."},
        {"Unbekannter Zusatzcache: ", "Unrecognized compiled cache: "},
        {"Falsche Skriptversion.", "Incorrect script version."},
        {"Logger nicht eindeutig.", "Cannot identify a unique logger."},
        {"Zielprüfung fehlgeschlagen.", "Target verification failed."},
        {"Fehler beim Schreiben.", "Write failed."},
        {"Datei während des Vorgangs geändert.", "File changed during the operation."},
        {"THX Spatial Audio und 7.1 Surround Sound im Infobereich ganz beenden. Synapse kann laufen bleiben.", "Quit THX Spatial Audio and 7.1 Surround Sound from the system tray. Synapse can stay open."},
        {"Zusatzcache wurde zwischenzeitlich geändert.", "Compiled cache has changed."},
        {"Zuerst Originale wiederherstellen.", "Restore the original scripts first."},
        {"Datei inzwischen geändert.", "The file has changed."},
        {"Sicherung wurde verändert.", "Backup has changed."},
        {"Cache wurde geändert.", "Cache has changed."},
        {"Zusatzcache wurde neu erstellt.", "Compiled cache was recreated."},
        {"Endkontrolle fehlgeschlagen.", "Final check failed."},
        {"\r\nRücknahme unvollständig. THX beenden und Fix entfernen.", "\r\nRollback incomplete. Quit THX and remove the fix."},
        {"\r\nAlle Änderungen dieses Versuchs wurden zurückgenommen.", "\r\nAll changes from this attempt were rolled back."},
        {"Bitte ein lokales, festes Laufwerk auswählen.", "Select a local fixed drive."},
        {"Verlinkte Ordner oder Dateien sind gesperrt.", "Linked folders or files are blocked."},
        {"Unerwarteter Datenbankordner.", "Unexpected database directory."},
        {"Fremde Datei oder Verknüpfung in der Datenbank.", "Unexpected file or link in the database."},
        {"Prüfsummen   ", "Checksums   "},
        {"Dateibestand verändert.", "File list has changed."},
        {"Die Datenbank wurde zwischenzeitlich geändert.", "The database has changed."},
        {"Pfad zu lang oder belegt.", "Path too long or already in use."},
        {"Keine gültige THX-Sicherung ausgewählt.", "No valid THX backup selected."},
        {"Sicherung beschädigt oder verändert. Vorgang abgebrochen.", "Backup damaged or changed. Operation stopped."},
        {"Ziel existiert bereits.", "Destination already exists."},
        {"Zu wenig freier Speicher für eine vollständige Kopie.", "Not enough free space for a full copy."},
        {"Kopiere Dateien   ", "Copying files   "},
        {" Byte", " bytes"},
        {"THX und 7.1 Surround Sound vollständig beenden. Bitte nicht während der Bearbeitung starten.", "Quit THX and 7.1 Surround Sound. Keep both closed until the operation finishes."},
        {"Bitte einen Ordner außerhalb der Datenbank wählen.", "Select a folder outside the database."},
        {"Prüfe den Ausgangszustand …", "Checking the current state …"},
        {"Dateikopie fehlerhaft.", "File copy verification failed."},
        {"Abbruch. Ausgangszustand wiederhergestellt. ", "Stopped. Original state restored. "},
        {"THX hat den Ordner neu erstellt. Original gesichert in ", "THX recreated the folder. The original was saved in "},
        {". Bitte THX beenden und Sicherung zurückspielen.", ". Quit THX and restore the backup."},
        {"Prüfe Struktur und Datenbereiche …", "Checking database structure and records …"},
        {"Keine Protokolle gefunden. Nichts zu bereinigen.", "No logs found. Nothing to clean up."},
        {"Keine Platzersparnis möglich.", "Cleanup would not reduce the database size."},
        {"Vergleiche verbleibende Daten …", "Comparing retained data …"},
        {"Es sind noch Protokolle enthalten.", "Log records remain."},
        {"Sichere Original und setze geprüfte Datenbank ein …", "Backing up the original and switching to the verified database …"},
        {"Aktiv vorher ", "Active database before cleanup "},
        {", jetzt ", ", now "},
        {".\r\nVerkleinert um ", ".\r\nReduced by "},
        {" Schlüssel und Werte unverändert.\r\nAuf dem Laufwerk noch keine Ersparnis. Die Originaldaten liegen in der Sicherung.\r\n\r\n", " keys and values unchanged.\r\nNo disk space freed yet. The backup still contains the original data.\r\n\r\n"},
        {"Unzulässiger Sicherungsordner.", "Invalid backup folder."},
        {"Prüfe gewählte Sicherung …", "Checking the selected backup …"},
        {"Fehler in der Rücksicherung.", "Restore verification failed."},
        {"Razer-Profil nicht gefunden.", "Razer profile not found."},
        {"Fehlender Datenbankordner wiederhergestellt.", "Missing database folder restored."},
        {"Sichere bisherigen Stand …", "Backing up the current database …"},
        {"Wiederhergestellt. Größe ", "Restored. Size "},
        {".\r\nVorheriger Stand gesichert in\r\n", ".\r\nPrevious database backed up in\r\n"},
        {"Hierfür eine automatische Sicherung und ein anderes lokales Laufwerk auswählen.", "Select an automatic backup and a different local drive."},
        {"Ziel nicht zulässig.", "Invalid destination."},
        {"Die Ausgangssicherung hat sich geändert.", "The source backup has changed."},
        {"Ziel geprüft. Gebe Platz auf dem Quelllaufwerk frei …", "Destination verified. Freeing space on the source drive …"},
        {"Geprüfte Kopie liegt in ", "Verified copy saved in "},
        {". Alte Sicherung nur teilweise entfernt. ", ". The old backup was only partially deleted. "},
        {"Sicherung ausgelagert nach\r\n", "Backup moved to\r\n"},
        {"\r\nDateigröße ", "\r\nFile size "},
        {". Freier Platz auf ", ". Free space on "},
        {" um ", " increased by "},
        {" gestiegen (Momentaufnahme).", " (current estimate)."},
        {"Nur automatische Datenbanksicherungen im lokalen THX-Sicherungsordner sind zulässig.", "Only automatic database backups in the local THX backup folder are allowed."},
        {"Die Sicherung enthält zusätzliche oder fehlende Dateien. Es wird nichts gelöscht.", "The backup contains extra or missing files. Nothing will be deleted."},
        {"Ungültige Prüfliste.", "Invalid checksum manifest."},
        {"Ungültige Dateigröße.", "Invalid file size."},
        {"Keine vollständige Datenbanksicherung.", "Incomplete database backup."},
        {"dd.MM.yyyy   HH:mm:ss", "yyyy-MM-dd   HH:mm:ss"},
        {"Vor Wiederherstellung", "Before restore"},
        {"Vor Bereinigung", "Before cleanup"},
        {"Der gewählte Stand hat sich geändert. Bitte neu auswählen.", "The selected backup has changed. Select it again."},
        {"Aktive Datenbank nicht gefunden oder Pfad nicht eindeutig. Sicherung bleibt erhalten.", "Active database missing or ambiguous path. The backup will be kept."},
        {"Dateibestand hat sich geändert.", "The list of files has changed."},
        {"Schreibgeschützte Datei. Abbruch.", "Read-only file. Operation stopped."},
        {"Schreibgeschützte Prüfliste.", "Read-only checksum manifest."},
        {"Lösche Sicherung   ·   ", "Deleting backup   ·   "},
        {"Datei verändert.", "File has changed."},
        {"Abbruch nach ", "Stopped after "},
        {" von ", " of "},
        {" Dateien. Die Sicherung ist eventuell unvollständig. ", " files. The backup may be incomplete. "},
        {"Sicherung gelöscht   ·   ", "Backup deleted   ·   "},
        {"\r\nFreier Platz auf ", "\r\nFree space on "},
        {" gestiegen (Momentaufnahme).\r\nDie aktive THX-Datenbank und der Filter blieben unverändert.", " (current estimate).\r\nThe active THX database and filter were left unchanged."},
        {"Unbekannte oder inkonsistente THX-Datenbank. Kein Austausch möglich.", "Unsupported or inconsistent THX database. Cannot replace it."},
        {"Einstellungen", "Settings"},
        {"Sprache", "Language"},
        {"Programmsprache", "Display language"},
        {"Änderungen werden sofort übernommen.", "Changes take effect immediately."},
        {"Sprache gespeichert", "Language saved"},
        {"Deine Auswahl gilt für dieses Windows-Benutzerkonto.", "Your choice is saved for this Windows account."},
        {"Die Sprachauswahl konnte nicht gespeichert werden.", "Could not save your language preference."},
        {"Die Auswahl ändert nur die Sprache des Tools. THX und deine Audioprofile bleiben unverändert.", "This setting only changes the language of the utility. THX and your audio profiles stay unchanged."},
        {"Über das Programm", "About"},
        {"Inoffizielles Hilfsprogramm für THX Spatial Audio", "Unofficial utility for THX Spatial Audio"},
        {"MIT-Lizenz", "MIT License"},
        {"Weiter", "Continue"},
        {"Sprache wählen", "Select language"},
        {"Deutsch ausgewählt", "German selected"},
        {"Englisch ausgewählt", "English selected"},
        {"Für den Sprachwechsel kann THX geöffnet bleiben.", "You can keep THX running when switching languages."},
        {"Die Auswahl wird lokal gespeichert. Ein Neustart ist nicht nötig.", "Your choice is saved locally. No restart is required."},
    };
    internal static bool IsEnglish {get; private set;}
    internal static string Get(string text){
        string translated;
        return IsEnglish && English.TryGetValue(text,out translated)?translated:text;
    }
    static string file;
    internal static void Init(){
        Load(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
             @"THX-Log-Fix\Community\language.txt"),CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
    }
    internal static void Load(string preference,string systemLanguage){
        file=Path.GetFullPath(preference);
        bool english=!String.Equals(systemLanguage,"de",StringComparison.OrdinalIgnoreCase);
        try{
            Archive.Safe(file);
            var info=new FileInfo(file);
            if(info.Exists&&info.Length<=12){
                string code=File.ReadAllText(file,Encoding.UTF8).Trim();
                if(code=="en"||code=="de")english=code=="en";
            }
        }catch(IOException){}catch(UnauthorizedAccessException){}catch(InvalidDataException){}
        Apply(english);
    }
    static void Apply(bool english){
        IsEnglish=english;
        var culture=CultureInfo.GetCultureInfo(english?"en-US":"de-DE");
        CultureInfo.DefaultThreadCurrentCulture=culture;
        CultureInfo.DefaultThreadCurrentUICulture=culture;
        Thread.CurrentThread.CurrentCulture=culture;
        Thread.CurrentThread.CurrentUICulture=culture;
    }
    internal static void Select(bool english){
        string temp=file+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            Archive.Safe(file);
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            using(var output=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                var bytes=Encoding.ASCII.GetBytes(english?"en":"de");
                output.Write(bytes,0,bytes.Length);
                output.Flush(true);
            }
            Archive.Safe(file);
            if(File.Exists(file))File.Replace(temp,file,null);
            else File.Move(temp,file);
            Apply(english);
        }catch(Exception e){
            throw new IOException(Get("Die Sprachauswahl konnte nicht gespeichert werden.")+"\r\n"+e.Message,e);
        }finally{
            try{if(File.Exists(temp))File.Delete(temp);}catch(IOException){}catch(UnauthorizedAccessException){}
        }
    }
}
