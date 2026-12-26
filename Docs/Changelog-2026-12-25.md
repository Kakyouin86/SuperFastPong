# SUPER FAST Pong!: changelog 2026-12-25, the match with fingers

### Summary
```
On a phone or tablet the paddles follow the fingers, a pause button shows, and the web page no longer says that phones are not supported. On a screen wider than 16:9 the field reaches the sides, the sound works on an iPhone, and the pause has bigger buttons (#TOUCH1, #WIDE-FIELD1, #WEB-SOUND1, #PAUSE-BIG1, #WEB-FULL1, #WEB-ICON1). Gamepads move the paddles, and the gamepad and the phone vibrate (#GAMEPAD1, #VIBRATE1)
```

### Description

Leo: "para poder controlarlo con los dedos". A test for his phone first; nothing was published.

**Paddles (#TOUCH1).** The left half of the screen is player 1, the right half player 2. The paddle goes to the height of the finger, at the same speed as with the keys (8 u/s), so a finger is not faster than a key. Two fingers move both at once, on the same phone. A finger belongs to the half where it came down, also if it slides to the other one. With no finger in a half, the keys move that paddle as always. (`TouchPaddles.cs`, new; `Paddle.cs`)

**Pause.** There is no Esc on a phone: a pause button shows next to the score of player 2, only during the match and only when the game is played with fingers. It is `Touch Pause Button`, inside `Pause Menu Canvas` in `01 - Game`, off in the scene. RESUME, EXIT and the countdown already answered to a finger. (`PauseMenu.cs`)

**When it starts.** On a phone or tablet, from the start. On anything else, with the first finger on the screen. With only a mouse and keys, never.

**Settings > Touch Controls.** On (default) or Off. Off = no fingers and no button.

**Web page (`Itch Embed`).** The notice "WebGL builds are not supported on mobile devices" is gone. The page now takes the real width of the phone, does not zoom, and a long press does not select it. (`index.html`)

### After the first try on Leo's iPhone

Leo: "siento que le sobra espacio por la derecha e izquierda. Y no escucho la musica. Lo escuche solo cuando hice pausa".

**Wide screens (#WIDE-FIELD1).** The field was drawn for 16:9, so a phone held sideways had empty black at both sides. Now the walls, the paddles and the goals go out to the edge. The net, the ball, the paddles' size and the height do not change, and the ball is served as much faster to the sides as the field is wider, so it crosses in the same time. Ultrawide monitors too. On 16:9 nothing changes. Settings > Screen Shape: the default is Keep 16x9 Picture now; it was Exact 16x9, which still gives the field with bars. (`WideField.cs`, new, on `Game Controller` in `01 - Game`; `Ball.cs`)

**Sound on an iPhone (#WEB-SOUND1).** Safari lets a page sound only after a whole tap on it. The game's first sound (the "Yooo" of the logo: the match has no music) waited in silence and came out late, at the first tap. Now a phone shows TAP TO PLAY (TOCA PARA JUGAR in Spanish) before the game loads, and every tap wakes the sound up, also after a call or a locked screen. On a computer nothing shows. (`Itch Embed/index.html`)

**Pause (#PAUSE-BIG1).** RESUME and EXIT are 1.5 times as big and further apart, on every screen.

**Full screen (#WEB-FULL1).** Leo: "podrias poner ese boton pantalla completa?". A full screen button (four corners), next to the left score, on phones and tablets that allow it: Android and iPad. It hides in full screen, and the phone's own gesture leaves it. An iPhone allows full screen only for videos, so there the button does not show; the page added to the home screen (Share > Add to Home Screen) opens without Safari's bars. That works with the game's own page, not inside itch.io's. On a computer nothing shows, nor when itch.io already opened the game in full screen. (`Itch Embed/index.html`)

**Icon of the web page (#WEB-ICON1).** Leo: "ahora me aparece el de Unity". The browser's tab and the iPhone's home screen show the game's logo now, from the same picture as the icon of the computer builds. Only on the game's own page: inside itch.io the tab and the home screen icon are the ones of itch.io's page. (`TemplateData/favicon.ico`, `TemplateData/apple-touch-icon.png`; the old one is in `Assets/Not Used`)

### Gamepads and vibration

Leo: "acordate de poder poner vibracion en! De hecho a Pong deberiamos ponerle tambien. Estaria bueno. Idem joystick".

**Gamepads (#GAMEPAD1).** There were none: only the menus answered to one. Now the first gamepad moves the left paddle and the second one the right paddle, with the left stick or the cross, at the same top speed as the keys. Start (Options, Menu) pauses; the cross moves between RESUME and EXIT. With only one gamepad, its right stick moves the right paddle: two people can share it. The keys go on working. The cross and the shared right stick need an Xbox gamepad on Windows, or any gamepad the browser knows. (`PongGamepads.cs`, `GameGamepads.jslib`, 12 axes "Pad 1 Stick"... in the Input Manager)

**Vibration (#VIBRATE1).** A tick when the ball hits a paddle, felt only by that player; a longer one for a goal, felt by both. The walls do nothing. It is felt on what each player uses: their gamepad, or the phone when it is played with fingers; with the keys nothing. An iPhone does not let any web page vibrate it: only Android phones do. Gamepads: Windows (Xbox and compatible) and browsers that allow it, as Chrome and Edge. (`PongVibration.cs`, `GameVibration.jslib`)

**Settings > Gamepad and Vibration.** Gamepads (On, Off), Vibration (Off, Gamepad Only, Phone Only, Gamepad And Phone) and Vibration Strength.

### Checked

In a separate copy, Unity 2020.3.49f1, a Web build in Chrome made to act as a phone (812 x 375, real touch events):

- No errors on compiling. The notice does not show.
- Two fingers at once: each paddle goes to its finger, up and down, and both cross at the same time.
- The pause button stops the match, RESUME counts down and goes on, the button comes back.
- Phone held upright: the field is small, with black above and below, and the fingers still move the paddles.
- EXIT with a finger goes back to the logo.
- The same build as on a PC (no touch): no pause button, W / the down arrow move the paddles and Esc pauses, as always.

- Second build: the field reaches the edges at 812 x 375, 852 x 330 and 1200 x 375, with the net as it was; at 667 x 375 (16:9) and on the PC it is the same as before. It follows a change of size live, paused too.
- TAP TO PLAY shows with the sound asleep, one tap wakes it up and the game loads. On the PC it does not show.
- The full screen button shows on the phone, asks for full screen when tapped, hides in it and comes back; it does not show on the PC. Chrome's test mode does not let a page go full screen, so the full screen itself was not seen.
- The bigger pause: RESUME and EXIT answer to a finger.

- Third build, with pretend gamepads in the browser: the stick and the cross move the left paddle and the right stick the right one; Start pauses, the cross goes to EXIT and back, A resumes. With two gamepads, each moves its own paddle and a goal is felt in both. With the keys only, nothing vibrates. On the pretend phone a goal vibrates the phone until a gamepad is used, then the gamepad.
- The Windows library that vibrates the gamepads answers on this PC, with no gamepad connected.

**Leo, on his iPhone (Safari), first build:** it plays with the fingers.

**Leo, second build (2026-12-25):** "Pong esta bien". He did not go through the points of the list one by one.

**Not checked:** a real gamepad and a real Android phone (nobody has felt the vibration yet), the sound of the second build and the home screen on a real iPhone, the full screen on a real Android or iPad, and the match on itch.io.

### If it fails

- **A paddle moves on its own with a gamepad plugged in:** Settings > Gamepads = Off.
- **The vibration annoys:** Settings > Vibration = Off, or lower Vibration Strength.
- **A paddle moves on its own or the button is in the way:** Settings > Touch Controls = Off.
- **The wide field is wrong or not liked:** Settings > Screen Shape = Exact 16x9 (the 16:9 field, black at the sides).
- **The web page looks wrong:** restore `Assets/WebGLTemplates/Itch Embed/index.html` from git.
- **Anything else:** restore the files from git and delete `TouchPaddles.cs` and `WideField.cs` with their `.meta`.

### To test (Leo)

1. Play in the editor with the keys and the mouse: everything as before, and no pause button on the screen.
2. Settings > Touch (phone and tablet) > Touch Controls: On. Rest the mouse on it and read the infotip.
3. On the phone, held sideways: the logo goes away with a tap, and the match starts.
4. A thumb on each side: each paddle goes to the height of its thumb. Both at once.
5. Slide a thumb quickly up and down: the paddle follows and stops at the walls.
6. The pause button (next to the right score): PAUSED. Tap RESUME: the count, and the match goes on. Tap EXIT: back to the logo.
7. RESUME and EXIT are bigger: easy to hit with a finger, and they look right on the computer too.
8. On the phone, held sideways: the walls reach both edges and there is no empty black at the sides.
9. On the phone: TAP TO PLAY (TOCA PARA JUGAR) shows first; after the tap, the "Yooo" of the logo is heard, and then the bounces and the goals.
10. In the editor, Game view at 16:9: the field is the same as always. At 21:9: it reaches the sides.
11. On an Android phone or an iPad, if there is one at hand: the button with four corners, next to the left score, goes to full screen and hides.
12. In the editor with an Xbox gamepad: the left stick and the cross move the left paddle, the right stick moves the right one. Start pauses, the cross moves between RESUME and EXIT, A presses.
13. The same: the ball hits the left paddle: a tick. A goal: a longer one. With the keys only, nothing vibrates (after 20 seconds without touching the gamepad).
14. With two gamepads: one for each paddle, and each one feels only its own paddle.
15. On an Android phone, if there is one at hand: a tick for each hit and a longer one for a goal. On an iPhone nothing: Apple does not allow it.
16. Settings > Gamepad and Vibration: Vibration = Off hides Vibration Strength, and nothing vibrates.

### Version

**Version (#VERSION-01).** 3.0 is **3.01** now, in Project Settings > Player > Version and in the version text of `01 - Game` (hidden unless Settings shows it). Leo: "A TODOS los juegos les ponemos xx.01 en su version. Project settings y main menu. Porque todos salen con novedades." The builds on itch.io still say 3.0 until the next upload.

## Mobile friendly on itch.io (#MOBILE-FRIENDLY1)

Leo, 2026-12-25: "ahora ya es todo Mobile friendly para todos esos juegos". Tick "Mobile friendly" on the page when the new builds go up, and take out the line of the description that says it does not run on phones. Until then the page has the old build, without finger controls.

The page text for that day is ready, Spanish and English: `Marketing/Itch.io Page/Description (next build).html` (the phone line, the finger controls, the iPhone sound line). **Not on the page yet.** The "last update" date in it is changed on the day of the upload.

## Nine pictures for the itch.io page (#SHOTS-NEW1, 2026-12-26)

The page had three. Nine now, as in every game: other scores, and the paddles and the ball in other places. 1920 x 1080, from a Windows test build of a copy. Leo said yes to the nine.

- `Marketing/Itch.io Screenshots`, 01 to 09. The old ones are in `Not Used`, numbered 01, 02, 03... with no gaps (never "08 - 02"), here and in the all-games backup.
- **Not on itch.io yet:** they go up with the next build.

## The page text and the devlog for the next build (#ITCH-NEXT1, 2026-12-26)

- The text was ready: `Marketing/Itch.io Page/Description (next build).html`.
- Devlog: `Marketing/Itch.io Devlogs/SUPER FAST Pong! - Devlog 02 (2026-12-25, ES-EN).md`, up to date with everything of these days. **NOT POSTED.**
- `Description (itch).html` was compared word by word with the live page: the same.
- Nothing went up to itch.io. The day of the build: that text, the "Last update" date in both languages, the nine screenshots and the devlog.
