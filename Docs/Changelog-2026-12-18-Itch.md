# SUPER FAST Pong!: changelog 2026-12-18, today's last v3.0 builds on itch.io (#ITCH-UP5)

### Summary
```
itch.io: the 12:24-12:32 v3.0 builds uploaded in place (#ITCH-UP5)
```

### Description
Leo, 2026-12-18: "subir a itch todos los juegos de nuevo, actualizar la pagina, notas (devnotes) si hace falta ... NO RENOMBRAR zips ... CHECKEA que tengan sentido, anden"; only the zips he left in `Builds/`.

- **Uploaded:** the four zips in `Builds/` (Windows 12:27, Mac 12:24, Linux 12:30, Web 12:32) replaced the v3.0 rows of the morning upload (#PONG-ITCH4) in place, same names (platforms and download counts kept). The web one is ticked again as played in the browser; frame 960 x 540 as before.
- **Page:** already said December 18, 2026; the v2.0 rows were already hidden. The v3.0 devlog was already posted (#PONG-DEVLOG1): nothing new to say, so no second one.
- **Same version number:** these builds add the later fixes of today (logo aspect, web size, Gzip) to the v3.0 already up; the zips stay v3.0 (no renaming, nothing rebuilt).
- **How:** the web uploader (Edit project > Upload files), never butler, so the downloads keep Leo's file names. The zips were served for a few minutes from 127.0.0.1 (CORS only for https://itch.io) and handed to itch's own file picker; the server was stopped after.
- **Checked before uploading:** the four zips open with no CRC error and hold one folder each (the Mac one with its permissions .txt); the version in ProjectSettings is 3.0, the same as the zip names; the Windows build ran 25 s headless with no exception and logged version 3.0; the Web build loaded to its first screen from a local server with no console error. **Checked after:** the public page lists the three downloads, the web game loads in its frame, and the date says December 18, 2026 in both languages. A point was scored in the headless Windows run. Not played beyond the first screens; the Mac and Linux builds were not run.
- **To undo:** upload the morning's zips again with the same names.
