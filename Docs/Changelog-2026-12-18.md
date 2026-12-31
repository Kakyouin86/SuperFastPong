# SUPER FAST Pong!: changelog 2026-12-18, 16:9 picture on every screen (#SCREEN-SHAPE1); itch devlog and screenshots (#PONG-DEVLOG1, #PONG-SHOTS1)

### Summary
```
16:9 picture on every screen, black bars instead of cut sides (#SCREEN-SHAPE1); itch devlog v3.0 (#PONG-DEVLOG1)
```

### Description

- **#SCREEN-SHAPE1** (done in another session, committed here at Leo's word: "comiti y rebuildeo"). `Assets/Scripts/GameScreenShape.cs`, the same file byte for byte as in the other old games: it creates itself in Play and keeps the picture 16:9 on any screen, with black bars instead of cutting the sides. Settings > **Screen**: Keep 16x9 Picture / **Exact 16x9** (default here: the field is drawn for 16:9, so a 21:9 screen showed the camera's blue past the walls) / Fill Screen (as before). Live in Play.
  - `SharedToolsProjectRuntime.cs`: `ScreenShape` reads the setting. `SuperFastPongSettings.cs`: the field and its reader (two comments put back next to the logo setting they describe).
  - `01 - Game.unity`: the score canvas's Screen Match Mode 0 > 1 (Expand, the UI rule of the other games).
  - `ProjectSettings`: Force Single Instance on (a second copy of the game does not open).
  - **For the web frame on itch:** the frame is 960 x 600 (16:10), so with Exact 16x9 the game shows thin black bars above and below. With the rebuild uploaded, the frame goes to **960 x 540** (16:9) so the picture fills it.
  - If it fails: Settings > Screen = Fill Screen (as v3.0 on itch).
- **#PONG-DEVLOG1** Devlog v3.0 posted on itch (ES / EN, for players): https://osakastudios.itch.io/super-fast-pong/devlog/1876179/super-fast-pong-v30-la-pelota-ya-no-atraviesa-nada-the-ball-no-longer-goes-through-anything . Text in `Marketing/Itch.io Devlogs/SUPER FAST Pong! - Devlog 01 (2026-12-18, ES-EN).md` (also in the shared marketing repo).
- **#PONG-SHOTS1** Three new screenshots: see Changelog-2026-12-17f.

### Added later on 2026-12-18 (docs only, nothing in the game changed)
- **#SCREEN-SHAPE1 checked:** compile 0 errors / 0 warnings; Play test on a copy of the project (every build scene: the camera gets the 16:9 viewport with the bars camera under it, the `[Screen]` diagnostics line is written, 0 errors); before/after screenshots at 16:9, 16:10, 4:3 and 21:9 in `Docs/Screenshots/Screen-Shape-2026-12-18` (on 16:10 the paddles were half cut, on 4:3 off the screen). Details: `Revision-Screen-Shape-2026-12-18.md`.
