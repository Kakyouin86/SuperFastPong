# SUPER FAST Pong!: changelog 2026-12-17, revision: diagnostics, F2 cheat panel, settings, fast ball fix, infotips, shared tools (#PONG-FASTBALL1, #PONG-DIAG1, #PONG-CHEATS1, #PONG-SETTINGS1, #OSAKA-SKIP3, #PONG-LOGO-SIZE1, #PONG-TIPS1, #PONG-TOOLS1)

### Summary
```
Revision: fast ball no longer goes through paddles or walls (#PONG-FASTBALL1); sharp intro logo; diagnostics in the log (#PONG-DIAG1); F2 cheat panel and settings (#PONG-CHEATS1); infotips; shared tools (#PONG-TOOLS1)
```

### Description
```
FAST BALL (#PONG-FASTBALL1). The ball speeds up x1.3 per bounce and its collider is a trigger: from about 10 bounces on it moved further in one physics step than a paddle is wide and went through it (a point with the paddle in place) or through a wall. Now it follows its own path before every physics step and bounces on every wall or paddle on it (corners and moving paddles too), at any speed. Play test, two Auto paddles: guard off, 6 of 6 points were the ball through a paddle or out through a wall; guard on, 0 of 12. Settings > Ball > Fast Ball Guard (On; Off = as in v2.0). The bounce sound plays on a real bounce only.
LOGO (#OSAKA-SKIP3). The skip and the end of the wait could both load the game; one load now, and the fades no longer fight. The skip choice is in the settings, as in the other games (default as before: key, button or click). The cheat key never skips it.
LOGO SIZE (#PONG-LOGO-SIZE1). The Osaka Studios logo (4000x2400) was imported at 2048 and drawn blurry: Max Size 4096, as in the newer games.
DEFAULTS (#PONG-DEFAULTS1). Paddle Speed, Score Coordinates and Next Scene defaults now match the scenes (no scene changed).
DIAGNOSTICS (#PONG-DIAG1). The shared [Diag] lines in the Console and the Player.log: start, scenes, focus, timeScale, slow frames, errors with context, summary. Pong's own: every serve, every point (score, ball speed, bounces), fast-ball hits, logo skip, every cheat. Tools > Diagnostics.
CHEATS (#PONG-CHEATS1). F2 in every build, as in the other games: points, reset score, serve again, speed-up off, Auto P1 / Auto P2 (the paddles play by themselves), game speed, hide UI, go to scene. The same buttons in Tools > SUPER FAST Pong Settings, "QA cheats (Play only)".
SETTINGS (#PONG-SETTINGS1). Cheat panel On / Off and key, Fast Ball Guard, Osaka Studios Skip: enums with infotips, Restore Defaults on top.
INFOTIPS (#PONG-TIPS1). Every field of the game's scripts has its infotip and every script its summary.
TOOLS (#PONG-TOOLS1). The shared checkers and tool windows, the same files as in the other games: Tools > Checkers (Animation, Missing Reference / Script, Scene Integrity, Sprite...), Asset Renamer, Find Asset References, Unused Asset Analyzer, Trailer Tools, Hierarchy Color...
Git: local tags v2.0-itch (the itch.io version) and pre-revision-2026-12-17.
```

- **Files:** `Ball.cs`, `GameController.cs`, `Paddle.cs`, `OsakaStudios.cs`, `SuperFastPongSettings.cs`, `Osaka Studios - 15 (Logo).png.meta` (changed); `SuperFastPongCheatPanel.cs`, `Editor/SuperFastPongSettingsEditor.cs`, `SharedToolsProjectRuntime.cs` (new, this game's); `Editor/SharedToolsProject.cs` (this game's values for the tools); the shared tools and `Diagnostics/` (new, identical in every project). No scene and no prefab changed.
- **To undo the logo size:** Max Size back to 2048 in the picture's Inspector.
- **Checked:** see `Revision-Pong-2026-12-17.md`, section 6.
- **To undo:** `git show pre-revision-2026-12-17:<path>` for a changed file; delete the new ones with their `.meta`. One switch at a time: Settings > Fast Ball Guard = Off, Cheat panel = Off, Tools > Diagnostics off.

### To test (Leo)
The list is in `Revision-Pong-2026-12-17.md`, section 7.
