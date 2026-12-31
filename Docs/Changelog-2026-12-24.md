# SUPER FAST Pong!: changelog 2026-12-24, shared tools, fonts, F2 panel, pause, mouse pointer and neutral Spanish

### Summary
```
Pause with Resume and Exit and a 1-second countdown, paddles that cannot turn, a fast ball no longer goes through a paddle held against a wall, the ball and the paddles move smoothly, shared tools fixed, four new fonts, the F2 panel keeps its clicks and keys, the mouse pointer hides, no black screen while editing, Mac readme in neutral Spanish (#PONG-PAUSE1 #RESUME-CD1 #PONG-PADDLE2 #PONG-FASTBALL2 #PONG-SMOOTH1 #SFX-RELEASE1 #EDITOR-PACKAGES1 #TOOLS-FIX24 #FONTS-EVEN1 #CHEAT-CLICK1 #CHEAT-INPUT1 #CHEAT-CLOSE2 #CURSOR-HIDE1 #EDIT-BLACK1 #SETTINGS-HIDE1 #FONT-WARN1 #GIT-EOL1 #ES-NEUTRAL1)
```

### Description

Everything done in this game in 2026, checked again, and what applies or not: [Curation-2026-12-24.md](Curation-2026-12-24.md).

**Pause (#PONG-PAUSE1).** Leo: "Pausa y salida. Con un hover y click". Esc stops the match, with its sounds, and shows RESUME and EXIT. Esc again goes on.

- **Countdown (#RESUME-CD1).** RESUME or Esc first counts down 1 second (RESUMING 1.000 to 0.000) with the match still stopped, so the hands get back to the keys. Esc during the count opens the menu again; the F2 panel, while open, holds it. Settings > Pause > Resume Countdown: 0 to 5 seconds, 0 = at once. Its text is `Resume Countdown`, inside `Pause Menu Canvas`.

- Mouse, W / S, the arrows or a gamepad move between the two; a click, Enter or Space presses one. The one selected is green.
- **EXIT** closes the game once the click is heard. On the web a page cannot close itself: it goes back to the logo.
- Hover and click sounds: `UI Hover (On Hover 01) - 01.mp3` and `UI Confirm (Confirm 09) - 01.mp3`, in `Assets/Sounds`. They are chosen on `Pause Menu Canvas`, in `01 - Game`.
- **The click is heard when the mouse button comes up, together with the action (#SFX-RELEASE1).** Leo: "al soltar". Held down, or released outside the button, it is silent. With Enter, Space or a gamepad both come with the press.
- Settings > Pause: Pause Key (Esc) and Menu Volume (0.7).
- With F2: Esc closes only the panel, a speed picked in the pause starts when the match goes on, and Hide UI does not hide the pause.
- On the web in full screen the browser keeps the first Esc, to leave full screen. The next one pauses.
- Files: `PauseMenu.cs`, `PauseMenuButton.cs` (new), `01 - Game.unity`, `SuperFastPongCheatPanel.cs`, `MousePointer.cs`, `SuperFastPongSettings.cs`.

**Paddles (#PONG-PADDLE2).** Rotation and sideways movement are frozen on both (Rigidbody 2D > Constraints). They only go up and down, however hard something pushes them.

**Fast ball at a paddle held against a wall (#PONG-FASTBALL2).** With the key held and the paddle already stopped by the top or bottom wall, the Fast Ball Guard still counted it as moving, and a fast ball (from about 20 u/s) could go through its free end. Now the guard counts the wall. The bounce is the same. (`Paddle.cs`, `Ball.cs`)

**Smooth motion (#PONG-SMOOTH1).** The physics moves the ball and the paddles 50 times a second, so on a 60 or 144 Hz screen some frames showed no movement and others too much. Now they are drawn in between too.

- The paddles use Unity's Interpolate. The ball does not: the Fast Ball Guard places it again on a bounce, and that would draw it behind the paddle for a moment. Its picture (the child object) follows the path of the step, bounces included.
- The match is the same: bounces, score and speeds still read the physics. What is seen comes up to 0.02 s later.
- Settings > Smooth Motion: On (default) / Off, live in Play. (`Ball.cs`, `Paddle.cs`, `SuperFastPongSettings.cs`)

**Unity packages (#EDITOR-PACKAGES1).** To undo: put back the two files of `Packages`.

| Package | Before | Now |
|---|---|---|
| Version Control | 2.0.4 | 2.0.7 |
| JetBrains Rider | 3.0.21 | 3.0.36 |
| 2D Animation | 5.2.0 | 5.2.7 |
| 2D PSD Importer | 4.3.0 | 4.3.1 |

- The two 2D ones go together: 2D Animation 5.2.7 does not compile with PSD Importer 4.3.0.
- **TextMeshPro stays at 3.0.6** and keeps its arrow in the Package Manager: it is the version Unity lists for 2020.3.49f1. 3.0.9 compiles here too, but it was not tried in Play.

**Tools (#TOOLS-FIX24, #BUILD-ALL12).** Nine shared files brought up to date, the same as in every project. This game's copies had nothing of their own.

- **Build:** Cancel stops the whole run; it used to go on with the next platform. A zip that could not be finished is deleted. If the preparation step fails half way, the project is put back. When it ends, Unity goes to Windows, not to the platform it started on. (`BuildAllPlatformsTools.cs`)
- **Missing Reference checker:** says how many prefabs it could not open, and is green only when there were none. (`MissingReferenceCheckerTools.cs`)
- **Prefab Defaults checker:** a cancelled run no longer ends in the green "All match". (`SceneDefaultsCheckerTools.cs`)
- **Find Asset References:** a cancelled search says so; Project Settings files are searched too. (`AssetUsageFinderWindow.cs`)
- **Unused Asset Analyzer:** "safe to delete" is now "check before deleting"; it counts more places where an asset can be used. (`UnusedAssetAnalyzerWindow.cs`)
- **Asset Renamer:** a clip dropped alone is renamed (it said OK and did nothing). It does not run in Play. (`AssetRenamerWindow.cs`)
- **Sprite Settings checker:** pictures marked Not Used are listed. (`SpriteSettingsCheckerTools.cs`)
- **Hierarchy colours:** a project without `Assets/Scenes` is searched in all of Assets. (`HierarchyColorDrawer.cs`)
- **Trailer Tools:** a comment only. (`GameTrailerTools.cs`)

**Fonts (#FONTS-EVEN1).** Four new ones in `Assets/Fonts/Not Used`, with their shared GUIDs: Nintendo NES Font v2, display font Arcade, display font Big v2, display font Upright. The other 112 were already the same files. The game still uses Press Start 2: it looks the same.

**F2 panel.** While it is open the match goes on, but the game gets no mouse or keys.

- A click on the panel no longer reaches the social icons behind it. Switching the input module off was not enough. (#CHEAT-CLICK1)
- W / S and the arrows do not move the paddles while the panel is open. Before, they did. Auto P1 / Auto P2 still play. (#CHEAT-INPUT1, `Paddle.cs`)
- The click or key that closes the panel does nothing in the game: it does not press what is under it and does not skip the logo. (#CHEAT-CLOSE2, `OsakaStudios.cs`)

**Mouse pointer (#CURSOR-HIDE1).** In a build it hides when a key is used and comes back when the mouse moves or clicks. The pause and F2 always show it. In the editor it always shows. Settings > Mouse > Mouse Pointer: Always Visible / Hidden With Keys / Hidden In Builds Only (default). (`MousePointer.cs`, new)

**Black screen while you edit (#EDIT-BLACK1).** `00 - Osaka Studios` was all black in the Scene and Game views, because of its fade picture. Now the picture is not drawn while you edit, and a click goes through it. In Play and in builds it is there as always; the scene did not change. Settings > Editor > Edit Mode Black Screens = Shown draws it again. (`Editor/EditModeBlackScreens.cs`, new)

**Settings hides what does nothing (#SETTINGS-HIDE1).** Cheat Panel Key while the panel is off, Goal Volume while the goal sound is off, the row of icons while the icons are hidden. The values stay. (`SuperFastPongSettingsEditor.cs`)

**Kanit fonts (#FONT-WARN1).** The 18 Kanit files, none of them used, go from Character "Dynamic" to "ASCII default set". Dynamic fonts gave yellow "scheduled for reimport" warnings when Unity 2020 switched to Web and back.

**Git (#GIT-EOL1).** `.gitattributes`: git keeps the line endings of text files even. No file changes because of it.

**Mac file out of git (#GIT-DSSTORE1).** `Assets/Art/.DS_Store`, which a Mac makes to remember how a folder looks. Nothing used it. To bring it back: `git checkout HEAD -- Assets/Art/.DS_Store` before the commit.

**Spanish (#ES-NEUTRAL1).** The game has no Spanish text on the screen. The readme inside the Mac build was in vos and is now neutral: `BuildReadmeVoseo` is false in `SharedToolsProject.cs`. The texts of `Marketing/` stay as they are.

### Looked for and not found

Auto Size texts, LiberationSans, `Application.Quit` on the web, `PlayerPrefs` without `Save`, long songs unpacked in memory, languages, a song title message: none of these is in this game.

### Checked

In a separate copy of the project, Unity 2020.3.49f1:

- It compiles with no errors and no warnings, in the editor and as for a Windows and a Web build. The 116 fonts import.
- **Play, from the logo to the match, 23 checks, all right.** F2 open: the icons get no mouse, also after a scene change; the frame it closes, still nothing; then the input comes back. Cheats work with the panel open, and Auto P1 / Auto P2 rally (8 bounces, no point). The pointer hides, F2 shows it, and it hides again. The black screen is not drawn while editing, is drawn in Play, and the scene stays unchanged. 0 errors in the diagnostics.
- **Smooth motion,** the ball at constant speed. At 60 Hz it stood still in 5 of 29 frames before, at 144 Hz in 47 of 71; now in none, and every frame moves the same. At 3, 20 and 60 u/s its picture never goes into the paddle that returns it, nor into a wall.
- **Pause, 33 checks in Play, all right.** The countdown lasts 1.000 s, the ball does not move, Esc goes back to the menu, F2 holds it, and 0 goes on at once. The ball and the sounds stop, the hover and click sounds are heard, keys and mouse select, F2 inside the pause, going on, a scene change while paused, and EXIT ends Play. A hard push does not move or turn a paddle. The picture was looked at in 16:9 and 4:3.
- **Paddle against a wall:** 288 shots at its free end, at 10 to 60 u/s, top and bottom: 42 went through before, 0 now. With smooth motion on, 0 again. Then 13 rallies with Auto P1 and Auto P2, up to 2,868 u/s: never through a paddle or a wall.
- **Font warnings on a switch to Web and back:** 24 before, 0 after.

**Not checked:** a real mouse, real keys (Esc too), a gamepad, a build (EXIT closing it, EXIT on the web), and Unity going back to Windows after one.

### If it fails

- **The ball or the paddles look wrong:** Settings > Smooth Motion = Off.
- **The countdown gives trouble:** Settings > Pause > Resume Countdown = 0.
- **The pause gives trouble:** turn off the object `Pause Menu Canvas` in `01 - Game`: the match is as before.
- **The pointer stays hidden:** Settings > Mouse Pointer = Always Visible.
- **The logo scene looks wrong while editing:** Settings > Edit Mode Black Screens = Shown.
- **Anything else:** everything is in this one change, restore the files from git. The new files (four fonts, `MousePointer.cs`, `EditModeBlackScreens.cs`, `.gitattributes`) can be deleted with their `.meta`.

### To test (Leo)

1. Open the project: no red in the Console, `00 - Osaka Studios` is not black, and in the Package Manager only TextMeshPro keeps its arrow.
2. Play from the logo: open F2 and close it with F2, Esc and a click outside. The logo is not skipped.
3. In the match with F2 open: W / S and the arrows do not move the paddles, the ball goes on, Auto P1 / Auto P2 play. Close it: the keys work.
4. Settings > Social Icons = Shown: a click on the panel over an icon opens no page.
5. Settings > Goal Sound = Off hides Goal Volume; back to Marimba Up, it is there with its value.
6. Game view at 16:10, 4:3 and 21:9: the field whole, black bars around it.
7. In the match, Esc: everything stops. Move with the mouse, W / S and the arrows: the hover is heard. RESUME counts down 1 second and the match goes on; Esc during the count opens the menu again. EXIT: the click is heard and Play stops.
8. In the pause, F2 and Esc: only the panel closes.
9. Tools > Build: All Platforms: when it ends, Unity is on Windows, with no yellow font warnings.
10. In the match, F2 > Auto P2 on, close the panel, and hold W against the top wall while the ball gets fast: what touches the paddle comes back.
11. The ball and the paddles move without small jumps, also while the ball is fast. Compare with Settings > Smooth Motion = Off.
12. In the pause, the click is heard when the mouse button comes up, together with the action. Held down: silent.
13. The Windows build: EXIT closes it. The pointer hides when a key is pressed and comes back with the mouse; F2 shows it.

### Last review, the same night (#LAST-REVIEW1)

The whole change and all the game's scripts read again. No bug found in the match, the pause or the F2 panel. Only texts were wrong:

- **Settings > Mouse Pointer:** its infotip, and the paragraph above, said that only the F2 panel always shows the pointer. The pause does too (`MousePointer.cs` always did it). (`SuperFastPongSettings.cs`)
- **Curation-2026-12-24.md** said that menu sounds do not apply here: the pause has them.

**Checked** in a copy, Unity 2020.3.49f1: 0 errors on compiling; Play from the logo to the match with simulated keys, 0 errors. RESUME with Space, Enter and the gamepad's first button, still held: it goes on once, does not pause again, and the paddle answers afterwards. A double Enter starts one count. Enter with the F2 panel over the pause presses nothing.

**Not proven, needs a real keyboard:** see 14.

**To test (Leo)**

14. Hold W, press Esc, let go of W, click RESUME. The left paddle should stay still. If it slides up a little by itself, tell the assistant: Unity does not refresh that key's value while the game is stopped.
15. Settings: rest the mouse on Mouse Pointer and read the infotip.
