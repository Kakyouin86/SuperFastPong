using UnityEngine;

/// <summary>
/// The ball. It starts in a random diagonal and speeds up on every bounce (Difficulty Multiplier): a wall flips its
/// vertical direction, a paddle its horizontal one. Its collider is a trigger, so the bounces are done here, not by
/// the physics. GameController spawns it, scores the point when it leaves the field and spawns the next one.
/// (2026-12-17 #PONG-FASTBALL1) Fast Ball Guard (SuperFastPongSettings): before every physics step the ball follows its
/// own path for that step and bounces on every wall or paddle it reaches in it, even two or more in one step (a corner).
/// Without it a fast ball (it moves further in one step than a paddle is wide from about 10 bounces on) went through
/// paddles and walls.
/// (2026-12-24 #PONG-SMOOTH1) Smooth Motion (SuperFastPongSettings): the physics moves the ball 50 times a second. Its picture
/// (the child object) is drawn in between, along the path of the step with its bounces, so it moves in every frame. Not
/// Unity's Interpolate: the guard places the ball again on a bounce, and that would draw it behind the paddle.
/// </summary>
public class Ball : MonoBehaviour
{
	[Tooltip("Every bounce multiplies the ball's speed by this (1.3 = 30% faster per bounce, on both axes). 1 = the speed never changes. "
		+ "The cheat panel's \"Speed-up: OFF\" counts it as 1.")]
	public float difficultyMultiplier = 1.3f;
	[Tooltip("Horizontal start speed (world units per second): a random value between Min and Max, to the left or right at random.")]
	public float minXSpeed = 0.8f;
	[Tooltip("Horizontal start speed: the top of the random range (see Min X Speed).")]
	public float maxXSpeed = 1.2f;
	[Tooltip("Vertical start speed (world units per second): a random value between Min and Max, up or down at random.")]
	public float minYSpeed = 0.8f;
	[Tooltip("Vertical start speed: the top of the random range (see Min Y Speed).")]
	public float maxYSpeed = 1.2f;

	// More bounces than this in one physics step (a ball crossing the whole field several times in 0.02 s) and the ball
	// stops where the last one left it for that step instead of going on without looking.
	private const int MaxHitsPerStep = 8;

	private Rigidbody2D ballRigidbody;
	private BoxCollider2D ballCollider;
	private AudioSource bounceSound;
	private int bounces;
	private Transform picture;                                        // the child with the sprite
	private Vector3 pictureHome;                                      // its place inside the ball
	private readonly Vector2[] pathPoints = new Vector2[MaxHitsPerStep + 2];   // this step: start, every bounce, end
	private readonly float[] pathTimes = new float[MaxHitsPerStep + 2];        // seconds since the step began
	private int pathCount;
	private ContactFilter2D solidOnly;
	private readonly RaycastHit2D[] sweepHits = new RaycastHit2D[8];

	/// <summary>Bounces since this ball was served (diagnostics: written with every point).</summary>
	public int Bounces { get { return bounces; } }

	/// <summary>The ball's velocity now, in world units per second.</summary>
	public Vector2 Velocity { get { return ballRigidbody != null ? ballRigidbody.velocity : Vector2.zero; } }

	/// <summary>The ball's speed now, in world units per second.</summary>
	public float Speed { get { return ballRigidbody != null ? ballRigidbody.velocity.magnitude : 0f; } }

	private void Awake()
	{
		ballRigidbody = GetComponent<Rigidbody2D>();
		ballCollider = GetComponent<BoxCollider2D>();
		bounceSound = GetComponent<AudioSource>();
		SpriteRenderer sprite = GetComponentInChildren<SpriteRenderer>();
		if (sprite != null && sprite.transform != transform)
		{
			picture = sprite.transform;
			pictureHome = picture.localPosition;
		}
		// Walls and paddles are solid colliders; triggers (this ball, a ball that was not destroyed yet) are skipped.
		solidOnly = new ContactFilter2D();
		solidOnly.NoFilter();
		solidOnly.useTriggers = false;
	}

	void Start()
	{
		// (2026-12-25 #WIDE-FIELD1) A wider field: as much faster to the sides, so the ball crosses it in the same time.
		ballRigidbody.velocity = new Vector2(Random.Range(minXSpeed, maxXSpeed) * WideField.Stretch * (Random.value > 0.5f ? 1 : -1), Random.Range(minYSpeed, maxYSpeed) * (Random.value > 0.5f ? 1 : -1));
		GameDiagnostics.Event("Ball", "Served: velocity (" + ballRigidbody.velocity.x.ToString("0.00") + ", " + ballRigidbody.velocity.y.ToString("0.00") + ")", this);
	}

