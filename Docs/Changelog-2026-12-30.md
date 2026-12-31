# Changelog 2026-12-30: the phone work read again, line by line

The version is the same. Nothing was published. Asked by Leo: "revisa todo lo que hicimos en mobile... sin bugs, ni escapes, todo bien documentado".

## What was read (#REVIEW-PHONE1)

Every line of the finger paddles, the pause, the gamepads, the vibration, the page of the web build and its browser files, and every note about them. No crash, no button that stays pressed and no screen without a way out for a player with only fingers was found. What was found is below.

## The tap that skips the logo does not move a paddle

- **Before:** the logo scene reads no fingers, so the tap that skipped it was told to the match as a new finger in its first frame: the paddle of that side started a little off its place.
- **Now:** the match lets go of every finger it finds when it starts.
- **Where:** `PauseMenu.cs` (`Awake`, `TouchPaddles.LetGo`).
- **Checked:** by reading and by compiling. Not on a phone.

## A browser that refuses the sound still loads the game

- **Before:** on a phone the page makes the sound output before anything else. If the browser refused it, the page stopped there: black, no TAP TO PLAY, no game.
- **Now:** the refusal is caught and the game loads (without sound, as that browser wants).
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html`.
- **Checked:** the script of the page has no syntax error. A browser that refuses was not at hand.

## The list of fingers of the page does not grow

- **Before:** each tap stayed in the page's list until the game asked for the fingers. Where nobody asks (a scene that reads none, Touch Controls off) the list grew with every tap, and an old tap could be told later as a new one.
- **Now:** past 24 waiting, the ones already lifted are dropped.
- **Where:** `Assets/Plugins/WebGL/GameFingers.jslib`.

## Gamepads the page may not ask for

- A frame that is not allowed to ask the browser for gamepads now gives "none"; before, the error went into the game once a second.
- **Where:** `Assets/Plugins/WebGL/GameGamepads.jslib`.

## The pause button of the fingers are back as the count after the pause starts (#RESUME-TOUCH1)

Leo, 2026-12-30: in the count after the pause "no saben dónde apretar".

- **Before:** the pause button of the fingers stayed hidden until the count reached zero, and came back as the game moved again.
- **Now:** it is on the screen from the first moment of the count. The game is still stopped; touched during the count, it opens the menu again as before.
- **Where:** ``PauseMenu.cs` (`ShowTouchButton`)`.
- **Checked:** by reading and by compiling. Not on a phone.

## No button in the middle of the screen (#FULLSCREEN-SIDE1)

Leo, 2026-12-30: "No quiero botones EN EL CENTRO DE LA PANTALLA en ningun juego."

- **Before:** the pause button of the fingers was at the top, right of the middle (124 from the centre of a 640 wide picture), and the full-screen button of the page left of the middle.
- **Now:** the pause button is in the top right corner of the picture (284 from the centre), and the full-screen button to its left, on a screen of any shape (its place follows the 16:9 picture, as the pause button does).
- **Where:** `Assets/Scenes/01 - Game.unity` (`Touch Pause Button`), `Assets/WebGLTemplates/Itch Embed/index.html` (`#full-screen`).
- **To be seen by Leo:** both, on a phone, over the field.
- **Checked:** by reading. Not seen.

## A phone that says it is a computer is still a phone (#DESKTOP-SITE1)

Leo, 2026-12-30: Chrome on Android with "Desktop site" ticked. "Arreglá si hay que arreglar", the same in every game.

