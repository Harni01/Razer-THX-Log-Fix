# Razer THX Log Fix v0.1

**Windows x64 · Deutsch und Englisch · unsigniert · [MIT-Lizenz](LICENSE.txt)**

[English](RELEASE_NOTES.md) · [Anleitung](Anleitung.txt)

Razer THX Log Fix filtert wiederkehrende Info-Meldungen in der eigenständigen App THX Spatial Audio. Alte Protokolle lassen sich bei Bedarf separat bereinigen. Ein Treiber oder Hintergrunddienst ist dafür nicht nötig.

## Funktionen in v0.1

- Wechsle unter **Einstellungen** direkt zwischen Deutsch und Englisch.
- Der Filter unterdrückt wiederkehrende Info-Meldungen in fünf bekannten Skripten. Die Funktionen für Warnungen und Fehler bleiben erhalten.
- Sichere die Datenbank, entferne bei Bedarf alte Protokolle oder stelle eine eigene geprüfte Sicherung wieder her.
- Bei aktivem Fix und beendeten Audio-Apps ergänzt das Programm fehlende Filtersicherungen beim Start oder Aktualisieren. Es nutzt geprüfte Originalskripte aus älteren Sicherungen oder rekonstruiert den bekannten Originalzustand im Speicher.
- „Fix entfernen“ wird nach fünf erfolgreichen SHA-256-Prüfungen freigeschaltet. Der Filter bleibt bis zur ausdrücklichen Bestätigung aktiv.
- Bestehende Sicherungsdateien werden nicht überschrieben. Bei Konflikten bleibt die Rücknahme gesperrt. „Erneut versuchen“ zeigt den Fehler an.

## Dateien

- `Razer-THX-Log-Fix-v0.1-win-x64.zip` enthält die EXE, beide Anleitungen und die MIT-Lizenz.
- `Razer-THX-Log-Fix-v0.1-source.zip` enthält Quellcode, Build-Skript, Tests, Dokumentation und Lizenz.
- `SHA256SUMS.txt` enthält die Prüfsummen beider ZIPs. Vergleiche den passenden Eintrag mit dem Ergebnis von `Get-FileHash -Algorithm SHA256` für die ZIP.

## Kompatibilität

Razer-Updates können den Filter zurücksetzen oder die Kompatibilität ändern. Der Filter wird nicht automatisch neu installiert. Andere Schreibzugriffe sind weiter möglich.

Unabhängiges Community-Projekt ohne Verbindung zu Razer oder THX.
