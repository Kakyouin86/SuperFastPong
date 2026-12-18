# SUPER FAST Pong!: changelog 2026-12-18e, web size 960 x 540 (#WEB-SIZE1); Run In Background on (#PONG-PROJECT2)

### Summary
```
Web size 960 x 540 like every Osaka Studios game (#WEB-SIZE1); Run In Background on, as in every other game (#PONG-PROJECT2)
```

### Description
Leo, 2026-12-18: "esto en todos los proyectos también actualizado?" (Player Settings the same in every game).

- **Web size 960 x 540 (#WEB-SIZE1).** Player Settings > Resolution (WebGL) was 960 x 600, Unity's default (16:10). Every Osaka Studios game now starts its web canvas at 960 x 540, 16:9, the same shape as the itch frame and the game (Stranded, AfroPenguin and B.I.O. Siege already had it). `defaultScreenHeightWeb` 600 -> 540 in ProjectSettings.asset, with Unity closed. The Itch Embed template stretches the canvas to the frame, so on itch this mostly changes the starting size.
- **Run In Background on (#PONG-PROJECT2).** Pong was the only game with it off: alt-tabbing or clicking outside the web frame paused the whole game (music too). Now it keeps running, like the other seven. `runInBackground` 0 -> 1.

- **Checked:** the YAML values and the text diffs; nothing played. **If it fails:** a web build that opens smaller or with bars: check Player Settings > Resolution (WebGL) says 960 x 540 and the Itch Embed template is chosen. **To undo:** 600 back in `defaultScreenHeightWeb`.
