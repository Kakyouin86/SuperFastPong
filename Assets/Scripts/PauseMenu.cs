using System.Collections;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// (2026-12-24 #PONG-PAUSE1) The pause: Esc (or Start of a gamepad, #GAMEPAD1) stops the match and shows RESUME and EXIT; Esc again goes on. Mouse, W / S, the
/// arrows and a gamepad move between the buttons; a click, Enter or Space presses one. It lives on "Pause Menu Canvas" in
/// 01 - Game; its screen is off until a pause. Esc while the cheat panel is open only closes the panel.
/// (2026-12-24 #RESUME-CD1) Going on counts down first (Resume Countdown in the settings, 1 second): the match stays stopped,
/// so the hands are back on the keys when it starts. Esc during the count opens the menu again.
/// (2026-12-26 #AUTO-PAUSE1) On the web it also opens by itself when the page was hidden (Pause When Hidden in the settings).
/// </summary>
public class PauseMenu : MonoBehaviour
{
    private const float LongestExitWait = 0.6f;   // the click is heard before the game closes, never longer than this

    [Tooltip("The pause screen (dark picture, PAUSED, the buttons). Off in the scene; shown while paused.")]
    public GameObject pauseScreen;
    [Tooltip("RESUME: the match goes on. The one selected when the pause opens.")]
    public Button resumeButton;
    [Tooltip("EXIT: closes the game. On the web a page cannot close itself: it goes back to the logo.")]
    public Button exitButton;
    [Tooltip("(#TOUCH1) The pause button at the top of the match, for a phone or tablet: there is no Esc there. Off in the scene; it "
        + "shows once the game is played with fingers (Settings > Touch Controls). Empty = no button.")]
    public RectTransform touchPauseButton;
    [Tooltip("What the countdown hides: PAUSED and the two buttons. The dark picture stays.")]
    public GameObject[] menuPieces;
    [Tooltip("The number of the countdown (its caption is its child). Off in the scene. Size, colour and place are changed on that "
        + "object; the seconds in the settings (Pause > Resume Countdown). Empty = no countdown.")]
    public TextMeshProUGUI countdownText;
    [Tooltip("The AudioSource of the menu sounds (on this object, 2D). It is heard while the game is paused.")]
    public AudioSource menuAudio;
    [Tooltip("Played when a button is selected: the mouse over it, or the keys or gamepad moving to it.")]
    public AudioClip hoverSound;
    [Tooltip("Played when a button is pressed: a click, Enter, Space or the gamepad.")]
    public AudioClip clickSound;

    private static PauseMenu instance;
    private bool paused;
    private bool exiting;
    private bool counting;         // RESUME was pressed: the number is on the screen, the match still stopped
    private float countLeft;
    private bool quiet;            // the menu selects a button by itself: no hover sound
    private GameObject selected;   // the last button selected, to select it again after a click on nothing
    private bool stickWaits;       // (2026-12-26 #GAMEPAD3) the stick was already pushed when the menu opened: not a choice yet

    /// <summary>The match is stopped now: the menu or its countdown is on the screen.</summary>
    public static bool IsPaused { get { return instance != null && instance.paused; } }

    /// <summary>(2026-12-25 #TOUCH1) The point (screen pixels) is on the pause button of a phone: that finger does not move a paddle.</summary>
    public static bool IsOnPauseButton(Vector2 point)
    {
        return instance != null && instance.touchPauseButton != null && instance.touchPauseButton.gameObject.activeInHierarchy
            && RectTransformUtility.RectangleContainsScreenPoint(instance.touchPauseButton, point, null);
    }

    /// <summary>(2026-12-25 #TOUCH1) The pause button shows during the match only, and only when the game is played with fingers.</summary>
    private void ShowTouchButton()
    {
        if (touchPauseButton == null)
            return;
        bool show = (!paused || counting) && !exiting && TouchPaddles.InUse;   // (2026-12-30 #RESUME-TOUCH1) back as the count after the pause starts
        if (touchPauseButton.gameObject.activeSelf != show)
            touchPauseButton.gameObject.SetActive(show);
    }

