# SUPER FAST Pong!: changelog 2026-12-16

## Next commit: GitHub Desktop

**Summary**

```
Project at the root of the repo; shared fonts (#FONTS-SYNC2); marketing; build tool (#BUILD-ALL11)
```

**Description**

```
From "SUPER FAST Pong!/" to the root of the repo. Same 398 files, none missing.
Visual Studio Editor package 2.0.17 > 2.0.23 (editor only).
Opened from scratch: no red, no yellow.

FONTS (#FONTS-SYNC2): the 107 fonts of the shared set, the same files as in every project. In use: Press Start 2 (the match). The other 106 are in Assets/Fonts/Not Used, with "(Not Used)" in the name.
MARKETING: new Marketing folder: itch.io page, cover (with and without the studio logo), screenshots and the help text for Mac.
BUILD TOOL (#BUILD-ALL11): Tools > Build: Windows, Mac, Linux and Web, one by one or all in a row, each with its zip. The Mac build carries the help text for "the app is damaged". The same file as in every project; this game's values in SharedToolsProject.cs. Editor only: nothing of it goes in the game.
```

## Console checked: nothing to fix

Leo saw messages when he opened it, and they got lost (three games open at once, one `Editor.log` for all). A copy opened from scratch (no `Library`, Unity 2020.3.27f1), with its 30 scenes opened one by one, gave no red, no yellow and no missing script. What he saw could not be repeated: if it comes back, leave Unity open and look at it then.

No file the game had was changed. Not checked: playing it.

## Fonts (#FONTS-SYNC2)

- The file of the font of the match was missing; only its atlas was here (`PRSTARTK SDF`). `Press Start 2 Font.ttf` is that font (Press Start K, same measures) and has the GUID the atlas already asked for. The atlas was not touched.
- Every font is the newest one there is: the set comes from the newest projects, compared by content. Licences in `Assets/Fonts/Licenses`. Playlist is (c) 2016 Artimasa and some others have no licence file: check a font before using it in a build. "(Not Used)" fonts go in no build.
- **Checked:** a copy opened from scratch with the fonts in it, every scene opened: no red, no yellow, and every text of the game has its font. The project is the same as that copy, with no GUID lost or repeated, and the scenes of the build are the same as in the last commit.
- **To undo:** the new files are in `Assets/Fonts`.

## Marketing

`Marketing/` is this game's own copy of the material of its itch.io page: itch.io page, cover (with and without the studio logo), screenshots and the help text for Mac. When the page changes, change it here first.

## Build tool (#BUILD-ALL11)

- **Tools > Build**, the last section of the menu: All Platforms, or one of Windows, Mac, Linux, Web. A window asks for name, version, platforms, zip and output folder. Here: "SUPER FAST Pong!", version 2.0, the enabled scenes of Build Settings, output in `Builds/` (git ignores it).
- **Mac:** "Mac Users - How To Solve Unity Export Errors (Grant Permissions).txt" goes next to the .app, also inside the zip.
- **Files:** `Assets/Scripts/Editor/BuildAllPlatformsTools.cs` is shared, the same file in every project: never edit it here only. `SharedToolsProject.cs`, next to it, has this game's values.
- **Checked:** the four builds made in a copy of the project: 0 errors, 0 warnings, zips read back whole (23 / 33 / 38 / 7 MB), Mac text in its zip. The builds changed no file of the project. The builds were not played.
- **Yellow warnings** "scheduled for reimport during the Refresh loop" for fonts, when Unity switches to or from Web, are a Unity 2020 bug: harmless.
- **To undo:** delete `Assets/Scripts/Editor` and its `.meta`.

## To test (Leo)

Open Pong alone. Console: no red, no yellow. Play one match.

The texts of the menu and of the game look as always.

Tools > Build: for Windows: the window shows "SUPER FAST Pong!" and 2.0; the build opens and plays.
