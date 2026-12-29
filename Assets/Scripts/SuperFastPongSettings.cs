using UnityEngine;

/// <summary>
/// (2026-12-16 #SOCIAL1) The game's own settings, edited in the Inspector: Assets/Resources/SuperFastPongSettings.asset
/// (Tools > SUPER FAST Pong Settings selects it). Every option is an enum. While the asset does not exist, the defaults
/// below are used. Read live: a change made in the Inspector during Play shows at once.
/// (2026-12-17 #PONG-SETTINGS1) Cheat panel, ball and logo options added; the Inspector (SuperFastPongSettingsEditor) also
/// has the cheat panel's buttons as "QA cheats (Play only)", and "Restore Defaults" on top puts back the values written here.
/// </summary>
public class SuperFastPongSettings : ScriptableObject
{
    public const string ResourcesName = "SuperFastPongSettings";

    /// <summary>The social icons (itch.io, Instagram, YouTube).</summary>
    public enum SocialIconsMode
    {
        [Tooltip("The icons are not shown.")]
        Hidden = 0,
        [Tooltip("The icons are shown.")]
        Shown = 1,
    }

    /// <summary>The version text (v3.01) at the bottom right. (2026-12-17 #PONG-HUD-CLEAN1)</summary>
    public enum VersionLabelMode
    {
        [Tooltip("The version is not shown.")]
        Hidden = 0,
        [Tooltip("The version is shown.")]
        Shown = 1,
    }

    /// <summary>The sound of a goal (a point). (2026-12-17 #PONG-GOAL-SFX1, #PONG-GOAL-SFX2: the first three, 1 to 3, were
    /// too loud and harsh; they are "(Not Used)" files now and their numbers are not reused.)</summary>
    public enum GoalSoundMode
    {
        [Tooltip("No sound on a goal (as in v2.0).")]
        Off = 0,
        [Tooltip("Goal - Soft Chime: two bell notes ringing out.")]
        SoftChime = 4,
        [Tooltip("Goal - Marimba Up: three short wooden notes up.")]
        MarimbaUp = 5,
        [Tooltip("Goal - Coin: two quick notes, low then high.")]
        Coin = 6,
        [Tooltip("Goal - Warm Pluck: one low, round note. The quietest.")]
        WarmPluck = 7,
    }

    /// <summary>An option that is on or off. (2026-12-17 #PONG-SETTINGS1)</summary>
    public enum OnOff
    {
        Off = 0,
        On = 1,
    }

    /// <summary>What may vibrate. (2026-12-25 #VIBRATE1)</summary>
    public enum VibrationMode
    {
        Off = 0,
        GamepadOnly = 1,
        PhoneOnly = 2,
        GamepadAndPhone = 3,
    }

    // (2026-12-17 #PONG-CHEATS1) Leo: "f2, settings, cheats". Same panel, key and switch as the other games.
    [Header("Cheat panel (every build, release too)")]
    [Tooltip("The Cheat Panel Key (F2 by default) opens the cheat panel in EVERY build, release too: points, reset score, serve "
        + "again, ball speed-up, paddles that play by themselves, game speed, hide UI, go to scene. Off = no cheat panel "
        + "(nothing opens, every cheat back to normal). The Cheat Panel Key again, Esc or a click outside the panel closes it.")]
    public OnOff cheatPanel = OnOff.On;

    [Tooltip("The key that opens and closes the cheat panel (default F2: F1 opens the browser's help in the web build). Any key; "
        + "pick one the game does not use (W / S and the arrows move the paddles). While the panel is open, Esc or a click "
        + "outside it also closes it. This key never skips the Osaka Studios logo. Live in Play.")]
    public KeyCode cheatPanelKey = KeyCode.F2;

    // (2026-12-17 #PONG-FASTBALL1) The ball speeds up x1.3 on every bounce and its collider is a trigger: from about
    // 10 bounces on it moved further in one physics step than a paddle is wide and went through it (a point for the
    // other side with the paddle in place) or through a wall.
    [Header("Ball")]
    [Tooltip("On (default) = before every physics step the ball looks ahead along its path; a wall or paddle it would reach "
        + "this step is hit there, at any speed. Off = only the trigger, as in v2.0: a very fast ball can go through a paddle "
        + "or a wall. The bounce itself (angle, x1.3 speed-up, sound) is the same either way. Live in Play.")]
    public OnOff fastBallGuard = OnOff.On;
    [Tooltip("(2026-12-24 #PONG-SMOOTH1) The physics moves the ball and the paddles 50 times a second. On (default) = they are "
        + "drawn in between too, so they move in every frame on a 60 or 144 Hz screen; what is seen comes up to 0.02 s later. "
        + "Off = drawn only where the physics leaves them, as before. The match itself is the same. Live in Play.")]
    public OnOff smoothMotion = OnOff.On;