    private void Awake()
    {
        instance = this;
        PageWasHidden();   // (2026-12-26 #AUTO-PAUSE1) hidden during the logo: that does not pause this match
        PongGamepads.Forget();   // (2026-12-26 #GAMEPAD3) nor does the Start that skipped it
        TouchPaddles.LetGo();   // (2026-12-30 #REVIEW-PHONE1) nor does the tap that skipped it move a paddle: it was told here as a new finger, and the paddle started off its place
        if (menuAudio != null)
            menuAudio.ignoreListenerPause = true;
        if (pauseScreen != null)
            pauseScreen.SetActive(false);
    }

    private void OnDestroy()
    {
        // A scene change while paused (Exit on the web, the cheat panel's Go to scene) must not leave the game stopped.
        if (paused)
            StartTime();
        if (instance == this)
            instance = null;
    }

    private void Update()
    {
        ShowTouchButton();
        LookAtThePage();
        // (2026-12-26 #GAMEPAD3) Read in every frame, also when they do nothing: if not, one held since before counts as pressed now.
        bool start = PongGamepads.PauseDown();   // (2026-12-25 #GAMEPAD1)
        int cross = PongGamepads.CrossPressed();
        LookAtTheStick();
        if (exiting || SuperFastPongCheatPanel.BlocksGameInput)
            return;
        if (Input.GetKeyDown(SuperFastPongSettings.PauseKey) || start)
        {
            bool closes = paused && !counting;
            if (counting)
                BackToMenu();
            else if (paused)
                Resume();
            else
                Open();
            Play(closes ? SuperFastPongSettings.Current.pauseCloseSound : SuperFastPongSettings.Current.pauseOpenSound);   // (2026-12-28 #PAUSE-SOUND1)
            return;
        }
        if (counting)
        {
            // Never a jump after a long frame. The cheat panel, while open, holds the count (above).
            countLeft -= Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (countLeft <= 0f)
                GoOn();
            else
                ShowCount();
            return;
        }
        if (!paused || EventSystem.current == null || GameButtonPress.Busy)
            return;

        if (EventSystem.current.currentSelectedGameObject == null)
            SelectQuietly(selected);   // a click on nothing takes the selection away

        // The project's Vertical axis has no keys (each player has their own), so the menu reads them here.
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) || cross > 0)
            Move(true);
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S) || cross < 0)
            Move(false);
    }

    /// <summary>(2026-12-26 #GAMEPAD3) The Event System moves the selection with a stick that is only held. One pushed since the match
    /// (moving a paddle) went to EXIT as the pause opened: it does nothing until it has been let go.</summary>
    private void LookAtTheStick()
    {
        if (!paused || SuperFastPongCheatPanel.BlocksGameInput)
            stickWaits = true;
        else if (Mathf.Abs(Input.GetAxisRaw("Vertical")) < 0.5f)
            stickWaits = false;
        if (EventSystem.current != null)
            EventSystem.current.sendNavigationEvents = !stickWaits;
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern int GamePageWasHidden();   // Plugins/WebGL/GamePageHidden.jslib
    private static bool PageWasHidden() { return GamePageWasHidden() != 0; }
#else
    private static bool PageWasHidden() { return false; }
#endif

    // The first frame after coming back plays up to a third of a second of match at once, before Update: too late to ask only there.
    private void FixedUpdate()
    {
        LookAtThePage();
    }

    private void LookAtThePage()
    {
        if (PageWasHidden() && SuperFastPongSettings.PauseWhenHiddenOn && !exiting)
            PauseByItself();
    }

    /// <summary>(2026-12-26 #AUTO-PAUSE1) The page was hidden (a call, another app or tab, a locked screen): the same as the pause
    /// key, but it never goes on. With the cheat panel open too: the menu waits under it, as when the panel is opened in a pause.</summary>
    private void PauseByItself()
    {
        if (paused && !counting)
            return;
        GameDiagnostics.Event("Pause", "The page was hidden", this);
        // The page may never hear that a finger or a key was let go while it was hidden: they count again when pressed again.
        TouchPaddles.LetGo();
        Input.ResetInputAxes();
        if (counting)
        {
            BackToMenu();
            return;
        }
        Open();
        Physics2D.simulationMode = SimulationMode2D.Script;   // the physics steps left in this frame do not move the match
    }

    private void Move(bool up)
    {
        Selectable from = selected != null ? selected.GetComponent<Selectable>() : null;
        Selectable to = from == null ? resumeButton : up ? from.FindSelectableOnUp() : from.FindSelectableOnDown();
        if (to != null)
            EventSystem.current.SetSelectedGameObject(to.gameObject);
    }

    /// <summary>The pause button of the fingers (its On Click): the same as the key, with its sound.</summary>
    public void Pause()
    {
        if (paused)
            return;
        Open();
        Play(SuperFastPongSettings.Current.pauseOpenSound);   // (2026-12-28 #PAUSE-SOUND2) it opened in silence
    }

    /// <summary>Stops the match and its sounds and shows the menu.</summary>
    private void Open()
    {
        paused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        pauseScreen.SetActive(true);
        ShowMenu(true);
        selected = resumeButton.gameObject;
        SelectQuietly(selected);
        GameDiagnostics.Event("Pause", "Paused", this);
    }

    /// <summary>RESUME and the pause key: the match goes on from where it was, after the countdown.</summary>
    public void Resume()
    {
        if (!paused || exiting || counting)
            return;
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
        countLeft = SuperFastPongSettings.ResumeCountdown;
        if (countLeft <= 0f || countdownText == null)
        {
            GoOn();
            return;
        }
        counting = true;
        ShowMenu(false);
        ShowCount();
    }

    /// <summary>The pause key during the countdown: the menu again. The next RESUME counts from the start.</summary>
    private void BackToMenu()
    {
        counting = false;
        ShowMenu(true);
        SelectQuietly(resumeButton.gameObject);
    }

    /// <summary>The menu's pieces, or the number of the countdown.</summary>
    private void ShowMenu(bool menu)
    {
        for (int i = 0; menuPieces != null && i < menuPieces.Length; i++)
            if (menuPieces[i] != null)
                menuPieces[i].SetActive(menu);
        if (countdownText != null)
            countdownText.gameObject.SetActive(!menu);
    }

    private void ShowCount()
    {
        int thousandths = Mathf.CeilToInt(countLeft * 1000f);
        countdownText.SetText("{0}.{1:000}", thousandths / 1000, thousandths % 1000);
    }

    private void GoOn()
    {
        counting = false;
        paused = false;
        pauseScreen.SetActive(false);
        StartTime();
        GameDiagnostics.Event("Pause", "Resumed", this);
    }

    /// <summary>EXIT: closes the game, once the click has been heard.</summary>
    public void Exit()
    {
        if (exiting)
            return;
        exiting = true;
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);   // a second Enter does nothing
        resumeButton.interactable = false;
        exitButton.interactable = false;
        GameDiagnostics.Event("Pause", "Exit", this);
        StartCoroutine(ExitAfterTheClick());
    }

    private IEnumerator ExitAfterTheClick()
    {
        // (2026-12-28 #MENU-BLINK1) The button already blinked while the click was heard.
        yield return new WaitForSecondsRealtime(clickSound != null ? Mathf.Max(0f, Mathf.Min(clickSound.length, LongestExitWait) - GameButtonPress.LastSeconds) : 0f);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_WEBGL
        SceneManager.LoadScene(0);
#else
        Application.Quit();
#endif
    }

    private static void StartTime()
    {
        Time.timeScale = SuperFastPongCheatPanel.CurrentSpeed;   // x1, or the speed picked in the cheat panel
        AudioListener.pause = false;
        Physics2D.simulationMode = SimulationMode2D.FixedUpdate;
    }

    private void SelectQuietly(GameObject button)
    {
        if (EventSystem.current == null)
            return;
        quiet = true;
        EventSystem.current.SetSelectedGameObject(button);
        quiet = false;
    }

    /// <summary>A button was selected: remembers it and plays the hover sound (PauseMenuButton calls it).</summary>
    public void ButtonSelected(GameObject button)
    {
        selected = button;
        if (!quiet && !exiting && !GameFingerHover.Quiet)   // (2026-12-28 #FINGER-HOVER1) a finger does not hover
            Play(hoverSound);
    }

    /// <summary>The click sound (PauseMenuButton calls it).</summary>
    public void PlayClick()
    {
        Play(clickSound);
        Play(clickSound);   // (2026-12-28 #MENU-CONFIRM1) twice at once: this short one alone is lost under the music
    }

    private void Play(AudioClip clip)
    {
        if (clip != null && menuAudio != null)
            menuAudio.PlayOneShot(clip, SuperFastPongSettings.MenuVolume);
    }
}
