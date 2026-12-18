# SUPER FAST Pong!: changelog 2026-12-18d, the Osaka Studios logo keeps its shape (#OSAKA-LOGO-ASPECT1); the application icon is back (#PONG-ICON1)

### Summary
```
The Osaka Studios logo keeps its shape (#OSAKA-LOGO-ASPECT1); the application icon is back: SUPER FAST Pong! - Logo 02 (#PONG-ICON1)
```

### Description
```
The Osaka Studios logo (scene 00 - Osaka Studios, the Image with "Osaka Studios - 15 (Logo)") was drawn 6.7% too wide: the picture is 5:3 and it was stretched to fill a 16:9 box. Preserve Aspect is now on, so it keeps its shape: 1800 x 1080, centred, the same height as before. Same change as in every Osaka Studios game (Leo, 2026-12-18: "todos los juegos IGUALES").
```

- **Checked:** the one line in the scene (m_PreserveAspect 0 -> 1 on the logo's Image), with Unity closed. Not seen in Play yet.
- **If it fails:** the logo looks narrower than before, which is right; if it looks cut or small, check the Image's rect is still the full 1920 x 1080 box.
- **To undo:** Preserve Aspect off on that Image.

### Application icon (#PONG-ICON1)
```
Player Settings > Icon pointed at "SUPER FAST Pong! - Logo 02.png", which #PONG-NOTUSED1 (Changelog-2026-12-17b) moved out of Assets to Marketing/Logos, so builds came out with Unity's icon. The same picture is back in Assets with its original .meta (same GUID), so Player Settings finds it again without any change. Marketing/Logos keeps its copy. Like the other Osaka Studios games, whose icon is their "Logo 02".
```

- **Checked:** the file is byte-for-byte the one that was there before #PONG-NOTUSED1, and its .meta has the GUID Player Settings asks for. Not seen in a build yet.
- **If it fails:** Player Settings > Icon shows "None": the .meta lost its GUID; put back the one in git.
- **Do not** move it to Not Used or Marketing again: Player Settings uses it.
