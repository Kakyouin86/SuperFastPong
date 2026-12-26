# Re-scaled assets (2026-12-26)

**8 pictures** of the 10 that the game shows are drawn through a `Scale` that is not 1.

One line for each picture, or for each group of pictures with the same scale. The scale is the final one: the object and all its parents. A flip (-1) does not count, nor a difference under 0.002.

- **Read:** the scenes of the build and the prefabs they use, objects switched off included, and the pictures that an animation puts on a re-scaled object.
- **Final PPU:** the PPU of the file divided by the scale. Two pictures of one game with a different final PPU have pixels of a different size. It does not apply to the interface.
- **Not in the list:** 3D models, particles, text, the scale of the outermost Canvas, scales and pictures set by code while the game runs, and interface pictures whose size is changed with Width and Height and not with `Scale`.
- **To fix one:** export the picture at the size it is shown, or change its Pixels Per Unit, and put the `Scale` back to 1.
- **State:** a list only. Nothing in the game was changed.

It takes the place of `Transform-Scale-Audit-2026-12-18.md`, which was listed by object.

## Uneven scale (width and height do not grow the same: squashed or stretched): 1

| Picture | Scale (x, y) | PPU → final PPU | Times | Where | Set in |
|---|---|---|---|---|---|
| `Art/ping_pong_8bit_background_glowy.png` | 2.4 x 2 | 100 → 41.7 x 50 | 1 | `01 - Game`: `Background` | Background |

## Scale with decimals (pixels of different sizes): 6

| Picture | Scale (x, y) | PPU → final PPU | Times | Where | Set in |
|---|---|---|---|---|---|
| `UI/Social/Social Facebook - 01.png`<br>`UI/Social/Social Instagram - 01.png`<br>`UI/Social/Social Itch.io - 01.png`<br>`UI/Social/Social Steam - 01.png`<br>`UI/Social/Social Twitter - 01.png`<br>`UI/Social/Social YouTube - 01.png` | 0.333 x 0.333 |  | 1 | `01 - Game`: `Canvas/Social Links/Facebook Link` and 5 more | Social Links |

## Whole-number scale (x2, x3...: pixels bigger than the rest): 1

| Picture | Scale (x, y) | PPU → final PPU | Times | Where | Set in |
|---|---|---|---|---|---|
| `Art/ping_pong_8bit_player_glowy.png` | 2 x 2 | 100 → 50 | 2 | `01 - Game`: `Paddle 01/Sprite Renderer` and 1 more | Paddle |
