# SUPER FAST Pong!: revision 2026-12-17 (bugs, diagnostics, cheats, settings, tools)

Leo, 2026-12-17: update the old games: "Revisar bugs, escapes, posibles problemas de codeo. Infotips en los codigos. Migrar todas las tools que apliquen. DIAGNOSTICOS!!! guardar todo en los log. Despues revisar los Not Used y missing y animaciones rotas", and "f2, settings, cheats! Eso tambien". Pong is the first of the old games.

**Before touching anything:** two local git tags (not pushed): `v2.0-itch` = the version on itch.io (`f425581`), `pre-revision-2026-12-17` = the repo just before this revision (`c6c58fd`). To see or take back any file as it was: `git show pre-revision-2026-12-17:<path>`.

## 1. Bugs found and fixed

| # | What was wrong | Done | If it fails |
|---|---|---|---|
| #PONG-FASTBALL1 | **The ball went through paddles and walls when fast.** It speeds up x1.3 per bounce and its collider is a trigger: a trigger only sees what the ball overlaps at the end of a physics step. From about 10 bounces on (20 u/s and up) the ball moved further in one step than a paddle is wide and came out on the other side: a point for the other player with the paddle in place, or the ball lost through a wall. Measured: section 6. | `Ball.cs`: before every physics step the ball follows its own path for that step by hand (box casts) and bounces on every wall or paddle it reaches in it, two or more in one step too (a corner), with the paddles' own movement during the step counted; then it is placed so that the physics step ends it exactly where that path ends. The bounce itself is the v2.0 code (angle, x1.3, sound). More than 8 bounces in one step (thousands of u/s) and the ball waits where the last one left it. Setting **Ball > Fast Ball Guard** (On by default; Off = as in v2.0, live). Logged as `[Diag] EVENT [Ball] Fast Ball Guard: N hit(s) in one step (...)` when the trigger alone could have missed it. | Settings > Fast Ball Guard = Off brings back the v2.0 behaviour at once (live). |
| #PONG-SOUND1 | The bounce sound also played when the ball touched a paddle from behind (after a point) without bouncing. | The sound plays on a bounce only. The trigger and the guard check the direction, so a hit is never bounced (or heard) twice. | `git show pre-revision-2026-12-17:Assets/Scripts/Ball.cs` |
| #OSAKA-SKIP3 | Osaka Studios logo: the skip and the end of the wait could both load the game (two loads), and a skip during the fade in left two fades fighting over the same picture. Any key skipped it, so the cheat key and clicks on the cheat panel did too. | One load only (`loading` flag); the fade out stops the fade in; the Cheat Panel Key and presses made while the panel is open never skip. The skip choice moved to the settings (**Osaka Studios logo**: Key Button Or Click (default, as before) / Key Or Button Only / No Skip), as in the other games. The old bool *Any Button Switches Scene* (on) is the default. | `git show pre-revision-2026-12-17:Assets/Scripts/OsakaStudios.cs` |
| #PONG-PADDLE1 | `Paddle.cs` called `GetComponent<Rigidbody2D>()` every frame and built the axis name every frame. | Cached in `Awake`. Same behaviour. | — |
| #PONG-LOGO-SIZE1 | **The Osaka Studios logo of the intro was blurry:** the picture is 4000x2400 and it was imported at 2048 (Max Size), so Unity drew it at half size. The newer games already had it at 4096. | `Osaka Studios - 15 (Logo).png`: Max Size 4096 (Default platform, the others follow it), the same file settings as in those two. Point filter and no compression stay. | Set Max Size back to 2048 in its Inspector. |
| #PONG-HUD-CLEAN1 | Leo: the social icons and the "v3.0" text covered the top of the field (this game has no menu, so they sat on the game screen). | Settings **Social Icons = Hidden** (was Shown) and the new **Version Label** (Hidden / Shown, default Hidden, live). Nothing deleted from the scene: Shown brings them back. | Settings > Social Icons / Version Label = Shown. |
| #OSAKA-INTRO2 | The intro was not the same as in the other games: the logo was 2000x1200 on a 1920x1080 canvas that matched the width (cut at the sides, bigger than the screen), and a skip cut to the game at once. | Like the other games' intro: logo 1920x1080 at scale 1, canvas Expand (the UI rule of the other games), the fade object named *Black Fade Screen Image*, and a skip fades to black in **Skip Fade Duration** (0.5 s) before the game loads. The intro sound is the same "Yooo" as in the other games (same audio, MP3 here, WAV there); now it also fades out with the fade to black (**Fade Sound With Screen**, On), so a skip no longer cuts it in the middle. | `git show pre-revision-2026-12-17:"Assets/Scenes/Osaka Studios.unity"` |
| #PONG-SCENES1 | Scene names without the build number. | `Osaka Studios` > `00 - Osaka Studios`, `Game` > `01 - Game`, as in the other games (same GUIDs, `.meta` moved with them); Build Settings and Next Scene follow. | Rename back and fix Next Scene in the logo's Osaka Studios Script. |
| #PONG-NOTUSED1 | Files nothing in the game uses, outside `Not Used`. | Renamed with " (Not Used)" (kept, as in the other games): the two `ping_pong` pictures, Osaka Studios logos 01 and 16, the original `boing1.wav`. The three *SUPER FAST Pong! - Logo* pictures are marketing: moved to `Marketing/Logos` (outside Unity). | `git mv` back. |
| #PONG-GOAL-SFX1 | New (Leo): no sound when a player scores. | Settings **Sound > Goal Sound**: Off / Arcade Jingle (default) / Double Blip / Sweep Up, live. Three original 8-bit sounds made by `Tools/make_goal_sfx.py` (synthesized, no licence), same loudness, in `Assets/Sounds/Goal - ...`; played by a 2D AudioSource on the Game Controller of `01 - Game`. Cheat points make no sound. | Settings > Goal Sound = Off. |
| #PONG-GOAL-SFX2 | Leo: the first goal sounds were far too loud ("me dejaste sordo"): square waves at -9 dBFS mean. | Four new soft ones (no square waves, every note dies away by itself), all at -20 dBFS mean, softer than the intro's Yooo: **Soft Chime**, **Marimba Up** (default, Leo's final pick), **Coin**, **Warm Pluck**. New **Goal Volume** (0 to 1) under Goal Sound. The first three stay as `Goal - ... (Not Used).wav`; their enum numbers (1-3) are not reused. | Settings > Goal Volume down, or Goal Sound = Off. |
| #PONG-LIGHT1 | `01 - Game` pointed at a Lighting Settings asset that was never in the repo (since the first commit, 2021): a dead reference (found by `Tools/audit_dead_guids.py`). Pong has no lights, so nothing showed. | `m_LightingSettings` cleared (`{fileID: 0}`, as in `00 - Osaka Studios`): Unity's default lighting. | `git show` the line back. |
| #PONG-DEFAULTS1 | Scene Defaults Checker: three script defaults did not match what the scenes use (Paddle Speed 1 vs 8, Score Coordinates 5 vs 6, Next Scene empty vs "Game"). | The script defaults are now the scenes' values (a new paddle or game controller comes out right). No scene changed. Paddle 02's Player Index 2 stays a per-object value. | — |

