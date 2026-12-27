# SUPER FAST Pong!: changelog 2026-12-26, the last full pass

### Summary
```
A paddle no longer slides by itself after a pause, nor shakes under a finger on a slow phone. Sharp letters on phones, more gamepads recognised as Xbox ones, the first ball of the Exact 16x9 screen at its right speed, and the art without compression (#PONG-PAUSE2, #TOUCH2, #WEB-PHONE1, #GAMEPAD2, #WIDE-FIELD2, #ART-RAW1). On the web the game pauses by itself when its page is hidden: a call, another app or tab (#AUTO-PAUSE1). A gamepad button or stick held since before no longer opens the pause or moves its selection, and a click anywhere outside the cheat panel closes it (#GAMEPAD3, #CHEAT-CLOSE3)
```

### Description

Every script, setting, picture, sound and page of the game was checked before the 3.01 upload. This is what was wrong. The version stays 3.01. Nothing was published.

"Before" and "after" below are two web builds of a copy of the project, one without these changes and one with them, played in Chrome by a script, with fingers (812 x 375 and 667 x 375) and with keys (960 x 540).

## 1. The paddle slid by itself after the pause (#PONG-PAUSE2)

- **What:** hold W, press Esc, let go of W, RESUME: the paddle moved on by itself. Unity eases a key out little by little, and that stands still while the match is stopped, so after the pause the key still counted as held.
- **Now:** what is left of a key from before the pause is not used. A key that is really held after it works as always. (`Paddle.cs`)
- **Checked:** the same keys in both builds. Before: from the first physics step after the pause the paddle slid from -1.35 to -0.23, about a sixth of the screen's height. After: -1.37 all the time.
- **Not tested:** by hand, on a real keyboard.

## 2. The paddle shook under the finger on a slow phone (#TOUCH2)

- **What:** the paddle's speed was worked out for one physics step (0.02 seconds) but lasted a whole frame. Under 50 frames a second (a phone saving battery draws 30) that is two steps or more: the paddle went past the finger and came back.
- **Now:** it is worked out for the whole frame. At 50 frames or more nothing changes. The top speed is the same. (`Paddle.cs`)
- **Checked:** a still finger at 20 frames a second. Before: the paddle went up and down without end, by half a unit or more. After: it stands still. With a finger going down at 30 frames: before, the paddle jumped back up by 0.23 to 0.32; after, by less than 0.04. Each build was played twice.
- **Not tested:** on a real phone in low power mode.

## 3. Sharp letters on phones (#WEB-PHONE1)

- **What:** the web page drew the game at one pixel per point on a phone, and the phone stretched it over the 2 or 3 it has: soft score, pause button and menu.
- **Now:** up to 2 pixels per point. (`Assets/WebGLTemplates/Itch Embed/index.html`)
- **Checked:** the game is drawn at 1624 x 750 instead of 812 x 375. Fingers, pause button, RESUME and EXIT land where they should at both sizes, and turning the phone works.
- **Cost:** four times the pixels to draw. It is a light game, but its speed on a real phone was **not** measured.
- **To undo:** `config.devicePixelRatio = 1;` in that file.

## 4. More gamepads recognised as Xbox ones (#GAMEPAD2)

- **What:** on Windows the game knew an Xbox gamepad by the word "Xbox" in its name. The same kind from other makers can be called "Controller (Gamepad F310)": its cross and shared right stick did nothing, and Start was looked for on another button.
- **Now:** a name that begins with "Controller (" counts too. (`PongGamepads.cs`)
- **Checked:** it compiles, and that name is in the device list of a gamepad library. **Not tested** with a real gamepad of that kind.

## 5. The first ball in Exact 16x9 (#WIDE-FIELD2)

- **What:** with Screen Shape on Exact 16x9 (not the default) and a wide screen, the first ball was served before the side bars were in place, as fast as on the wide field (up to 1.22 times on an 812 x 375 screen).
- **Now:** with that option the field is never wide. (`WideField.cs`)
- **Checked:** the log says 1.22 at the first serve before, and never leaves 1.00 after.

## 6. The art without compression (#ART-RAW1)

- **What:** the field, the ball and the paddle were imported with compression; the logo and the icons were not.
- **Now:** Compression: None on the three. Size, filter (soft, on purpose) and pixels per unit are the same. (`Assets/Art/ping_pong_8bit_*_glowy.png.meta`)
- **Checked:** pictures of both builds. Almost the same to the eye: 17 of 255 at most, in the glow at the corners of the walls. About half a MB more of memory.

## 7. Settings and texts (#SETTINGS-TEXT1)

- The settings file has every option written in it now (15 were missing and used the values of the code). No value changed: Unity compared it with the defaults and they are equal.
- Infotips: the social icons are at the bottom right, not the top; the version text is under them and covers the bottom wall; its example says v3.01.
- A commented-out line is gone from `Ball.cs`.
- `README.md`: v3.01, and the page text for the next build is in the list.

## 8. The game pauses by itself when its page is hidden (#AUTO-PAUSE1)

Leo said yes on 2026-12-26.