- **Before:** with "Desktop site" ticked, Chrome on Android says it is a computer (an iPad says so always). The page had two answers: the tap to play and the full screen button asked the touch screen and came; the phone picture, the loading bar and the sound care asked the browser's name and did not. The game (`Application.isMobilePlatform`) only heard the browser's name: no buttons on the screen until a finger touched the game, and everything else for phones (pause when the page hides, the phone pace, the texts for fingers) stayed off, on an iPad only half on.
- **Now:** one answer, asked once in the page (`fingerDevice`): the browser says phone or tablet, or it is an iPad, or it has a touch screen and its main pointer is a finger (`pointer: coarse`). Every part of the page reads it, and before the game starts it is handed to Unity, so `Application.isMobilePlatform` says the same in every script: such a phone or tablet plays as the same one without the tick. A computer with mouse and keys sees no change, a laptop with a touch screen and a mouse is still a computer. The rules for the iPhone alone (no full screen button, the silent mode line) are as they were.
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html` (`fingerDevice`, `window.gameFingerDevice`), `Assets/Plugins/WebGL/GamePageHidden.jslib` (`GamePageWasHidden__postset`, `phone`). No C# changed.
- **Checked:** by reading (the page's script parses; Unity's own `SystemInfo.js` and loader of this version read to see where `isMobilePlatform` comes from). Not built, not on a phone: to try on Android with "Desktop site" ticked and on an iPad.

## Known, left as it is (for Leo to decide)

1. **A goal with one player on a gamepad and the other on fingers does not vibrate the phone** (`PongVibration.cs`: the phone only when nobody has a gamepad). `Changelog-2026-12-25.md` says "felt by both": true for two gamepads, or for two players with fingers.
2. **A call that comes in the 0.35 s blink of RESUME:** on return the count runs and the match goes on. Very unlikely.
3. **Windows, a gamepad that is not an Xbox one first and an Xbox one second:** the hit of player 1 can shake the gamepad of player 2.
4. **A load error inside itch shows nothing** (the browser hides the message of a frame): only a bar that stops.
5. **Social Icons = Shown:** a tap on an icon also moves the right paddle. Not the default.
6. **Diagnostics are off in a phone's browser** (#DIAG-PHONE1, 2026-12-27), against the rule "always on, every build". Leo to say which wins.
7. Notes behind the code: this README does not tell of the web page (TAP TO PLAY, its languages, the full-screen button) nor of Pause Open / Close Sound; `Changelog-2026-12-26.md` (#WEB-SILENT1) says the silent-mode line shows on every iPhone, and since #WEB-RINGER1 it shows only where the browser cannot be told. `GameVibrationPhoneCan` and `GameVibrationStop` of the browser file are used by nothing.

## The itch page says today as its last update (#ITCH-LASTUPDATE-1230)

Leo: "Hoy vamos a actualizar todos los itch asi que documenta hoy como last update en todos". In `Marketing/Itch.io Page/Description (next build).html`, the text to paste on itch: "Última actualización: 30 de diciembre de 2026." and "Last update: December 30, 2026." (both languages). The copy/paste page for the upload was made again with it.

## Build window: the version always comes from Project Settings (#BUILD-VER1)

Leo: "no esta reflejando la NUEVA VERSION que vamos a buildear. Deberia tomar siempre la de Project Settings."

- **Before:** Tools ▸ Build opened with the last version typed in that window (kept in EditorPrefs); Project Settings ▸ Version was used only the first time. After the .01 bump of 2026-12-25 the window still offered the old number, so the zips came out with the old version in their names.
- **Now:** the window (and the batch build without `-buildVersion`) always starts from Project Settings ▸ Version, and the typed version is no longer remembered. Name, folder, platforms and zip are still remembered as before.
- File: `BuildAllPlatformsTools.cs` (the same file in every game).


## Archive copies outside the repo: names with version and date (#ARCHIVE-NAMES1)

Leo: "Todos con fecha. Mantengamos UN formato para repo y ejecutable". The copies kept in `C:\Leo\Coding\Projects & Assets\Project Files & Misc\SUPER FAST Pong!` now follow one format: `SUPER FAST Pong! - Build [Label] vX (Platform, YYYY-MM-DD).zip` and `SUPER FAST Pong! - Project [Label] vX (GitHub, YYYY-MM-DD).zip`. A project zip carries the date of the last commit inside it; a version is read from the zip itself (ProjectSettings or the game settings), never guessed. Old copies replaced by a newer one went to the Recycle Bin.

| Now | Before 2026-12-30 |
|---|---|
| `SUPER FAST Pong! - Project v3.0 (GitHub, 2026-12-19).zip` | `SUPER FAST Pong! - Project v3.0 (GitHub).zip` |
| `SUPER FAST Pong! - Build v3.0 (Windows, 2026-12-19).zip` | unchanged |

## itch.io: v3.01 up, devlog 02 posted (#ITCH-UP-301)

- **Files:** the four `SUPER FAST Pong! v3.01` zips (Windows 25635318, Mac 35508367, Linux 40211952, Web 7896435 bytes) uploaded; sizes on itch equal the ones in `Builds/`. Built 20:43–21:26, after the last commit of the game. Windows, Mac and Linux visible with their platform; Web played in the browser at 960x540, **Mobile friendly** on, fullscreen button on. The four v3.0 rows deleted.
- **Description:** the new one ("¡Ahora también en el celular!" / "Now on your phone too!"); the old "¡No anda en celulares!" line is gone. Last update: December 30, 2026.
- **Screenshots:** the three that were on itch were `Not Used` 15, 16 and 17 (same md5), deleted. `Itch.io Screenshots` 01–09 uploaded one by one; all nine checked on the public page by md5, in order.
- **Devlog 02** posted: https://osakastudios.itch.io/super-fast-pong/devlog/1942396/super-fast-pong-v301-ahora-con-los-dedos-y-con-joystick-now-with-fingers-and-gamepads (Update; tags pong, 2players, update).
- itch.io failed several times this evening (522, 500, 521): the first upload of the zips and the first screenshot uploads did not go through and were done again.

## Screenshot names: `<Game> - Screenshot - NN` (#SHOT-NAMES1, 2026-12-31)

- **What:** Leo's rule for every repository: the screenshots are named `<Game> - Screenshot - 01`, `- 02`, `- 03`... (a dash before the number, as every other numbered file). The old names were `<Game> - Screenshot 01` or `<Game> - Itch Screenshot - 01`. 17 files renamed with `git mv` in `Marketing/Itch.io Screenshots` and its `Not Used` folder; the pictures did not change.
- **Order:** 01 to 09 are the ones on itch.io, in the order of the page; the Not Used ones go on from 10 with no gaps and keep their `(Detail) (Not Used)` ending.
- **References:** every script and current note that named a screenshot was changed to the new name; dated changelogs keep the names of their day.
- **How to undo:** `git revert` of this commit (renames only).

## The line under the title on itch.io, saved in the repository (#PROFILE-ORDER1, 2026-12-31)

- **What:** `Marketing/Itch.io Page/Itch Short Description.txt`: the short description (the line under the title on the studio profile and in itch's search), the genre, the release status, the page and the itch id, copied from Edit project. It was saved nowhere before. The same file is in the studio's folder (`Osaka Studios (All Games)/Marketing/Itch.io Pages/<game>/`).
- **Fixed on itch.io (Edit project ▸ Short description or tagline):** "A 2 player pong game... in a super fast format." → "A two-player Pong game... in a super fast format." (the English was wrong). Checked on the public page and on the profile after saving; the game frame is still 960 x 540.
- **How to undo:** delete the file; paste the old line back in Edit project.

## The commit history cleaned and the GitHub "About" saved (#HISTORY-CLEAN1, #GITHUB-ABOUT1, 2026-12-31)

- **What (Leo, 2026-12-31):** old commit messages ended with an extra trailer line, so GitHub listed a second contributor on this repository. That line was taken out of every commit message (`git filter-branch --msg-filter`, branches and tags) and the history was pushed again with force. Files, authors and dates did not change; only the commit numbers did.
- **Commit numbers:** `Docs/Commit-Hash-Map-2026-12-31.txt` has the old number, the new number and the title of all 79 commits. Notes written before today quote the old numbers: look them up there.
- **GitHub About:** `Marketing/GitHub About.txt` keeps the text under the repository name on GitHub, which was saved nowhere before. On 2026-12-31: not changed; checked against GitHub on 2026-12-31. The studio's folder has every repository in `Osaka Studios (All Games)/Marketing/GitHub/GitHub Repos - 01.md`.
- **GitHub About, read again later on 2026-12-31:** the website (https://osakastudios.itch.io/super-fast-pong) and the topics are on GitHub, and `Marketing/GitHub About.txt` has them now. The description did not change.
- **How to undo:** the history before today was kept in a `git bundle` of the repository (made before the rewrite); the old commits are also kept in the local `refs/original/`.

## Notes reworded: no tool names (#NOTES-CLEAN1, 2026-12-31)

- **What (Leo, 2026-12-31):** the notes name the people who make the game, not the programs used to write them. Every text file of the repository was searched and reworded where needed; work-folder paths were made neutral.
- **Commit messages (second pass, 2026-12-31):** the messages of today's commits were reworded the same way, and old trailer lines that only repeated the author or named an editor were taken out. Files, authors and dates did not change; `Docs/Commit-Hash-Map-2026-12-31.txt` has the new numbers. Pushed again with force.
- **How to undo:** `git revert` of this commit (text only).
## No "next build" text left: the itch.io page text is the live one (#ITCH-OLD-OUT1, 2026-12-31)

- **What (Leo, 2026-12-31):** nothing "old" may stay next to the new builds. The page text that went live with the new builds was still called `(next build)`.
- **Now:** in `Marketing/Itch.io Page`, the text live on itch.io has the plain name (`Description (itch).html`, or `Racer X - Itch Description.html`) and is byte-for-byte the one on itch. The texts before it moved to `Not Used`, with the next ladder number and " (Not Used)" (`- 01 (Older Text)`, `- 02 (Live Until 2026-12-30)`). Devlog notes that named the `(next build)` file now name the live one.
- **Checked on itch.io, the same day:** only the three new zips, the nine pictures 01-09 in order, the new devlog first, the "Last update" date, Mobile friendly on, 960 x 540.
- **How to undo:** `git revert` of this commit (renames only).

## Devlog notes put right (#ITCH-FIX1, 2026-12-31)

- **What (Leo, 2026-12-31: "Sí, corregilos"):** itch.io answers 404 to a devlog link without the title at the end. The devlog links of these notes are complete now.
- **The note of the last devlog** still read as a list of things to do before posting: it says it is done.
- **How to undo:** `git revert` of this commit (text only; nothing of the game changed).

## Archive copy outside the repo brought up to date (#ARCHIVE-UPDATE1, 2026-12-31)

- **What (Leo, 2026-12-31: "Ultimo build, ultimo Github"):** in `Project Files & Misc/SUPER FAST Pong!`, `SUPER FAST Pong! - Project v3.01 (GitHub, 2026-12-31).zip` is this repository as it is on GitHub with this note (`git archive` of the last commit). The project zip before it went to the Recycle Bin.
- **Build:** the Windows zip there is byte for byte the one of `Builds/`, the same that is on itch.io.
- **Texts and pictures there:** the page text, the devlogs, the nine screenshots, the covers and the YouTube text are the ones of `Marketing/` today. What they replaced went to the Recycle Bin; what had no other copy went to a `Not Used` folder.
- **How to undo:** restore the old files from the Recycle Bin. Nothing of the game changed.
