# Razer THX Log Fix v0.1

**Windows x64 · English and German · unsigned · [MIT License](LICENSE.txt)**

[Deutsch](RELEASE_NOTES.de.md) · [Guide](GUIDE.txt)

Razer THX Log Fix filters repeated informational messages in standalone THX Spatial Audio. Old logs can be removed separately. No driver installation or background service is required.

## Features in v0.1

- Switch between English and German instantly in **Settings**.
- Filter recurring informational messages in five known scripts while retaining warning and error handlers.
- Back up the database, optionally remove old logs or restore your own verified backup.
- With the fix active and audio apps closed, startup or refresh fills missing filter backups using verified originals from earlier backups or verified reconstruction in memory.
- **Remove fix** becomes available after all five SHA-256 checks pass. The filter stays active until you confirm removal.
- Existing backups are never overwritten. Conflicts block removal. Choose **Retry** to see the error.

## Files

- `Razer-THX-Log-Fix-v0.1-win-x64.zip` contains the executable, both guides and the MIT License.
- `Razer-THX-Log-Fix-v0.1-source.zip` contains the source tree, build script, tests, documentation and license.
- `SHA256SUMS.txt` lists both ZIP hashes. Compare the relevant entry using `Get-FileHash -Algorithm SHA256` on the ZIP.

## Compatibility

App updates can reset the filter or change compatibility. The utility does not reapply the filter automatically. Other disk writes may continue.

Independent community utility. No affiliation with Razer or THX.
