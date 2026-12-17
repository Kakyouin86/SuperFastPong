# SUPER FAST Pong!: changelog 2026-12-17 (d), softer goal sounds (#PONG-GOAL-SFX2)

### Summary
```
Softer goal sounds: four to choose and a goal volume (#PONG-GOAL-SFX2)
```

### Description
```
GOAL SOUNDS (#PONG-GOAL-SFX2). Leo: the first three were far too loud. Four new soft ones (bell, marimba, coin, pluck: no square waves, every note dies away by itself), all 11 dB quieter than before and softer than the intro's Yooo. Settings > Sound > Goal Sound: Off / Soft Chime / Marimba Up (default, final) / Coin / Warm Pluck; Goal Volume 0 to 1. The first three are kept as "Goal - ... (Not Used).wav".
```

- **Files:** `Tools/make_goal_sfx.py`, `Assets/Sounds/Goal - Soft Chime / Marimba Up / Coin / Warm Pluck.wav` (+ `.meta`, new), the three old ones renamed "(Not Used)", `GameController.cs`, `SuperFastPongSettings.cs` + its asset, `01 - Game.unity` (the four sounds on the Game Controller).
- **Checked:** compiles (0 errors, 0 warnings); Play Mode test in a copy of the project: each of the four plays on a goal, Off is silent; loudness measured: -20 dBFS mean each (the old ones -9 / -10).
- **Chosen:** Leo picked Soft Chime first, then **Marimba Up** as final: it is the default now.
- **To undo:** Settings > Goal Sound = Off.

### To test (Leo)
Revision-Pong-2026-12-17.md, section 7: listen to the four and say which one stays.