    [Header("Screen")]
    [Tooltip("(2026-12-18 #SCREEN-SHAPE1) How the picture fits a screen that is not 16:9 (a 16:10 laptop, 4:3, the 960x600 "
        + "web frame, 21:9). Keep 16x9 Picture = a narrower screen shows the same 16:9 picture with black bars "
        + "above and below, nothing cut; on a wider one (a phone, 21:9) the field reaches the sides: walls, paddles and goals "
        + "(default). Exact 16x9 = always the 16:9 picture, bars at the sides too on a wider screen (the default until "
        + "December 25, 2026). Fill Screen = no bars, as the old versions: a narrower "
        + "screen loses the sides. Live in Play. The menus and the score always fit (canvases on Expand, #UI-EXPAND1).")]
    public GameScreenShape.Mode screenShape = GameScreenShape.Mode.Keep16x9Picture;   // (2026-12-25 #WIDE-FIELD1) was Exact16x9, before WideField

    /// <summary>When the mouse pointer hides. (2026-12-24 #CURSOR-HIDE1)</summary>
    public enum MousePointerMode
    {
        [Tooltip("Never hidden.")]
        AlwaysVisible = 0,
        [Tooltip("Hidden when a key is used, back when the mouse moves. In the editor too.")]
        HiddenWithKeys = 1,
        [Tooltip("The same, in a build only. In the editor the pointer always shows.")]
        HiddenInBuildsOnly = 2,
    }

    // (2026-12-25 #TOUCH1) Leo: the web build on a phone, "para poder controlarlo con los dedos".
    [Header("Touch (phone and tablet)")]
    [Tooltip("On (default) = on a phone or tablet the left half of the screen moves the left paddle and the right half the right one: "
        + "the paddle goes to the height of the finger, as fast as with the keys. Two fingers move both. A pause button shows at the "
        + "top. With a mouse and keys nothing changes: it starts with the first finger on the screen. Off = no fingers. Live in Play.")]
    public OnOff touchControls = OnOff.On;

    // (2026-12-25 #GAMEPAD1 #VIBRATE1) Leo: "De hecho a Pong deberiamos ponerle tambien. Idem joystick."
    [Header("Gamepad and Vibration")]
    [Tooltip("On (default) = the first gamepad moves the left paddle, the second one the right paddle (left stick or cross) and Start "
        + "pauses. With one gamepad its right stick moves the right paddle. The keys go on working. Off = keys and fingers only. Live in Play.")]
    public OnOff gamepads = OnOff.On;
    [Tooltip("What vibrates when the ball hits a paddle and when there is a goal: the gamepad, the phone, or both (default). Only what "
        + "is being played with. An iPhone does not let a web page vibrate it. Live in Play.")]
    public VibrationMode vibration = VibrationMode.GamepadAndPhone;
    [Tooltip("How strong the vibration is: 1 = as made, 0 = nothing. Live in Play.")]
    [Range(0f, 1f)] public float vibrationStrength = 1f;

    [Header("Mouse")]
    [Tooltip("The mouse pointer. Hidden In Builds Only (default): in a build it hides when a key is used and comes back when the "
        + "mouse moves or clicks; in the editor it always shows. Hidden With Keys: in the editor too. Always Visible: never "
        + "hidden. The pause and the cheat panel always show it. Live in Play.")]
    public MousePointerMode mousePointer = MousePointerMode.HiddenInBuildsOnly;

    // (2026-12-17 #OSAKA-SKIP3) The logo's skip, in the settings as in the other games (was the bool Any Button Switches
    // Scene on the logo scene, which was on).
    [Header("Osaka Studios logo")]
    [Tooltip("How the Osaka Studios logo can be skipped. Key Button Or Click (default, as before) = any key, joystick button "
        + "or mouse click, and one tap on a phone. Key Or Button Only = clicks do not skip. No Skip = it always plays to the end. The Cheat Panel Key "
        + "and clicks on the cheat panel never skip it. Live in Play.")]
    public OsakaStudios.SkipMode osakaStudiosSkip = OsakaStudios.SkipMode.KeyButtonOrClick;

    // (2026-12-17 #PONG-GOAL-SFX1) Leo: "un sfx cuando hacen un gol". Three versions to choose by ear.
    [Header("Sound")]
    [Tooltip("The sound when a player scores (the ball leaves the field). Off = no sound, as in v2.0. The four sounds are "
        + "in Assets/Sounds (Goal - ...), made by Tools/make_goal_sfx.py, and wired on the Game Controller of 01 - Game. "
        + "Live in Play: change it and score again to hear the next one. All four are soft and about as loud.")]
    public GoalSoundMode goalSound = GoalSoundMode.MarimbaUp;   // Leo's final pick (2026-12-17)
    [Tooltip("Volume of the goal sound, 0 to 1 (1 = as the file is). Live in Play.")]
    [Range(0f, 1f)] public float goalVolume = 1f;

