# SUPER FAST Pong!: changelog 2026-12-17 (b), icons and version hidden, intro as in the other games, scenes renamed, Not Used (#PONG-HUD-CLEAN1, #OSAKA-INTRO2, #PONG-SCENES1, #PONG-NOTUSED1)

### Summary
```
Icons and version off the field (#PONG-HUD-CLEAN1); intro as in the other games (#OSAKA-INTRO2); scenes 00 / 01 (#PONG-SCENES1); Not Used (#PONG-NOTUSED1)
```

### Description
```
ICONS AND VERSION (#PONG-HUD-CLEAN1). They covered the top of the field. Settings: Social Icons = Hidden and the new Version Label = Hidden (both live; Shown brings them back). Nothing deleted from the scene.
INTRO (#OSAKA-INTRO2). The same as the other games': logo 1920x1080 on a canvas that expands (it was bigger than the screen and cut at the sides), and a skip fades to black in half a second before the game loads.
SCENES (#PONG-SCENES1). 00 - Osaka Studios, 01 - Game, as in the other games; Build Settings and the logo's Next Scene follow.
NOT USED (#PONG-NOTUSED1). Five files nothing uses renamed "(Not Used)" (kept); the three game logos (marketing) moved to Marketing/Logos.
```

- **Files:** `SuperFastPongSettings.cs` + its asset, `MenuVersionLabel.cs`, `OsakaStudios.cs`, `Assets/Scenes/00 - Osaka Studios.unity` (renamed and changed), `Assets/Scenes/01 - Game.unity` (renamed only), `ProjectSettings/EditorBuildSettings.asset`, the renamed files, `Marketing/Logos/`.
- **Checked:** compiles (0 errors, 0 warnings); in a copy of the project, Unity's Play Mode test: the intro loads `01 - Game` by itself (15 s), the logo fills the width of the screen, no icon and no version in the game, Shown in the settings brings both back live; the `[Diag]` lines name the new scenes.
- **To undo:** Revision-Pong-2026-12-17.md, section 1, last column.

### To test (Leo)
Revision-Pong-2026-12-17.md, section 7.