	/// <summary>(#PONG-FASTBALL1) The ball's path for the coming physics step, followed by hand: every wall or paddle it
	/// reaches on the way bounces it (same bounce as the trigger's), and the ball is placed so that the physics step
	/// ends it exactly where that path ends. With no wall or paddle on the way nothing changes.</summary>
	private void FixedUpdate()
	{
		if (PauseMenu.IsPaused)   // (2026-12-26 #AUTO-PAUSE1) paused in the middle of a frame: its other steps do nothing
			return;
		Vector2 velocity = ballRigidbody.velocity;
		float step = Time.fixedDeltaTime;
		pathCount = 0;
		AddToPath(0f, ballRigidbody.position);
		if (!SuperFastPongSettings.FastBallGuardOn || ballCollider == null || velocity.sqrMagnitude <= 0f)
		{
			AddToPath(step, ballRigidbody.position + velocity * step);
			return;
		}

		float startSpeed = velocity.magnitude;
		Vector2 size = Vector2.Scale(ballCollider.size, (Vector2)transform.lossyScale);
		Vector2 centre = ballRigidbody.position + ballCollider.offset;
		float timeLeft = step;
		int hits = 0;
		string hitNames = "";

		float elapsed = 0f;   // time of this step already followed
		while (hits < MaxHitsPerStep && timeLeft > 0f)
		{
			// The first wall or paddle on the way: walls stand still, paddles move during the step (their own velocity),
			// so each paddle is looked for along the ball's path as seen from that paddle.
			float firstTime = float.MaxValue;
			Collider2D first = null;
			FindFirstHit(centre, velocity, Vector2.zero, timeLeft, "Limit", null, ref firstTime, ref first);
			Paddle[] paddles = Paddles();
			for (int i = 0; i < paddles.Length; i++)
			{
				if (paddles[i] == null) continue;
				Vector2 paddleVelocity = paddles[i].VelocityInStep(step);   // a wall stops it (#PONG-FASTBALL2)
				// The paddle has moved by paddleVelocity * elapsed since the step began: the same as the ball moved back.
				FindFirstHit(centre - paddleVelocity * elapsed, velocity, paddleVelocity, timeLeft, "Paddle", paddles[i].Body, ref firstTime, ref first);
			}
			if (first == null)
				break;

			centre += velocity * firstTime;
			timeLeft -= firstTime;
			elapsed += firstTime;
			velocity = Bounced(first, velocity);
			hits++;
			AddToPath(elapsed, centre - ballCollider.offset);
			hitNames += (hitNames.Length > 0 ? " + " : "") + first.name;
			VibratePaddle(first);
		}
		if (hits == 0)
		{
			AddToPath(step, ballRigidbody.position + velocity * step);
			return;
		}

		// Too many bounces in one step: the ball waits where the last one left it until the next step.
		Vector2 end = hits >= MaxHitsPerStep && timeLeft > 0f ? centre : centre + velocity * Mathf.Max(timeLeft, 0f);
		// The physics step moves the ball by velocity * step (no drag, no gravity): start it that much before the end.
		ballRigidbody.velocity = velocity;
		ballRigidbody.position = end - velocity * step - ballCollider.offset;
		AddToPath(step, end - ballCollider.offset);
		bounces += hits;
		if (bounceSound != null)
			bounceSound.Play();

		// Logged only when the trigger alone could have missed it: the ball moves further in one step than its own size,
		// or it bounced more than once in the step.
		float stepDistance = startSpeed * step;
		if (hits > 1 || stepDistance > Mathf.Min(size.x, size.y))
			GameDiagnostics.Event("Ball", "Fast Ball Guard: " + hits + " hit(s) in one step (" + hitNames + ") at " + startSpeed.ToString("0.0")
				+ " u/s (" + stepDistance.ToString("0.00") + " u per step, the ball is " + size.x.ToString("0.00") + " u)", this);
	}

	private void AddToPath(float time, Vector2 point)
	{
		pathTimes[pathCount] = time;
		pathPoints[pathCount] = point;
		pathCount++;
	}

	/// <summary>(#PONG-SMOOTH1) Draws the ball where it is on the path of the last physics step at this moment. Only the picture
	/// moves: the bounces, the score and the cheats go on reading the ball itself.</summary>
	private void LateUpdate()
	{
		if (picture == null)
			return;
		if (!SuperFastPongSettings.SmoothMotionOn || pathCount < 2)
		{
			picture.localPosition = pictureHome;
			return;
		}
		float now = Mathf.Clamp(Time.time - Time.fixedTime, 0f, pathTimes[pathCount - 1]);
		int i = 1;
		while (i < pathCount - 1 && pathTimes[i] < now)
			i++;
		float length = pathTimes[i] - pathTimes[i - 1];
		Vector2 here = length > 0f ? Vector2.Lerp(pathPoints[i - 1], pathPoints[i], (now - pathTimes[i - 1]) / length) : pathPoints[i];
		picture.position = new Vector3(here.x, here.y, transform.position.z) + pictureHome;
	}

