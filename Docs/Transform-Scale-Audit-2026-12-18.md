# SUPER FAST Pong! - Transform Scale Audit (2026-12-18)

Every object below draws pixel art (sprite, UI image, text, tilemap, particles) through a Transform whose scale is not 1 (flips to -1 are fine and not listed). The scale is listed where it is AUTHORED: the scene or prefab that holds it, or the prefab override in a scene. A scaled parent is listed once and "Draws" shows what it carries underneath.

Categories, worst first:

1. **Fractional scale** - the art is resampled; pixels come out uneven (some 1 px, some 2 px) or squashed. Fix first.
2. **Integer scale** (x2, x3) - pixels stay square but bigger than the rest of the game (mixels).
3. **Particles** - a scaled particle system scales its particles when its Scaling Mode is Hierarchy or Local (shown in "Draws"); the pixels of the particle texture grow or shrink. Shape mode only moves the emitter and is filed under 4.
4. **Text / solid colour / no sprite** - no sprite art underneath (plain colour, text, or a renderer without a sprite); matters for pixel fonts.
5. **Zero** - hidden at rest, grown by an animation or code (pop-ins). Runtime scaling, review case by case.
6. **World-space canvas** - the canvas scale is its pixels-per-unit; expected, listed for completeness.

How to fix without scaling: re-export the sprite at the size it is shown, or change the sprite's **Pixels Per Unit**, or use the Sprite Renderer / Image **Draw Mode Sliced or Tiled** with a Size for stretchable pieces (roads, frames, bars).

Watch for **compensation**: a parent scaled up and a child scaled down (or the reverse) so the art "looks right". Both rows are listed; the real size is the product, and it almost never lands on whole pixels.

Reading the tables:

- **Where = Transform**: a plain object of that scene/prefab. Fix it right there.
- **Where = prefab override of X**: the prefab X is fine; this scene changed the scale of its copy. Fix in the scene (right-click Scale > Revert), the prefab is not touched.
- **Where = Transform, added inside an instance of X**: an object added by hand under a copy of prefab X in this scene.
- **Prefab sections** say which scenes reference the prefab (directly, or through another prefab). Fixing the prefab fixes all of them.
- **Draws**: the sprites under the scaled object; `[Sliced]`/`[Tiled]` = draw mode, `[renderer off]` = renderer disabled in the asset (may be switched on by code), `prefab X` = a prefab instance underneath, `particles (mode)` = particle scaling mode.

Source: read-only scan of the .unity / .prefab / .anim YAML (2026-12-18). Nothing in the game was changed.

## Highlights (read this first)

- `Background` at **2.4 x 2** (stretched sideways).
- Both `Paddle`s at **x2**.
- `Canvas/Social Links` at **0.333**.

## Summary (scenes + prefabs, backups excluded)

| Category | Objects |
|---|---|
| Fractional scale (pixels squashed / stretched unevenly) | 2 |
| Integer scale (pixels bigger than the rest of the art) | 2 |

`(*)` = several objects with the same name pattern (numbered copies) grouped in one row.

## Scenes in the build

### `Assets/Scenes/01 - Game.unity`

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 1 | `Background` | 1 | 2.4, 2 | ping_pong_8bit_background_glowy.png | Transform |
| 1 | `Canvas/Social Links` | 1 | 0.3333, 0.3333 | Social Instagram - 01.png, Social YouTube - 01.png, Social Facebook - 01.png | Transform |
| 2 | `Paddle (*)` | 2 | 2, 2 | ping_pong_8bit_player_glowy.png | Transform |
