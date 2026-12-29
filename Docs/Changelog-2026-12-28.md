# Changelog 2026-12-28: the loading bar, no hover sound with fingers, less work per frame; the F2 panel without capitals

The version is the same. Nothing was published.

## The loading bar only goes forward (#WEB-BAR1)

- **Seen by Leo in every game:** under the Unity logo the bar loaded twice, or loaded and then went back.
- **Why:** Unity's own number counts files, not their size: it jumped, waited a long time near 60 %, and could go back when another file started.
- **Now:** the bar follows the bytes that arrive (85 % of it) and goes on, slower and slower, while the game starts. It never goes back.
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html`. Nothing inside the game changed.
- **Checked:** the bar recorded frame by frame in one game of each kind of page: never one step back.

## With fingers the menus no longer make the hover sound (#FINGER-HOVER1)

- **Seen by Leo on his iPhone:** the hover sound played several times under a finger.
- **Why:** a finger that slides or taps enters every button it passes, as a mouse does.
- **Now:** with fingers the hover sound is silent; the press sound stays. With a mouse, keys or a gamepad nothing changed.
- **Where:** `GameFingerHover.cs` (new, the same file in every game that has it), used by `MenuSocialLink.cs` and `PauseMenu.cs`.

## The closed cheat panel costs nothing (#GUI-OPEN1)

- **Why:** Unity prepares a panel of this kind twice a frame, also when it is closed. On a phone that time counts.
- **Now:** the panel is drawn by a small component that is on only while it is open.
- **Where:** `GameOpenPanel.cs` (new, the same file in every game that has it) and `SuperFastPongCheatPanel.cs`.

## The F2 panel without shouting (#F2-CAPS1)

- **Before:** the titles were turned into capitals by the code, and some switches were typed in capitals to stand out.
- **Now:** titles and switches are written like the rest of the game: "No damage: On".
- **Checked:** only the texts changed in the code. The names of the keys stay as they are.

## A pressed button is seen, and a button that changes the scene waits for its sound (#MENU-PRESS1, #MENU-BLINK1, #PAUSE-SOUND1)

- **Before:** the action came in the same frame as the press. The menu went away before the press was seen, and the sound was lost under the change of scene.
- **A press:** the button looks pressed for 0.12 seconds and then does its action. The sound is heard at once.
- **A button that goes to another scene, or closes the game** (Exit): it blinks while its sound is heard, between 0.35 and 0.66 seconds, and then it goes. Closing the menu in that moment stops it.
- **Meanwhile** the other buttons take no press.
- **The pause:** it opened and closed in silence. It has a sound for each now. Settings > Pause: Pause Open Sound and Pause Close Sound. Empty = silent. The button Resume keeps its own sound.
- **To change it:** the times are at the top of `GameButtonPress.cs`.
- **Where:** `GameButtonPress.cs` (new), `PauseMenuButton.cs`, `PauseMenu.cs`, `SuperFastPongSettings.cs`.
- **Checked:** by a script in a copy, every button of the pause: the sound at the press, the look, the time and the scene it goes to. Not on a real phone.

## Another sound when a button is pressed (#MENU-CONFIRM1)

- **Asked by Leo:** he likes this one more.
- **Now:** `UI Confirm (Arcade Pulse) - 02.wav`, short (0.3 seconds). It sounds twice at once, because it is short and the music covered it.
- **Before:** `UI Confirm (Confirm 09) - 01.mp3`, kept beside it as (Not Used).
- **The blink** of a button that changes the scene, or closes the game, is 0.35 seconds now: it follows the length of the sound.
- **Where:** Click Sound of the Pause Menu (scene 01) and `PauseMenu.cs`.
- **Checked:** the code and the files, by reading. **Not heard yet** in a build.

## Every button of the menus blinks, always (#MENU-BLINK2)

- **Asked by Leo:** some buttons blinked and others only looked pressed. If it blinks, it always blinks.
- **Now:** the buttons of the pause. The ones that stay in the menu blink for 0.35 seconds and then act. The ones that leave go on while their sound lasts, as before.
- **To change it:** the times are at the top of `GameButtonPress.cs`.
- **Where:** `GameButtonPress.cs`.
- **Checked:** by a script in a copy, with the keys and with a click held for 1 second: the pause. Not on a real phone.

## The public texts, up to date (#DEVLOG-UPDATE1)

- **What:** Devlog 02, in Spanish and English. Not posted.
- **Now they tell:** the sound of the pause and the buttons that blink.
- **Where:** `Marketing/`.
- **Checked:** each line against the sections of this file. The texts wait for the next builds.