**Checked and not changed** (they work; changing them would change the game):

- (2026-12-24: there is a pause with an exit now, #PONG-PAUSE1, and the paddles are fixed, #PONG-PADDLE2.) The match has no end and no pause; Esc does nothing during the match (only closes the cheat panel). In a fullscreen build the only way out is Alt+F4 / Cmd+Q. **For Leo:** a pause / quit on Esc would be a new feature: say if you want it (as an option, Off by default).
- The ball's speed has no top: after a long rally it gets too fast to see (and to return). With the guard on it no longer goes through anything, however fast.
- The paddles are dynamic bodies with no constraints (rotation and X not frozen). At the players' speed (8 u/s) they only touch the walls flat; in the test with the guard off, the cheat's Auto paddles (which move as fast as needed) slammed into a wall chasing a lost ball. The Auto paddles now aim inside the walls only. Freezing rotation and X would be a scene change: **for Leo**, say if you want it.
- The ball is served at once after a point, in a random diagonal (as in v2.0).

## 2. Diagnostics (#PONG-DIAG1)

The shared diagnostics (`Assets/Scripts/Diagnostics/GameDiagnostics.cs` + `GameDiagnosticsSettings.cs`, the same files as in the other games): they create themselves in Play, nothing to put in a scene. Everything goes to the Console and the log as `[Diag]` lines: start (game version, Unity, Editor / build, platform, screen, quality), scenes loaded, timeScale changes, focus lost / back, screen changes, slow frames, every error with its context (repeated ones counted), and a summary when Play stops or the game closes.

Pong's own lines (`GameDiagnostics.Event`):

- `[Ball] Served: velocity (x, y)` on every serve.
- `[Score] Point for player N: a - b (ball at S u/s after B bounces)` on every point.
- `[Ball] Fast Ball Guard: hit on '<object>' at S u/s ...` when the guard caught a hit the trigger could have missed.
- `[Logo] Skipped` when the Osaka Studios logo is skipped.
- `[Cheats] ...` for every cheat (also as a plain `[Cheats]` line).

Tools > Diagnostics turns it on / off (on by default); Tools > Diagnostics Settings chooses what is written. Where the log is: README, "Diagnostics".

## 3. Cheat panel F2 + settings (#PONG-CHEATS1, #PONG-SETTINGS1)

`SuperFastPongCheatPanel.cs`: the same panel, look and behaviour as the other games' (top left, dark, yellow titles, green ON switches, hover explanation, scene list on the right, F2 / Esc / click outside closes it, every build, release too). It spawns itself. Pong's cheats:

| Section | Buttons |
|---|---|
| Score | P1 +1, P2 +1, Reset score |
| Ball | Serve again (new ball at the centre, no point), Speed-up: OFF (the ball keeps its speed) |
| Paddles | Auto P1, Auto P2 (the paddle plays by itself, perfectly: with both on, a rally goes on until the ball is very fast, the test for #PONG-FASTBALL1) |
| Speed | x0.25 to x6 (Time.timeScale) |
| Screen | Hide UI (scores, version, icons) |
| Go to scene | the two scenes of the build |

`SuperFastPongSettings` (Tools > SUPER FAST Pong Settings) got, all as enums with infotips: **Cheat panel** (On / Off), **Cheat Panel Key** (F2), **Fast Ball Guard** (On / Off), **Osaka Studios Skip**. Its Inspector (`SuperFastPongSettingsEditor.cs`) has **QA cheats (Play only)** under the fields: the panel's buttons, the same code. "Restore Defaults" on top (shared `SettingsResetDefaultsHeader`).

If it fails: Settings > Cheat panel = Off removes the panel at once (every cheat back to normal).

## 4. Infotips (#PONG-TIPS1)

Every public field of the game's scripts has a `[Tooltip]` (rest the mouse on its name in the Inspector) and every class a summary at the top: `Ball`, `GameController`, `Paddle`, `OsakaStudios`, the settings and the panel. The shared files already had theirs.

## 5. Shared tools (#PONG-TOOLS1)

Copied as they are in the other games (byte-identical, same GUIDs), all compile in Unity 2020.3:

- Editor: Animation Checker, Animation Event Checker, Missing Reference Checker, Missing Script Checker, Missing Scripts Cleaner, Scene / Prefab Defaults Checker, Scene Integrity Checker, Sprite Pivot Checker, Sprite Settings Checker, Play Mode Run Settings (Tools > Checkers), Asset Renamer, Create Animated Effect Object, Find Asset References, Sorting Layer Checker, Sprite Sheet Slicer, Trailer Tools (+ settings), Unused Asset Analyzer, Hierarchy Color (drawer, data, picker), Inspector Live Repaint, Settings Reset Defaults Header, Shared Tools Styles, Editor Destroyed Selection Guard, Game Diagnostics Menu.
- Runtime: Game Diagnostics (+ settings), Scene Defaults Checker Runtime, Defaults Checker Ignore Attribute, Hierarchy Color Marker / Style, Destroy This Game Object (the basic version, needed by Create Animated Effect Object).
- Not brought (nothing to use them on here): the DOTween menu tool, the adventure-game opening builder.
- What belongs to Pong: `Assets/Scripts/Editor/SharedToolsProject.cs` (menu numbers, skip list: TextMesh Pro, "(Not Used)", packages; trailer and Hierarchy Color asset paths) and `Assets/Scripts/SharedToolsProjectRuntime.cs` (the defaults checker's values).

## 5b. Compared with the other games (#PONG-TOOLS2, Leo: "Infotips? Tools? Todo pasado? Fonts? Marketing?")

- **Infotips:** every public field of Pong's own scripts has one (Ball, GameController, Paddle, OsakaStudios, cheat panel, settings, the menu icon / version scripts, DestroyThisGameObject); every class has its summary. The shared files are as in the other games.
- **Editor tools:** all the shared ones that the other 2020.3 game has; its extra files are its own (DOTween menu, its opening builder, its settings). From the newer games: `BuildCompressionTools` not needed (Pong's Build already passes LZ4HC, and the tool is off the menu there too); the layer / sorting-layer drawers need attributes Pong does not use.
- **`Tools/` scripts:** the four shared audits copied from the other games (`audit_scene_data`, `audit_dead_guids`, `audit_animators`, `audit_anim_bindings`). Run on Pong: our files 0 missing scripts, 0 missing sprites, 0 unnamed layers, 1 dead reference (fixed, #PONG-LIGHT1); no animations. The rest of their findings are in TextMesh Pro's own examples.
- **Fonts:** the same 112 files as the other games (same names, bytes and GUIDs), "(Not Used)" except the one Pong uses. One difference, fixed (#PONG-FONT1): `Press Start 2 Font.ttf` (the score font, source of `PRSTARTK SDF`) had its own GUID; the other games have the same file with the shared GUID `9d6a069f…`. Now it has the shared one, and `PRSTARTK SDF.asset` points to it (its three source-font fields; the atlas is untouched). Done with Unity closed; checked in a copy: the SDF's source font is `Assets/Fonts/Press Start 2 Font.ttf`, and Score 1, Score 2 and the version text still use `PRSTARTK SDF`. Now the font set is identical to the other games'.
- **Marketing:** `Marketing/` at the root: itch.io covers (+ originals), the page (background, header, description, section headers, theme), screenshots, the Mac fix text, and now the game's three logos (`Marketing/Logos`). Same as the other old games. Pong has no YouTube video and no devlog, so there is nothing for those.

## 6. Checks

**Compile.** Unity 2020.3.49f1's own compiler (Roslyn, C# 8, the project's references and defines): runtime and Editor scripts, 0 errors, 0 warnings.

**Unity, a copy of the project** (`Assets`, `Packages`, `ProjectSettings` copied apart, opened from scratch in batch mode; the repo was never opened): import and compile with no error; then each build scene opened and every checker run:

| | Osaka Studios | Game |
|---|---|---|
| Objects | 7 | 21 |
| Missing scripts / broken references / missing prefabs | 0 / 0 / 0 | 0 / 0 / 0 |
| Scene Integrity Checker | 0 problems | 0 problems |
| Missing Script / Missing Reference Checker | none | none |
| Animation / Animation Event Checker | no clips (the game has no animations) | no clips |
| Scene Defaults Checker | 1 difference (fixed, #PONG-DEFAULTS1) | 3 differences (fixed) |

- Prefab Defaults Checker: the 1 prefab (Ball) matches its script.
- Settings asset: the new options load with their defaults (Cheat panel On, F2, Fast Ball Guard On, skip Key Button Or Click).
- The social icons are all under the Canvas (Hide UI hides them).

**Play test of the fast ball** (Unity's Play Mode test runner on the copy; scene `Game`, Auto P1 + Auto P2 on, one physics step per frame, a rally until the first point; the test file stayed in the copy):

| | Rallies | Ball out through a wall | Ball through a paddle | Bounces before the point | Top speed |
|---|---|---|---|---|---|
| Fast Ball Guard **Off** (v2.0) | 6 | 4 (up to y = 10, walls at 2.9) | 2 | 10 to 15 | 21 to 69 u/s |
| Fast Ball Guard **On** | 12 | 0 (max y = 2.80) | 0 | 18 to 26 | 176 to 1414 u/s |

With the guard on, every point came from the Auto paddle not getting there in time: from about 200 u/s the ball crosses the field in two or three physics steps. Before the last version of the guard, two cases were found and fixed: two hits in one step at a corner (paddle + wall), and a paddle moving during the step.

**Sprites** (Sprite Settings / Pivot Checkers), not changed: they decide how the game looks.

- The game's pictures (`Assets/Art/ping_pong_8bit_*`) are Bilinear and Compressed, not Point / None like pixel art: the glow may be meant to be soft. **For Leo:** say if they should be pixel-sharp.
- The social icons are PPU 32 and the Osaka logos PPU 16: the same as in the other games.
- `Osaka Studios - 01 (Logo).png` is also bigger than its Max Size, but no scene uses it.

**Assets nothing in the build uses** (outside `Not Used` folders, fonts and TextMesh Pro): `Assets/Art/ping_pong_8bit_transp_background_glowy.png`, `Assets/Art/ping_pong_preview.png`, `Assets/Osaka Studios - 01 (Logo).png`, `Assets/Osaka Studios - 16 (Logo).png` (the two logos are the set every game carries), `Assets/Sounds/159376__greenhourglass__boing1.wav` (the original of `Assets/Prefab/Boing.wav`, which is the one used), `Assets/SUPER FAST Pong! - Logo 01/02/03.png` (marketing). Not moved: **for Leo**, say which go to `Not Used`. No used asset sits in a `Not Used` folder (111 files there, none used).

**Not checked:** the cheat panel and the logo with the eyes (IMGUI does not draw in batch mode), a build. Section 7.

## 7. To test (Leo)

- [ ] Open the project in Unity 2020.3.49f1: no red in the Console.
- [ ] No icons and no "v3.0" on the field. Settings > Social Icons / Version Label = Shown brings them back at once.
- [ ] Play from `00 - Osaka Studios`: the logo (sharper now) fades in, waits, fades out, the match starts. Play again and skip it with a key: a short fade to black (half a second), one load, no flicker. F2 on the logo opens the panel and does not skip.
- [x] Goals: each point plays the goal sound. Leo's final pick: **Marimba Up** (the default); Soft Chime, Coin and Warm Pluck stay as choices. (Arcade Jingle, the first pick, was too loud: #PONG-GOAL-SFX2.)
- [ ] Skip the logo with a key in the middle of the "Yooo": the sound fades out with the picture.
- [ ] In the match, F2: the panel opens top left. Auto P1 + Auto P2 ON and watch a long rally: the ball gets very fast and never goes through a paddle or a wall. Then Settings > Fast Ball Guard = Off with the panel still on: sooner or later it goes through (the v2.0 bug).
- [ ] P1 +1, P2 +1, Reset score, Serve again, Speed-up: OFF, the speeds, Hide UI, Go to scene. Esc and a click outside close the panel.
- [ ] Tools > SUPER FAST Pong Settings in Play: the QA cheats rows do the same.
- [ ] The Console shows `[Diag]` lines (start, scenes, points, cheats) and a SUMMARY when Play stops.
- [ ] A Windows build: play a bit, close, open the Player.log (README): the same `[Diag]` lines.