- **What:** on the web, in every browser, phone and computer: a call that covers the page, another app or tab, a locked screen. When the player comes back, the pause is open, as if they had pressed it. RESUME counts 1 second, as always.
- **Why:** the match went on as soon as the page was seen again, with nobody ready.
- **How:** the page tells the game that it was hidden (`Plugins/WebGL/GamePageHidden.jslib`), and `PauseMenu.cs` opens the same pause as Esc. A click outside the game does not pause it. Hidden during the countdown: the menu again. In the logo, or with the pause already open: nothing. With the F2 panel open it pauses too, and the menu waits under the panel.
- **The match does not move on coming back.** The first frame after it plays a third of a second at once, before the pause could open, and the ball could go in with nobody there. So the game asks at the first physics step too, and the other steps of that frame do nothing. (`PauseMenu.cs`, `Ball.cs`)
- **Fingers and keys** that were down when the page went away count again only when pressed again: the page may never hear that they were let go. (`TouchPaddles.cs`)
- **Setting:** Pause > Pause When Hidden, On (default) or Off. The Windows, Mac and Linux builds do not use it.
- **Checked:** in a web build of a copy, in Chrome, by really going to another tab and back, as a phone (812 x 375) and as a computer (960 x 540). In play, in the countdown, already paused, two times in a row, in the logo and then a match, after EXIT and a second match, only a loss of focus, the setting Off, with the F2 panel open: all right. After RESUME the ball has the same speed and place, the sound is on, and an old finger or key moves nothing. The ball moved 0.55 on coming back before the physics was held, 0.000 after. With the page's sound put to sleep, the tap on RESUME wakes it.
- **Not tested:** a real call, a locked screen or another app on a real phone; Safari; the game inside itch.io's page.
- **To undo:** Pause When Hidden = Off.

## 9. A gamepad button held since before counted as pressed now (#GAMEPAD3)

- **What:** four cases, each seen in a web build with a made-up gamepad.
  - Start pressed with the F2 panel open and still held when it closes: the pause opened.
  - Start that skips the logo, still held when the match begins: the match began in pause.
  - The cross already down when the pause opens: the selection went to EXIT.
  - The stick already down when the pause opens (moving a paddle and pressing Start): the selection went to EXIT, and A left the match.
- **Why:** the game remembers if Start and the cross were down in the last frame, but it read them only when it used them. The stick is read by Unity's Event System, which also moves with a stick that is only held.
- **Now:** Start and the cross are read in every frame, before anything else, and once when the match opens. The stick does nothing in the menu until it has been let go once; Enter, Space and A wait for that too. (`PauseMenu.cs`, `PongGamepads.cs`)
- **Checked:** the same tests on both builds: four faults before, none after. A new press of Start, the cross, the stick and A still works.
- **Not tested:** a real gamepad, and the Windows build.

## 10. The F2 panel: a click on the right part of the screen, and a key let go (#CHEAT-CLOSE3)

- **What:** a click outside the panel closed it only on the left part of the screen (up to 588 of 960 pixels; 408 of 812 on a phone). Further right, a click or a finger did nothing. And a key let go just before the panel closed went on moving the paddle (0.8 units).
- **Why:** the click was looked for inside the panel's layout area, and Unity hides the clicks beyond its edge. The key: the same as in the pause (1).
- **Now:** the click is looked for after the area, over the whole screen, and what is left of the key is not used. (`SuperFastPongCheatPanel.cs`, `Paddle.cs`)
- **Checked:** the whole list of old F2 problems, played in a web build with keys, mouse, fingers and a made-up gamepad: opening and closing, the closing click over RESUME, EXIT, the pause button and an icon, the countdown, the speeds, going to a scene from the pause, Hide UI, the automatic pause behind it, and the sizes 960 x 540, 1920 x 1080 and a very low window.
- **Not tested:** by hand, and in the Windows build.

## 11. Silence while the page is hidden (#WEB-SOUND3)

- **What:** with another tab or app in front, or a locked screen, the browser version now goes silent, and it sounds again on coming back. Leo said yes on 2026-12-26.
- **How:** the page itself stops and wakes the sound output. (`Assets/WebGLTemplates/Itch Embed/index.html`)
- **Checked:** In Chrome, with another tab really in front: the clock of the sound moved 12.1 seconds while hidden before, and 0 now. After four quick changes of tab it still sounds.
- **Not tested:** a real phone. If one does not wake the sound by itself, the next tap does.

## What to test

1. In the editor, `01 - Game`, Play. Hold W, press Esc, let go of W, click RESUME: after the count the left paddle stays where it was.
2. On the phone, with the new web build: the score and PAUSED look sharp, and the game runs as smoothly as before.
3. On the iPhone, Low Power Mode on: hold a finger still. The paddle stands still.
4. With a gamepad that is not from Xbox but is of its kind (a Logitech F310, for example), on Windows: the cross moves the left paddle, the right stick the right one, Start pauses.
5. On the iPhone, with the new web build, in the middle of a match: go to another app and come back. PAUSED is on the screen and the ball is where it was. Tap RESUME: the count, then the match goes on, with sound.
6. The same with a call, and with the screen locked and unlocked.
7. On the computer, in the web build: another tab and back: PAUSED. A click on the page outside the game: it does not pause.
8. With a gamepad: push the stick down (moving a paddle), press Start and keep the stick down. PAUSED opens and RESUME stays selected. Let go of the stick and push it again: it goes to EXIT.
9. With a gamepad: F2, hold Start, F2 again, let go of Start: no pause.
10. F2, then click at the far right of the screen: the panel closes. With the pause open, F2 and a click on RESUME: only the panel closes; the next click resumes.

## No sound on an iPhone: a line under TAP TO PLAY (#WEB-SILENT1)

- **Why:** Leo heard nothing on his iPhone. It was in silent mode, which mutes web games without saying so. With it off, the game sounds.
- **Now:** on an iPhone or iPad, under TAP TO PLAY: "No sound? Turn off silent mode.", "¿No suena? Quita el modo silencio." in Spanish. On Android and on a computer it does not show.
- **Why not force the sound:** it could stop the player's own music, or play aloud where it should not.
- **File:** `Assets/WebGLTemplates/Itch Embed/index.html`. Nothing inside the game changed.
- **Checked:** the page opened as a pretend iPhone: the line is there. As a pretend Android phone in two of the games: it is not. Not seen on an iPad.
