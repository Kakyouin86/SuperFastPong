using UnityEngine;
using TMPro;

/// <summary>
/// The match: serves a ball at the centre, gives the point when the ball leaves the field on the left or the right,
/// shows the two scores and serves the next ball. There is no end: the match goes on until the game is closed.
/// (2026-12-17 #PONG-DIAG1) Every point is written to the log ([Diag] EVENT [Score]) with the ball's speed and bounces.
/// (2026-12-17 #PONG-CHEATS1) The cheat panel adds points, resets the score and serves again through the public methods.
/// (2026-12-17 #PONG-GOAL-SFX1) A goal plays the sound chosen in SuperFastPongSettings > Goal Sound (cheat points do not).
/// </summary>
public class GameController : MonoBehaviour
{
	[Tooltip("The ball prefab served at the centre after every point (Assets/Prefab/Ball).")]
	public GameObject ballPrefab;
	[Tooltip("The left player's score (Canvas > Score 1).")]
	public TextMeshProUGUI score1Text;
	[Tooltip("The right player's score (Canvas > Score 2).")]
	public TextMeshProUGUI score2Text;
	[Tooltip("How far from the centre (world units, left or right) the ball has to go for the point to count. "
		+ "Past the right edge = a point for the left player, past the left edge = a point for the right player.")]
	public float scoreCoordinates = 6;

	[Header("Goal sound (#PONG-GOAL-SFX1)")]
	[Tooltip("The AudioSource that plays the goal sound (on this object, 2D). Empty = no goal sound.")]
	public AudioSource goalAudio;
	[Tooltip("Played when Settings > Goal Sound = Soft Chime (Assets/Sounds/Goal - Soft Chime).")]
	public AudioClip goalSoftChime;
	[Tooltip("Played when Settings > Goal Sound = Marimba Up (Assets/Sounds/Goal - Marimba Up).")]
	public AudioClip goalMarimbaUp;
	[Tooltip("Played when Settings > Goal Sound = Coin (Assets/Sounds/Goal - Coin).")]
	public AudioClip goalCoin;
	[Tooltip("Played when Settings > Goal Sound = Warm Pluck (Assets/Sounds/Goal - Warm Pluck).")]
	public AudioClip goalWarmPluck;

	private Ball currentBall;
	private int score1 = 0;
	private int score2 = 0;

	/// <summary>The left player's points.</summary>
	public int Score1 { get { return score1; } }
	/// <summary>The right player's points.</summary>
	public int Score2 { get { return score2; } }
	/// <summary>The ball in play (null for a frame between two balls).</summary>
	public Ball CurrentBall { get { return currentBall; } }

	void Start()
	{
		SpawnBall();
	}

	void SpawnBall()
	{
		GameObject ballInstance = Instantiate(ballPrefab, transform);

		currentBall = ballInstance.GetComponent<Ball>();
		currentBall.transform.position = Vector3.zero;

		ShowScores();
	}

	void ShowScores()
	{
		score1Text.text = score1.ToString();
		score2Text.text = score2.ToString();
	}

	void Update()
	{
		if (currentBall != null)
		{
			if (currentBall.transform.position.x > scoreCoordinates)
				Point(1);
			else if (currentBall.transform.position.x < -scoreCoordinates)
				Point(2);
		}
	}

	/// <summary>A point for player 1 (left) or 2 (right): the ball is destroyed and a new one is served.</summary>
	void Point(int player)
	{
		if (player == 1) score1++; else score2++;
		GameDiagnostics.Event("Score", "Point for player " + player + ": " + score1 + " - " + score2
			+ " (ball at " + currentBall.Speed.ToString("0.0") + " u/s after " + currentBall.Bounces + " bounces)", this);
		PlayGoalSound();
		PongVibration.GoalScored();   // (2026-12-25 #VIBRATE1)
		Destroy(currentBall.gameObject);
		SpawnBall();
	}

	/// <summary>(#PONG-GOAL-SFX1) The goal sound that Settings > Goal Sound chooses; nothing when it is Off or not wired.</summary>
	private void PlayGoalSound()
	{
		AudioClip clip = null;
		switch (SuperFastPongSettings.GoalSound)
		{
			case SuperFastPongSettings.GoalSoundMode.SoftChime: clip = goalSoftChime; break;
			case SuperFastPongSettings.GoalSoundMode.MarimbaUp: clip = goalMarimbaUp; break;
			case SuperFastPongSettings.GoalSoundMode.Coin: clip = goalCoin; break;
			case SuperFastPongSettings.GoalSoundMode.WarmPluck: clip = goalWarmPluck; break;
		}
		if (clip == null || goalAudio == null)
			return;
		goalAudio.PlayOneShot(clip, SuperFastPongSettings.GoalVolume);
	}

	// ── Cheat panel (SuperFastPongCheatPanel) ─────────────────────────────────────────────────

	/// <summary>Cheat: one point for player 1 or 2. The ball in play goes on.</summary>
	public void CheatAddPoint(int player)
	{
		if (player == 1) score1++; else score2++;
		ShowScores();
	}

	/// <summary>Cheat: both scores back to 0. The ball in play goes on.</summary>
	public void CheatResetScore()
	{
		score1 = 0;
		score2 = 0;
		ShowScores();
	}

	/// <summary>Cheat: the ball in play is taken away and a new one is served at the centre, at the start speed. No point.</summary>
	public void CheatServeAgain()
	{
		if (currentBall != null)
			Destroy(currentBall.gameObject);
		SpawnBall();
	}
}