    // (2026-12-24 #PONG-PAUSE1) Leo: "Pausa y salida. Con un hover y click".
    [Header("Pause")]
    [Tooltip("The key that pauses the match and goes on again (default Esc). In a web page in full screen the browser keeps the "
        + "first Esc to leave full screen; the next one pauses. Pick one the game does not use (W / S and the arrows move the "
        + "paddles). Live in Play.")]
    public KeyCode pauseKey = KeyCode.Escape;
    [Tooltip("(2026-12-24 #RESUME-CD1) Seconds counted down on the screen after RESUME or the pause key, with the match still "
        + "stopped, to get back to the keys. 1 (default); 0 = it goes on at once. The pause key during the count opens the menu "
        + "again. Live in Play.")]
    [Range(0f, 5f)] public float resumeCountdown = 1f;
    [Tooltip("(2026-12-26 #AUTO-PAUSE1) On (default) = on the web the game pauses by itself when its page is hidden: a call, another "
        + "app or tab, a locked screen. The pause is open when the player comes back. A click outside the game does not pause it. "
        + "Off = the game goes on as soon as the page is seen again. The Windows, Mac and Linux builds do not use it. Live in Play.")]
    public OnOff pauseWhenHidden = OnOff.On;
    [Tooltip("Volume of the hover and click sounds of the pause, 0 to 1 (0 = silent). Live in Play.")]
    [Range(0f, 1f)] public float menuVolume = 0.7f;
    // (2026-12-28 #PAUSE-SOUND1)
    [Tooltip("Played when the pause opens, at the volume of the other menu sounds. Empty = silent. Live in Play.")]
    public AudioClip pauseOpenSound;
    [Tooltip("Played when the pause closes with its key (the button Resume has its own sound). Empty = silent. Live in Play.")]
    public AudioClip pauseCloseSound;

    [Header("Social icons")]
    [Tooltip("The itch.io, Instagram and YouTube icons at the bottom right of the game screen (this game has no menu, so they sit on the field). Hidden (default) or Shown. "
        + "Which ones, their order and their links: the list below. Applied live, in Play and outside Play.")]
    // (2026-12-17 #PONG-HUD-CLEAN1) Leo: "saca logos y version. Tapan la pantalla." Hidden by default (was Shown, #SOCIAL-ON2).
    public SocialIconsMode socialIcons = SocialIconsMode.Hidden;

    [Tooltip("The version text (\"v3.01\", from Player Settings > Version) under the icons. Hidden (default) or Shown. "
        + "It covers the bottom wall. Applied live, in Play and outside Play.")]
    public VersionLabelMode versionLabel = VersionLabelMode.Hidden;   // (2026-12-17 #PONG-HUD-CLEAN1)

    // (2026-12-16 #SOCIAL-ROW1) Leo: "sacas totalmente cosas rigidas de codigo y pasa todo a settings. Todos los proyectos, con todos los iconos".
    [Tooltip("The icons from left to right: shown or hidden, the page each one opens, and arrows to change the order. They sit "
        + "together at the right, with no gap. An icon with no link is not shown. Only while the option above shows them. "
        + "Live, in Play and outside Play.")]
    public SocialIconsSettings socialIconRow = new SocialIconsSettings(
        new SocialIconEntry(SocialIcon.Itch, "https://osakastudios.itch.io/"),
        new SocialIconEntry(SocialIcon.Instagram, "https://www.instagram.com/leomonge1986/"),
        new SocialIconEntry(SocialIcon.YouTube, "https://www.youtube.com/@leomonge2626"),
        new SocialIconEntry(SocialIcon.Facebook),
        new SocialIconEntry(SocialIcon.Twitter),
        new SocialIconEntry(SocialIcon.Steam));

    /// <summary>The black fade screen while you edit. (2026-12-24 #EDIT-BLACK1)</summary>
    public enum BlackScreensMode
    {
        [Tooltip("Not drawn while you edit; a click goes through it.")]
        Hidden = 0,
        [Tooltip("Drawn over everything, as in the scene.")]
        Shown = 1,
    }

    [Header("Editor")]
    [Tooltip("The black fade screen of the logo scene while you edit. Hidden (default) = it does not cover the Scene view nor the "
        + "Game view, and a click goes through it. Shown = drawn over everything. In Play and in builds it is always there, and "
        + "nothing in the scene changes.")]
    public BlackScreensMode editModeBlackScreens = BlackScreensMode.Hidden;

#if UNITY_EDITOR
    /// <summary>Raised after any change in the Inspector of this asset (editor only).</summary>
    public static event System.Action EditorSettingsChanged;