	/// <summary>Casts the ball's box from <paramref name="origin"/> along its velocity relative to a body that moves with
	/// <paramref name="otherVelocity"/>, for <paramref name="timeLeft"/> seconds. The nearest hit on a collider with
	/// <paramref name="tag"/> (and of <paramref name="only"/> when given) that the ball moves towards, sooner than
	/// <paramref name="firstTime"/>, becomes the new first hit.</summary>
	private void FindFirstHit(Vector2 origin, Vector2 velocity, Vector2 otherVelocity, float timeLeft, string tag, Rigidbody2D only,
		ref float firstTime, ref Collider2D first)
	{
		Vector2 relative = velocity - otherVelocity;
		float speed = relative.magnitude;
		if (speed <= 0f)
			return;
		Vector2 size = Vector2.Scale(ballCollider.size, (Vector2)transform.lossyScale);
		int count = Physics2D.BoxCast(origin, size, 0f, relative / speed, solidOnly, sweepHits, speed * timeLeft);
		for (int i = 0; i < count; i++)
		{
			Collider2D other = sweepHits[i].collider;
			if (other == null || other == ballCollider || !other.CompareTag(tag))
				continue;
			if (only != null && other.attachedRigidbody != only)
				continue;
			if (!MovingTowards(other, origin, velocity))
				continue;
			float time = sweepHits[i].distance / speed;
			if (time < firstTime)
			{
				firstTime = time;
				first = other;
			}
		}
	}

	private Paddle[] paddleList;

	/// <summary>The paddles (objects tagged Paddle), found once per ball.</summary>
	private Paddle[] Paddles()
	{
		if (paddleList == null)
		{
			GameObject[] found = GameObject.FindGameObjectsWithTag("Paddle");
			paddleList = new Paddle[found.Length];
			for (int i = 0; i < found.Length; i++)
				paddleList[i] = found[i].GetComponent<Paddle>();
		}
		return paddleList;
	}

	void OnTriggerEnter2D(Collider2D otherCollider)
	{
		if (!IsBounceTarget(otherCollider))
			return;
		Vector2 velocity = ballRigidbody.velocity;
		// Only when the ball moves towards it, so the trigger and the guard never bounce the same hit twice.
		if (!MovingTowards(otherCollider, transform.position, velocity))
			return;
		ballRigidbody.velocity = Bounced(otherCollider, velocity);
		bounces++;
		if (bounceSound != null)
			bounceSound.Play();
		VibratePaddle(otherCollider);
	}

	/// <summary>(2026-12-25 #VIBRATE1) The player whose paddle was hit feels it. The walls: nobody.</summary>
	private static void VibratePaddle(Collider2D hit)
	{
		if (!hit.CompareTag("Paddle"))
			return;
		Paddle paddle = hit.GetComponentInParent<Paddle>();
		if (paddle != null)
			PongVibration.Hit(Mathf.RoundToInt(paddle.playerIndex));
	}

	private static bool IsBounceTarget(Collider2D other)
	{
		return other.CompareTag("Limit") || other.CompareTag("Paddle");
	}

	/// <summary>True when a ball at <paramref name="here"/> moving with <paramref name="velocity"/> goes towards
	/// <paramref name="other"/>: a wall above and the ball going up, a paddle on the left and the ball going left...</summary>
	private static bool MovingTowards(Collider2D other, Vector2 here, Vector2 velocity)
	{
		Vector3 there = other.transform.position;
		if (other.CompareTag("Limit"))
			return (there.y > here.y && velocity.y > 0f) || (there.y < here.y && velocity.y < 0f);
		return (there.x < here.x && velocity.x < 0f) || (there.x > here.x && velocity.x > 0f);
	}

	/// <summary>The bounce, as in v2.0: a wall flips the vertical speed, a paddle the horizontal one, and both axes are
	/// multiplied by Difficulty Multiplier. The sound plays on a bounce only (v2.0 also played it when the ball touched a
	/// paddle from behind, after a point).</summary>
	private Vector2 Bounced(Collider2D other, Vector2 velocity)
	{
		float k = SuperFastPongCheatPanel.SpeedUpOff ? 1f : difficultyMultiplier;
		if (other.CompareTag("Limit"))
			return new Vector2(velocity.x * k, -velocity.y * k);   // top or bottom wall
		return new Vector2(-velocity.x * k, velocity.y * k);       // left or right paddle
	}
}
