# SUPER FAST Pong!: changelog 2026-12-17 (c), goal sound (#PONG-GOAL-SFX1); the intro sound fades with the picture (#OSAKA-INTRO2)

### Summary
```
Goal sound, three versions in the settings (#PONG-GOAL-SFX1); the intro "Yooo" fades out with the picture (#OSAKA-INTRO2)
```

### Description
```
GOAL SOUND (#PONG-GOAL-SFX1). New: every goal plays a sound. Settings > Sound > Goal Sound: Off / Arcade Jingle (default) / Double Blip / Sweep Up, live, to choose by ear. Three original 8-bit sounds made by Tools/make_goal_sfx.py (synthesized here, no licence), all as loud; a 2D AudioSource on the Game Controller plays them. Cheat points are silent.
INTRO SOUND (#OSAKA-INTRO2). The "Yooo" is the same audio as in the other games; it now fades out together with the fade to black, as there, so a skip no longer cuts it.
```

- **Files:** `Tools/make_goal_sfx.py`, `Assets/Sounds/Goal - Arcade Jingle / Double Blip / Sweep Up.wav` (+ `.meta`), `GameController.cs`, `SuperFastPongSettings.cs` + its asset, `OsakaStudios.cs`, `00 - Osaka Studios.unity` (intro sound wired), `01 - Game.unity` (AudioSource + the three sounds on the Game Controller).
- **Checked:** compiles (0 errors, 0 warnings); Play Mode test in a copy of the project: a goal plays Arcade Jingle / Double Blip / Sweep Up as chosen, Off is silent; the intro sound goes 1.00 > 0.75 > 0.50 > 0.25 > 0 with the fade to black and the game loads.
- **Chosen:** Leo picked Arcade Jingle (the default). Double Blip and Sweep Up stay as choices.
- **To undo:** Settings > Goal Sound = Off; Fade Sound With Screen = Off on the logo's Osaka Studios Script.

### To test (Leo)
Revision-Pong-2026-12-17.md, section 7 (goals and the skip of the logo).