    private void OnValidate()
    {
        UnityEditor.EditorApplication.delayCall += () => EditorSettingsChanged?.Invoke();
    }
#endif

    /// <summary>When the mouse pointer hides (no asset: in builds only).</summary>
    public static MousePointerMode MousePointerChoice { get { return Current.mousePointer; } }

    /// <summary>The paddles and the pause with a finger (no asset: on).</summary>
    public static bool TouchControlsOn { get { return Current.touchControls == OnOff.On; } }

    /// <summary>The paddles and the pause with a gamepad (no asset: on).</summary>
    public static bool GamepadsOn { get { return Current.gamepads == OnOff.On; } }

    /// <summary>The gamepad vibrates (no asset: yes).</summary>
    public static bool GamepadVibrationOn { get { return (Current.vibration & VibrationMode.GamepadOnly) != 0; } }

    /// <summary>The phone vibrates (no asset: yes).</summary>
    public static bool PhoneVibrationOn { get { return (Current.vibration & VibrationMode.PhoneOnly) != 0; } }

    /// <summary>How strong the vibration is, 0 to 1.</summary>
    public static float VibrationStrength { get { return Mathf.Clamp01(Current.vibrationStrength); } }

    /// <summary>The key that pauses and goes on (no asset: Esc).</summary>
    public static KeyCode PauseKey { get { return Current.pauseKey; } }

    /// <summary>Seconds counted down before the match goes on (Resume Countdown); 0 = at once.</summary>
    public static float ResumeCountdown { get { return Mathf.Max(0f, Current.resumeCountdown); } }

    /// <summary>On the web, a hidden page pauses the match (no asset: on).</summary>
    public static bool PauseWhenHiddenOn { get { return Current.pauseWhenHidden == OnOff.On; } }

    /// <summary>The volume of the pause's sounds (Menu Volume), 0 to 1.</summary>
    public static float MenuVolume { get { return Mathf.Clamp01(Current.menuVolume); } }

    /// <summary>The goal sound chosen (Goal Sound).</summary>
    public static GoalSoundMode GoalSound { get { return Current.goalSound; } }

    /// <summary>The goal sound's volume (Goal Volume), 0 to 1.</summary>
    public static float GoalVolume { get { return Mathf.Clamp01(Current.goalVolume); } }

    /// <summary>True when the version text is shown (Version Label = Shown).</summary>
    public static bool VersionLabelShown { get { return Current.versionLabel == VersionLabelMode.Shown; } }

    /// <summary>The row of icons while it is shown; null = hidden.</summary>
    public static SocialIconsSettings SocialRow
    {
        get { return Current.socialIcons == SocialIconsMode.Shown ? Current.socialIconRow : null; }
    }

    /// <summary>The cheat panel is allowed (no asset: on).</summary>
    public static bool CheatPanelOn { get { return Current.cheatPanel == OnOff.On; } }

    /// <summary>The key that opens / closes the cheat panel (no asset: F2).</summary>
    public static KeyCode CheatPanelKey { get { return Current.cheatPanelKey; } }

    /// <summary>The ball looks ahead for walls and paddles before every physics step (no asset: on).</summary>
    public static bool FastBallGuardOn { get { return Current.fastBallGuard == OnOff.On; } }

    /// <summary>The ball and the paddles are drawn between the physics steps too (no asset: on).</summary>
    public static bool SmoothMotionOn { get { return Current.smoothMotion == OnOff.On; } }

    /// <summary>(#SCREEN-SHAPE1) How the picture fits a screen that is not 16:9 (GameScreenShape reads it).</summary>
    public static GameScreenShape.Mode ScreenShape { get { return Current.screenShape; } }

    /// <summary>How the Osaka Studios logo can be skipped (no asset: key, button or click).</summary>
    public static OsakaStudios.SkipMode OsakaStudiosSkip { get { return Current.osakaStudiosSkip; } }

    private static SuperFastPongSettings loaded;
    private static SuperFastPongSettings defaults;
    private static bool triedLoad;

    /// <summary>The asset in Resources, or a default instance (the values above) when there is none.</summary>
    public static SuperFastPongSettings Current
    {
        get
        {
            if (!triedLoad || (loaded == null && Application.isEditor))
            {
                loaded = Resources.Load<SuperFastPongSettings>(ResourcesName);
                triedLoad = true;
            }
            if (loaded != null) return loaded;
            if (defaults == null)
            {
                defaults = CreateInstance<SuperFastPongSettings>();
                defaults.hideFlags = HideFlags.HideAndDontSave;
            }
            return defaults;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        triedLoad = false;
        loaded = null;
    }
}
