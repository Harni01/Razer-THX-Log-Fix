# Razer THX Log Fix

**Inoffizieller Razer THX Spatial Audio Log Fix · v0.1 · Deutsch und Englisch**

Bei manchen Installationen der eigenständigen THX Spatial Audio App sammeln sich viele wiederkehrende Info-Meldungen in der lokalen Razer-Datenbank. Der Fix filtert einen bestimmten Protokollaufruf in fünf bekannten Cache-Skripten. Die Funktionen für Warnungen und Fehler bleiben erhalten. Die Bereinigung alter Protokolle ist optional.

[English](README.md) · [Deutsche Anleitung](Anleitung.txt) · [Versionshinweise](RELEASE_NOTES.de.md) · [MIT-Lizenz](LICENSE.txt)

![Status aller fünf Komponenten](docs/overview-de.png)

*Diese Beispielansicht zeigt den Filterstatus im Cache. SSD-Schreibzugriffe und Audioausgabe werden dabei nicht gemessen.*

## Vor dem Start

Das Windows-Paket `Razer-THX-Log-Fix-v0.1-win-x64.zip` enthält die fertige `THX_Log_Fix.exe`. Nach dem Entpacken kannst du sie direkt starten.

- Für Windows x64 mit .NET Framework 4.8 und dem Standardprofil von RzAppEngine. Das Projekt ist unabhängig von Razer und THX.
- Die Referenzinstallation verwendete THX Spatial Audio 1.0.4.3 und RzAppEngine 1.14.0.0. Das Programm prüft Cache-Aufbau, Prüfsummen und die Inhalte aller fünf Skripte. Die Versionsnummern allein reichen nicht aus.
- Die EXE ist unsigniert. Prüfe nach dem Aktivieren die Wiedergabe und deine Audioprofile.
- Behalte eine private Sicherung. Änderungen am Cache können den App-Start beeinträchtigen. Der Fix aktiviert keinen Raumklang in Synapse und repariert keine Audiotreiber. Die E/A-Werte des Task-Managers allein erlauben keine Aussage über den SSD-Verschleiß oder die Ersparnis.

## Sprache auswählen

Öffne **Einstellungen** (**Settings**) und wähle **Deutsch** oder **English**. Das Tool wechselt die Sprache sofort. Beim ersten Start ist auf deutschsprachigen Windows-Systemen Deutsch voreingestellt, sonst Englisch. Windows-Dialoge wie die Ordnerauswahl können der Systemsprache folgen.

![Einstellungen für die Programmsprache](docs/settings-de.png)

## Fix aktivieren oder entfernen

1. Entpacke die Windows-ZIP in einen eigenen, beschreibbaren Ordner.
2. Öffne `THX_Log_Fix.exe`. Beim Start prüft das Tool den Status, ohne den Fix anzuwenden.
3. Beende THX Spatial Audio und/oder 7.1 Surround Sound. Lass beide Apps während der Bearbeitung geschlossen. Wähle **Aktualisieren**.
4. Wenn alle fünf Originalskripte erkannt werden, wähle **Fix aktivieren**. Das Tool sichert und prüft zuerst die Skriptinhalte. Bei Abweichungen bricht es ab. Ändere die Prüfsummen nicht von Hand.
5. Sobald der Fix erfolgreich installiert ist, starte THX erneut und teste Wiedergabegerät, Raumklang und Profile. Der Fix bleibt auch nach einem Systemneustart aktiv. Ein Razer-Update oder das Leeren des Caches kann ihn zurücksetzen.
6. Zum Entfernen des Fixes beende erneut THX Spatial Audio und/oder 7.1 Surround Sound und wähle **Fix entfernen**. Das Tool setzt die geprüften Originalskripte ein und behält lokale Metadaten bei. Die App kann den kompilierten Zusatzcache neu erzeugen.

## Automatische Filtersicherung

Ist der Fix ganz oder teilweise aktiv, ergänzt das Tool fehlende Sicherungsdateien automatisch. Dazu müssen die Audio-Apps geschlossen und alle fünf Skripte erkennbar sein.

Das Tool sucht zuerst in älteren Sicherungen nach dem Originalskript. Findet es keine passende Kopie, stellt es das Original aus dem geänderten Skript wieder her. Vor dem Speichern prüft es jede Datei.

**Fix entfernen** wird erst nach Prüfung aller fünf Originale verfügbar. Die Automatik verändert weder den Filter noch die aktive Datenbank oder alte Sicherungen. Eine beschädigte Datei im neuen Sicherungsordner wird nicht überschrieben. **Erneut versuchen** zeigt den Fehler an. Die reine Statusprüfung mit `/check` erzeugt keine Sicherungen.

## Optionale Bereinigung und Wiederherstellung

**Datenbank → Bereinigen** entfernt bisherige Protokolle einschließlich alter Warnungen und Fehler. Dafür müssen die Skripte und das Datenbankformat erkannt werden. Das Tool erstellt eine neue Datenbank, vergleicht die beibehaltenen Schlüssel und Werte bytegenau und verschiebt das Original in eine lokale Sicherung. Bei einer Unterbrechung kann eine manuelle Wiederherstellung nötig sein. Lass THX bis zur Abschlussmeldung geschlossen.

Prüfe Ton und Profile, bevor du Sicherungen entfernst. Erst **Auslagern** auf ein anderes Laufwerk oder endgültiges **Löschen** gibt den Platz auf dem ursprünglichen Laufwerk frei. **Wiederherstellen** ersetzt die gesamte Datenbank einschließlich Anmeldedaten. Die ausgewählte lokale Sicherung wird aktiv. Die bisherige Datenbank wird gesichert, sofern vorhanden. Stelle nur eigene, vertrauenswürdige Kopien wieder her.

## Datenschutz

Das Tool hat keinen Netzwerkclient und keine Telemetrie. Filtersicherungen, automatische Datenbanksicherungen und die Sprachwahl in `language.txt` liegen unter `%LOCALAPPDATA%\THX-Log-Fix\Community`. Die Ordnernamen bleiben in beiden Sprachen gleich. Separate Kopien landen im gewählten Ordner.

Das Tool erstellt die Diagnosedatei `LogFix.log` neben `THX_Log_Fix.exe` erst bei bestimmten Aktionen, etwa wenn du den Fix aktivierst oder entfernst, die Datenbank bereinigst oder eine Sicherung erstellst. Auch bei einem Fehler kann die Datei entstehen. Wenn du das Tool nur öffnest und den Status ansiehst, ist es normal, dass die Datei fehlt. Sie kann lokale Ordnerpfade enthalten, in denen dein Windows-Benutzername sichtbar ist.

**Teile keine Cache-Dateien, Sicherungen, Datenbanken oder Protokolle.** Schwärze persönliche Angaben auf Screenshots, bevor du sie teilst.

Wenn du einen Fehler meldest, nenne deine Windows- und App-Version und beschreibe, wo der Fehler auftritt. Entferne persönliche Angaben aus dem Fehlertext, bevor du ihn teilst.

Das Projekt enthält keine Originalskripte von Razer, Benutzerprofile oder Datenbankkopien.

## Lizenz

Razer THX Log Fix steht unter der [MIT-Lizenz](LICENSE.txt). Bei Weitergabe von Kopien oder wesentlichen Teilen der Software müssen Copyright- und Erlaubnishinweis erhalten bleiben. Die Lizenz gilt für das Tool und seine Dokumentation. Sie räumt keine Rechte an Software, Namen oder Logos von Razer oder THX ein.
