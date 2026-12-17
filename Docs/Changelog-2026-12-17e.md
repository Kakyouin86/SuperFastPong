# SUPER FAST Pong!: changelog 2026-12-17 (e), compared with the other games; audit scripts; dead lighting reference (#PONG-TOOLS2, #PONG-LIGHT1, #PONG-FONT1)

### Summary
```
Shared audit scripts in Tools/ (#PONG-TOOLS2); dead lighting reference cleared (#PONG-LIGHT1); score font with the shared GUID (#PONG-FONT1)
```

### Description
```
TOOLS (#PONG-TOOLS2). Infotips, editor tools, fonts and marketing compared with the other games (Revision section 5b): all there. Added the four shared read-only audit scripts (Tools/audit_scene_data, audit_dead_guids, audit_animators, audit_anim_bindings).
FONT (#PONG-FONT1). Press Start 2 Font (the score font) now has the shared GUID of the other games; its SDF asset points to it. Same file, nothing changes on screen.
LIGHTING (#PONG-LIGHT1). 01 - Game pointed at a Lighting Settings asset that was never in the repo (since 2021); cleared, Unity's default (Pong has no lights).
```

- **Files:** `Tools/audit_*.py` (4, new), `Assets/Scenes/01 - Game.unity` (one line), `Assets/Fonts/Press Start 2 Font.ttf.meta`, `Assets/TextMesh Pro/Fonts/PRSTARTK SDF.asset` (source-font GUID), docs.
- **Checked:** the four audits on Pong: 0 problems in our files after the fix.
- **Font checked** in Unity (a copy, Unity closed here): the SDF finds its source font; Score 1, Score 2 and the version still use PRSTARTK SDF.
- **To undo the font:** put GUID `d9da1873c5fd95d48b24e3fadd1877c7` back in both files (Unity closed).
