# Razer THX Log Fix

**Unofficial Razer THX Spatial Audio Log Fix · v0.1 · English and German**

On some systems, the standalone THX Spatial Audio app repeatedly logs the same informational messages in the local Razer database. The fix filters one specific logging call in five known cached scripts. Warnings and errors can still be logged. Removing old logs is optional.

[Deutsch](README.de.md) · [English guide](GUIDE.txt) · [Release notes](RELEASE_NOTES.md) · [MIT License](LICENSE.txt)

![Filter overview showing all five supported components](docs/overview.png)

*This example shows a matching filter in the cache. It does not measure disk writes or verify audio output.*

## Before you start

The Windows package `Razer-THX-Log-Fix-v0.1-win-x64.zip` includes the ready-to-run `THX_Log_Fix.exe`. Extract the ZIP and open the executable.

- Intended for Windows x64 with .NET Framework 4.8 and the standalone app in the default RzAppEngine profile. This is an independent community project with no affiliation with Razer or THX.
- The reference setup used THX Spatial Audio 1.0.4.3 and RzAppEngine 1.14.0.0. The actual checks use the cache layout, checksums and five script hashes. Matching version numbers alone are insufficient.
- The executable is unsigned. Check playback and your audio profiles after applying the fix.
- Keep a private backup. Editing cached files can interfere with app startup. This utility does not enable surround sound in Synapse or fix audio drivers. Task Manager I/O counters alone cannot establish SSD wear or predict savings.

## Choose your language

Open **Settings** (**Einstellungen**) and select **English** or **Deutsch**. The tool switches languages immediately. On first launch, the tool defaults to German if Windows is set to German and to English otherwise. Windows dialogs such as the folder picker may use your system language.

![Language settings in English](docs/settings-en.png)

## Apply or remove the filter

1. Extract the Windows ZIP into its own writable folder.
2. Open `THX_Log_Fix.exe`. At startup, the tool checks the current status without applying the fix.
3. Close THX Spatial Audio and/or 7.1 Surround Sound. Keep both apps closed throughout the operation. Select **Refresh**.
4. If the tool recognizes all five original scripts, select **Apply fix**. The tool backs up and verifies the script contents first. It stops if it finds a mismatch. Do not edit the checksums manually.
5. Once the fix is installed, restart THX and test your output device, spatial audio and profiles. The fix stays active after a system restart. A Razer update or clearing the cache may reset it.
6. To remove the fix, close THX Spatial Audio and/or 7.1 Surround Sound again and select **Remove fix**. The tool restores the verified original scripts and preserves local metadata. The app can regenerate the compiled cache entries.

## Automatic filter backup

If the fix is fully or partially active, the tool automatically restores missing backup files. Both audio apps must be closed and the tool must recognize all five scripts.

The tool first looks for the original script in earlier backups. If it cannot find a matching copy, it recreates the original from the modified script. It checks each file before saving it.

**Remove fix** is available only after all five originals pass verification. Automatic recovery leaves the filter, active database and old backups unchanged. A damaged file in the new backup folder is never overwritten. Select **Retry** to see the error. The `/check` status command does not create backups.

## Optional cleanup and recovery

**Database → Clean up** removes historical log entries, including past warnings and errors. It requires recognized scripts and a supported database layout. The tool builds a new database, compares the retained key/value bytes, and moves the original into a local backup. An interruption between directory moves can require manual recovery. Keep THX closed until the operation finishes.

Check sound and profiles before removing any backup. The old database still occupies space until you move it to another drive (**Move to drive**) or permanently delete it (**Delete**). **Restore** replaces the entire database, including sign-in state. The selected local backup becomes active and the previous database is saved when present. Only restore trusted backups from your own profile.

## Privacy

The executable has no network client or telemetry. Filter backups and automatic database backups live under `%LOCALAPPDATA%\THX-Log-Fix\Community`. Separate copies go to the folder you select. Your preference is stored in `language.txt` under the same Community folder. Backup folder names stay unchanged in both languages.

The tool creates the diagnostic file `LogFix.log` next to `THX_Log_Fix.exe` only when you perform certain actions, such as applying or removing the fix, cleaning up the database or creating a backup. The tool may also create the file if an error occurs. If you only open the tool to view its status, it is normal for the file to be missing. It may contain local folder paths that reveal your Windows username.

**Do not share cache files, backups, databases or logs.** Hide personal details in screenshots before sharing them.

When reporting a problem, include your Windows and app versions and describe where the error occurs. Remove personal details from the error message before sharing it.

This project contains no original Razer scripts, user profiles or database copies.

## License

Razer THX Log Fix is available under the [MIT License](LICENSE.txt). Keep the copyright and permission notices with copies or substantial portions of the software. This license covers the utility and its documentation. It does not grant rights to Razer or THX software, names or logos.
