# SUPER FAST Pong!: documentation

**Spanish: the game has no Spanish text.** The Mac readme of the build is neutral (tú), and so is any Spanish added later. Confirmed by Leo, 2026-12-25 (#ES-REGISTER1). The itch.io pages and devlogs stay in Argentine Spanish.

Unity 2020.3.49f1. The project is at the root of the repo.

Scenes (`Assets/Scenes`, numbered in build order as in the other games): `00 - Osaka Studios` (the logo), `01 - Game` (the match).

Marketing (itch.io covers, page, screenshots, the game's logos): `Marketing/` at the root of the repo, outside Unity.

| Document | What it is |
|---|---|
| [Changelog-2026-12-16.md](Changelog-2026-12-16.md) | Project at the root, fonts, marketing, build tool; what to test and how to undo |
| [Changelog-2026-12-16b.md](Changelog-2026-12-16b.md) | Five more fonts, "(Not Used)" (#FONTS-SYNC3) |
| [Changelog-2026-12-16c.md](Changelog-2026-12-16c.md) | Unity 2020.3.27f1 > 2020.3.49f1, the security fix (#UNITY-2020-49) |
| [Changelog-2026-12-16d.md](Changelog-2026-12-16d.md) | Icons to Leo's pages; identifier and names (#SOCIAL1, #APP-ID1) |
| [Changelog-2026-12-16e.md](Changelog-2026-12-16e.md) | Icons of the menu chosen in the settings, version 3.0 on the screen: which ones, their order and their links; live outside Play too (#SOCIAL-ROW1, #SOCIAL-LIVE1, #VERSION-LABEL1) |
| [Changelog-2026-12-17.md](Changelog-2026-12-17.md) | Revision: diagnostics in the log, F2 cheat panel, settings, fast ball fix, infotips, shared tools (#PONG-*) |
| [Changelog-2026-12-17b.md](Changelog-2026-12-17b.md) | Icons and version hidden, intro as in the other games, scenes renamed, Not Used (#PONG-HUD-CLEAN1, #OSAKA-INTRO2, #PONG-SCENES1, #PONG-NOTUSED1) |
| [Changelog-2026-12-17c.md](Changelog-2026-12-17c.md) | Goal sound, three versions to choose in the settings; the intro sound fades with the picture (#PONG-GOAL-SFX1, #OSAKA-INTRO2) |
| [Changelog-2026-12-17d.md](Changelog-2026-12-17d.md) | Softer goal sounds, four to choose, and a goal volume (#PONG-GOAL-SFX2) |
| [Changelog-2026-12-17e.md](Changelog-2026-12-17e.md) | Check of infotips, tools, fonts and marketing against the other games; the shared audit scripts; a dead lighting reference cleared; score font with the shared GUID (#PONG-TOOLS2, #PONG-LIGHT1, #PONG-FONT1) |
| [Changelog-2026-12-17f.md](Changelog-2026-12-17f.md) | v3.0 on itch.io (v2.0 hidden, frame 960 x 600, Last update December 17); Itch Embed web template (#PONG-ITCH3, #PONG-WEB-EMBED1) |
| [Changelog-2026-12-18.md](Changelog-2026-12-18.md) | 16:9 picture on every screen (#SCREEN-SHAPE1); itch devlog v3.0 (#PONG-DEVLOG1) |
| [Changelog-2026-12-18b.md](Changelog-2026-12-18b.md) | itch.io: 16:9 builds, frame 960 x 540, new screenshots (#PONG-ITCH4, #PONG-SHOTS2) |
| [Changelog-2026-12-18c.md](Changelog-2026-12-18c.md) | Tools/audit_animators.py reads old controllers instead of stopping (#TOOLS-ANIM1) |
| [Changelog-2026-12-18d.md](Changelog-2026-12-18d.md) | The Osaka Studios logo keeps its shape (#OSAKA-LOGO-ASPECT1); the application icon is back (#PONG-ICON1) |
| [Changelog-2026-12-18e.md](Changelog-2026-12-18e.md) | Web size 960 x 540 like every game (#WEB-SIZE1); Run In Background on (#PONG-PROJECT2) |
| [Changelog-2026-12-18f.md](Changelog-2026-12-18f.md) | Web Gzip + Decompression Fallback like every game (#WEB-GZIP1); README Marketing section complete (#MARKETING-README1) |
| [Changelog-2026-12-18-User-Settings.md](Changelog-2026-12-18-User-Settings.md) | Unity's UserSettings folder (this computer's editor preferences) ignored by git, as in every other game (#GIT-USERSETTINGS1). |
| [Changelog-2026-12-18-Itch.md](Changelog-2026-12-18-Itch.md) | itch.io: the last v3.0 builds of the day uploaded in place (#ITCH-UP5) |
| [Changelog-2026-12-18-Arcade-Tall-Font.md](Changelog-2026-12-18-Arcade-Tall-Font.md) | Arcade Tall 6x11: an original tall, outlined arcade bitmap font (TextMeshPro) in the Fonts folder, plus its generator `Tools/arcade_tall_font.py`; nothing uses it yet; the Bitmap Colored shader it needs added (#ARCADE-TALL-FONT1) |
| [Changelog-2026-12-19-Itch.md](Changelog-2026-12-19-Itch.md) | itch.io: tonight's builds uploaded in place, the hidden v2.0 files deleted, no devlog (#ITCH-UP9) |
| [Changelog-2026-12-24.md](Changelog-2026-12-24.md) | Pause with Resume and Exit and a countdown, paddles fixed in place, the fast ball at a paddle held against a wall, smooth motion, shared tools up to date, four new fonts, the F2 panel keeps its clicks and keys, the mouse pointer hides in builds, no black screen while editing, Mac readme in neutral Spanish (#PONG-PAUSE1, #RESUME-CD1, #PONG-PADDLE2, #PONG-FASTBALL2, #PONG-SMOOTH1, #SFX-RELEASE1, #EDITOR-PACKAGES1, #TOOLS-FIX24, #FONTS-EVEN1, #CHEAT-CLICK1, #CHEAT-INPUT1, #CHEAT-CLOSE2, #CURSOR-HIDE1, #EDIT-BLACK1, #SETTINGS-HIDE1, #FONT-WARN1, #GIT-EOL1, #ES-NEUTRAL1) |
| [Changelog-2026-12-25.md](Changelog-2026-12-25.md) | The match with fingers on a phone or tablet: paddles, pause button, web page; the field reaches the sides of a wide screen, sound on an iPhone, bigger pause (#TOUCH1, #WIDE-FIELD1, #WEB-SOUND1, #PAUSE-BIG1), full screen button, the game's own icon on the web page (#WEB-FULL1, #WEB-ICON1), gamepads and vibration (#GAMEPAD1, #VIBRATE1) |
| [Changelog-2026-12-26.md](Changelog-2026-12-26.md) | The last full pass: no slide after a pause, no shaking under a finger on a slow phone, sharp letters on phones, more gamepads, first ball in Exact 16x9, art without compression, the web game pauses by itself when its page is hidden, gamepad buttons held since before, a click outside the cheat panel (#AUTO-PAUSE1, #GAMEPAD3, #CHEAT-CLOSE3, #PONG-PAUSE2, #TOUCH2, #WEB-PHONE1, #GAMEPAD2, #WIDE-FIELD2, #ART-RAW1, #SETTINGS-TEXT1); silence while the web page is hidden (#WEB-SOUND3) |
| [Changelog-2026-12-27.md](Changelog-2026-12-27.md) | From the first try on a real iPhone: two fingers at once, less work for the phone and the phone page in seven languages (#TOUCH-LIFT1, #DIAG-PHONE1, #STUTTER-CAP1, #WEB-LANG1) |
| [Changelog-2026-12-28.md](Changelog-2026-12-28.md) | A faster first Play after a change (#PLAY-FAST1); A loading bar that only goes forward, no hover sound with fingers, the closed F2 panel costs nothing (#WEB-BAR1, #WEB-BAR2, #WEB-FOR-PHONES1, #FINGER-HOVER1, #GUI-OPEN1); the F2 panel without capitals (#F2-CAPS1); a press that is seen, a blink while the sound of a button that changes the scene is heard (#MENU-PRESS1, #MENU-BLINK1), every button blinks (#MENU-BLINK2), and a sound when the pause opens and closes (#PAUSE-SOUND1), another sound when a button is pressed (#MENU-CONFIRM1); a tap made while loading does not skip the logo (#OSAKA-EARLYTAP1, #PAUSE-SOUND2), the notes of the first screen of one size (#WEB-TEXTSIZE1); on a phone one tap skips the logo, from its first moment (#OSAKA-ONETAP1, #OSAKA-FINGER1); the short sounds are whole on an iPhone (#WEB-SHORTSFX1); an iPhone in silent mode no longer mutes the game (#WEB-RINGER1); the public texts up to date (#DEVLOG-UPDATE1); the infotips up to date (#INFOTIPS2); everything looked at once more, phone fixes only on phones (#REVIEW-ALL1, #STUTTER-CAP2); only this game in its notes (#ONLY-THIS-GAME1) |
| [Changelog-2026-12-30.md](Changelog-2026-12-30.md) | The phone work read again, line by line: the tap that skips the logo moves no paddle, a browser that refuses the sound still loads the game, and what is known and left (#REVIEW-PHONE1); the archive copies in Project Files & Misc named with version and date (#ARCHIVE-NAMES1); v3.01 on itch.io, devlog 02 posted (#ITCH-UP-301); 2026-12-31: screenshots named `<Game> - Screenshot - NN` in every repository (#SHOT-NAMES1); the itch short description saved in `Itch Short Description.txt` (#PROFILE-ORDER1) and its English fixed; an extra trailer line taken out of every commit message, old and new commit numbers in `Commit-Hash-Map-2026-12-31.txt` (#HISTORY-CLEAN1); the GitHub About saved in `Marketing/GitHub About.txt` (#GITHUB-ABOUT1); notes reworded with no tool names (#NOTES-CLEAN1); the "(next build)" page text renamed to the live name and the older texts to Not Used; the itch.io page checked against the new builds (#ITCH-OLD-OUT1); the devlog links complete and the devlog notes up to date (#ITCH-FIX1); the archive copy outside the repo brought up to date (#ARCHIVE-UPDATE1) |
| [Curation-2026-12-24.md](Curation-2026-12-24.md) | Everything done in 2026, checked one by one; what was added, what does not apply, what Leo decided |
| [Revision-Pong-2026-12-17.md](Revision-Pong-2026-12-17.md) | The revision in detail: every finding, what was done, how it was checked and what to do if it fails |
| [Revision-Screen-Shape-2026-12-18.md](Revision-Screen-Shape-2026-12-18.md) | The screen shape in detail, with before/after screenshots (`Screenshots/Screen-Shape-2026-12-18`) |
| [Rescaled-Assets-2026-12-26.md](Rescaled-Assets-2026-12-26.md) | Every picture drawn re-scaled (a scale that is not 1), one by one: its scale, its final PPU and where it is |
| [Transform-Scale-Audit-2026-12-18.md](Transform-Scale-Audit-2026-12-18.md) | Which objects have a scale that is not 1, and how to fix them |

## Settings

**Tools > SUPER FAST Pong Settings** (`Assets/Resources/SuperFastPongSettings.asset`). Every option has an infotip: rest the mouse on its name. "Restore Defaults" at the top puts the values of the code back.

- **Screen > Screen Shape:** how the picture fits a screen that is not 16:9: Keep 16x9 Picture (default: bars above and below on a narrower screen; on a wider one, a phone or 21:9, the field reaches the sides, `WideField.cs`), Exact 16x9 (always the 16:9 picture, bars at the sides too), Fill Screen (no bars, the sides are cut). Live in Play.
- **Cheat panel:** On / Off and its key (F2). On in every build, release too; Off for a build without cheats.
- **Ball > Fast Ball Guard:** On = a very fast ball can no longer go through a paddle or a wall.
- **Ball > Smooth Motion:** On (default) = the ball and the paddles are drawn between the physics steps too. Off = as before.
- **Osaka Studios logo:** how it can be skipped (key, button or click / key or button only / no skip).
- **Sound > Goal Sound / Goal Volume:** the sound of a goal: Off / Soft Chime / Marimba Up (default) / Coin / Warm Pluck, and its volume. The four are original soft sounds made by `Tools/make_goal_sfx.py` (run it again to remake them; their `.meta` and the scene's references stay).
- **Touch > Touch Controls:** On (default) = on a phone or tablet each half of the screen moves its paddle with a finger, and a pause button shows. With a mouse and keys nothing changes. Off = no fingers.
- **Gamepad and Vibration:** Gamepads On (default) = the first gamepad moves the left paddle, the second the right one, Start pauses (one gamepad: its right stick is the right paddle). Vibration: what may vibrate (gamepad, phone, both) and how strong.
- **Mouse > Mouse Pointer:** Hidden In Builds Only (default: it hides when a key is used, comes back with the mouse), Hidden With Keys (in the editor too), Always Visible.
- **Social icons:** Hidden (default: they covered the field) or Shown; which ones, their order and links.
- **Version Label:** the "v3.01" text, Hidden (default) or Shown.
- **Editor > Edit Mode Black Screens:** Hidden (default) = the black fade picture of the logo scene is not drawn while you edit. Play and builds do not change.
- An option that does nothing right now is not shown (the volume with the goal sound off); its value stays.
- Under the settings, **QA cheats (Play only)**: the same buttons as the F2 panel.

## Pause (Esc)

With fingers: the button next to the right score (`Touch Pause Button` in `Pause Menu Canvas`).

Esc in the match stops it and shows RESUME and EXIT; Esc again goes on. Before the match goes on, 1 second is counted down (Resume Countdown in the settings, 0 = at once). Mouse, W / S, the arrows or a gamepad. EXIT closes the game; on the web it goes back to the logo. The key and the volume of its sounds are in the settings (**Pause**); the two sounds and the screen are on `Pause Menu Canvas` in `01 - Game`, where the screen (`Pause Screen`) is off until a pause.

On the web the pause also opens by itself when the page is hidden: a call, another app or tab, a locked screen (Pause When Hidden in the settings, On by default). A click outside the game does not pause it, and the Windows, Mac and Linux builds do not use it.

## Cheat panel (F2)

F2 in Play (Editor or any build) opens it; F2, Esc or a click outside closes it. While it is open the match goes on but the game gets no mouse or keys: the paddles stand still unless Auto is on. Score (P1 +1, P2 +1, reset), Ball (serve again, speed-up off), Paddles (Auto P1 / Auto P2: they play by themselves), game speed x0.25 to x6, hide UI, go to scene. Rest the mouse on a button to see what it does.

## Diagnostics (the log)

Everything the game does that helps to find a bug is written as `[Diag]` lines: start (version, platform, screen), scenes, every point (score, ball speed, bounces), every serve, the fast-ball hits, every cheat, focus lost / back, timeScale changes, slow frames, every error with its context and, when Play stops or the game closes, a summary.

- **Tools > Diagnostics** turns it on / off (on by default); **Tools > Diagnostics Settings** chooses what is written.
- In the Editor: the Console and `%LOCALAPPDATA%\Unity\Editor\Editor.log`.
- In a build, the Player.log: Windows `%USERPROFILE%\AppData\LocalLow\Osaka Studios\SUPER FAST Pong!\Player.log`, Mac `~/Library/Logs/Osaka Studios/SUPER FAST Pong!/Player.log`, Linux `~/.config/unity3d/Osaka Studios/SUPER FAST Pong!/Player.log`. The web build writes to the browser's console (F12).

## Tools

The shared tools, the same files as in the other games (never edit them here; what belongs to this game is in `SharedToolsProject.cs` and `SharedToolsProjectRuntime.cs`):

- **Tools > Checkers:** Animation, Animation Event, Missing Reference, Missing Script, Prefab / Scene Defaults, Scene Integrity, Sprite Pivot, Sprite Settings. Each one can run by itself when Play starts (the check mark) or now ("Run ... Now").
- **Tools > Asset Renamer, Create Animated Effect Object, Find Asset References, Missing Scripts Cleaner, Sorting Layer Checker, Sprite Sheet Slicer, Trailer Tools, Unused Asset Analyzer.**
- **GameObject > Hierarchy Color:** colours for the Hierarchy.
- **`Tools/` (outside Unity, read-only checks, the same files as in the other games):** `python -I Tools/audit_scene_data.py <project>` (missing assets, scripts, sprites, layers), `audit_dead_guids.py` (references to files that do not exist), `audit_animators.py` and `audit_anim_bindings.py` (animations; Pong has none). `make_goal_sfx.py` makes the goal sounds.

## Make a build

**Tools > Build: All Platforms**, or one platform at a time. Check name and version in the window, then Build. The folders and the zips for itch.io come out in `Builds/` (git ignores it).

- The Mac build carries "Mac Users - How To Solve Unity Export Errors (Grant Permissions).txt" next to the .app and in the zip. Nothing to copy by hand.
- `Assets/Scripts/Editor/BuildAllPlatformsTools.cs` is the same file in every project. A change to it goes to all of them. What belongs to this game (default name, output folder, scenes) is in `SharedToolsProject.cs`, next to it.

## Marketing

The itch.io page: https://osakastudios.itch.io/super-fast-pong. `Marketing/` holds this game's material and is the source of truth (a backup of every page lives in the studio's marketing backup):

- `Itch.io Covers`: the 630 x 500 cover itch.io shows, its 1260 x 1000 master and the original art
- `Itch.io Devlogs`: the devlog posts, ES then EN
- `Itch.io Page`: the page texts (`Description (itch).html` = what is live since the new builds; the texts before it are in `Not Used`, #ITCH-OLD-OUT1), header, background, theme and section headers
- `Itch.io Screenshots`: the page screenshots, 16:9; old ones kept as "(Not Used)"
- `Logos`: the game's logos
- `Mac Fix (Unsigned Apps).txt`: what to answer a player whose Mac says the app is damaged

When the page changes on itch.io, change it here too (and the backup).

## Fonts

- 116 fonts, the same files in every project. This game uses Press Start 2, in `Assets/Fonts`. The rest are in `Assets/Fonts/Not Used`.
- A font or text atlas nothing uses ends in "(Not Used)". When the game starts to use one, take the suffix off and move it, always with its `.meta`.
- A new font goes to every project, as "(Not Used)" where it is not used.
- Licences: `Assets/Fonts/Licenses`. Not every font has one: check before using a new one in a build.

## Assets nothing uses

They are never deleted: they go to a `Not Used` folder next to where they were, with "(Not Used)" in the name and their `.meta`.
