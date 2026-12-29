# Changelog 2026-12-27: two fingers at once and the phone page in seven languages, and speed on phones

From the first try on a real iPhone. The version is the same. Nothing was published.

## Two fingers: lifting one released the other too (#TOUCH-LIFT1)

- **Seen by Leo on his iPhone (in another game with the same Unity):** with two buttons held, lifting one finger released both.
- **Tried first, not enough:** Safari hands over the same finger object every time, and Unity 2020 leaves a mark on it. The page now gives Unity a clean copy. It cured the error in Chrome on the computer; on the real iPhone it went on.
- **Now:** the game no longer asks Unity for its fingers. It takes them straight from the browser, which reports them right on the iPhone (recorded there). Menus still use Unity's.
- **Where:** `GameFingers.cs` and `Assets/Plugins/WebGL/GameFingers.jslib` (new, the same files in every game that needs them), used by `TouchPaddles.cs`; and the page, `Assets/WebGLTemplates/Itch Embed/index.html`.
- **Checked:** the web build with two fingers: each one takes its own paddle, and lifting one leaves the other paddle where its finger is. Leo confirmed the same cure on his iPhone, 2026-12-27, in the other game; this one is still to be tried there.
- **To undo:** use `Input.touchCount` and `Input.GetTouch` again in place of `GameFingers`.

## Less work for the phone, the same in every game (#DIAG-PHONE1, #STUTTER-CAP1)

- **Diagnostics:** the [Diag] lines are no longer written in the browser of a phone, where nobody can read them and each one costs time. The Editor, the PC, the Mac and the web page on a computer keep them all. Errors are written everywhere.
- **After a stutter:** the game catches up 0.1 s at most (it was 0.33 s). One long frame no longer brings a second one behind it, with up to 16 steps of physics in it. **Since 2026-12-29 only on a phone (#STUTTER-CAP2):** `GamePhonePace.cs`; the Project Settings are the ones of always.
- **Where:** `GameDiagnosticsSettings.cs` (the same file in every project) and Project Settings > Time > Maximum Allowed Timestep.

## The texts of the tap screen, in the phone's language (#WEB-DESKTOP1, #WEB-LANG1)

- **Now:** under TAP TO PLAY a line says the game was designed for desktop first and plays best on a computer. That line, TAP TO PLAY and the silent mode line come in the language of the phone: Spanish, Portuguese, French, German, Italian or Japanese. Any other language: English.
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html`. Nothing inside the game changed.
- **Checked:** the page opened as a pretend phone of 750 x 292 (the size Leo's iPhone gives). The seven languages, one in each of the eight games that play on phones, and a phone in Chinese, which shows English.
