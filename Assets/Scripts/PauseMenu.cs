using System.Collections;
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
        bool show = !paused && !exiting && TouchPaddles.InUse;
        if (touchPauseButton.gameObject.activeSelf != show)
            touchPauseButton.gameObject.SetActive(show);
    }

    private void Awake()
    {
        instance = this;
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
        if (exiting || SuperFastPongCheatPanel.BlocksGameInput)
            return;
        if (Input.GetKeyDown(SuperFastPongSettings.PauseKey) || PongGamepads.PauseDown())   // (2026-12-25 #GAMEPAD1) Start
        {
            if (counting)
                BackToMenu();
            else if (paused)
                Resume();
            else
                Pause();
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
        if (!paused || EventSystem.current == null)
            return;

        if (EventSystem.current.currentSelectedGameObject == null)
            SelectQuietly(selected);   // a click on nothing takes the selection away

        // The project's Vertical axis has no keys (each player has their own), so the menu reads them here.
        int cross = PongGamepads.CrossPressed();   // (2026-12-25 #GAMEPAD1)
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) || cross > 0)
            Move(true);
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S) || cross < 0)
            Move(false);
    }

    private void Move(bool up)
    {
        Selectable from = selected != null ? selected.GetComponent<Selectable>() : null;
        Selectable to = from == null ? resumeButton : up ? from.FindSelectableOnUp() : from.FindSelectableOnDown();
        if (to != null)
            EventSystem.current.SetSelectedGameObject(to.gameObject);
    }

    /// <summary>Stops the match and its sounds and shows the menu.</summary>
    public void Pause()
    {
        if (paused)
            return;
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
        yield return new WaitForSecondsRealtime(clickSound != null ? Mathf.Min(clickSound.length, LongestExitWait) : 0f);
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
        if (!quiet && !exiting)
            Play(hoverSound);
    }

    /// <summary>The click sound (PauseMenuButton calls it).</summary>
    public void PlayClick()
    {
        Play(clickSound);
    }

    private void Play(AudioClip clip)
    {
        if (clip != null && menuAudio != null)
            menuAudio.PlayOneShot(clip, SuperFastPongSettings.MenuVolume);
    }
}
