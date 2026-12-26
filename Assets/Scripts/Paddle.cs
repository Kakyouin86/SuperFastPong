using UnityEngine;

/// <summary>
/// A player's paddle: moves up and down with its input axis (Vertical1 = W / S, Vertical2 = the up / down arrows,
/// in Project Settings > Input Manager). The walls (Limits) stop it.
/// (2026-12-25 #TOUCH1) On a phone or tablet a finger moves it (TouchPaddles). (#GAMEPAD1) A gamepad too (PongGamepads).
/// (2026-12-17 #PONG-CHEATS1) The cheat panel's "Auto P1 / Auto P2" makes it follow the ball by itself.
/// </summary>
public class Paddle : MonoBehaviour
{
    [Tooltip("Top speed of the paddle, in world units per second.")]
    public float speed = 8f;
    [Tooltip("1 = the left player (input axis Vertical1, W / S), 2 = the right player (Vertical2, the arrows). "
        + "Only the whole numbers 1 and 2 have an axis.")]
    public float playerIndex = 1;

    private Rigidbody2D paddleRigidbody;
    private string axisName;
    private GameController game;
    private bool oldEase;   // what is left of a key from before the pause

    private void Awake()
    {
        paddleRigidbody = GetComponent<Rigidbody2D>();
        axisName = "Vertical" + Mathf.RoundToInt(playerIndex);
    }

    void Update()
    {
        // (2026-12-24 #PONG-SMOOTH1) Drawn in between the physics steps too, as the ball (Smooth Motion). Live in Play.
        RigidbodyInterpolation2D smooth = SuperFastPongSettings.SmoothMotionOn ? RigidbodyInterpolation2D.Interpolate : RigidbodyInterpolation2D.None;
        if (paddleRigidbody.interpolation != smooth)
            paddleRigidbody.interpolation = smooth;
        if (SuperFastPongCheatPanel.IsAuto(Mathf.RoundToInt(playerIndex)))
        {
            paddleRigidbody.velocity = new Vector2(0, AutoVelocity());
            return;
        }
        // (2026-12-24 #CHEAT-INPUT1) The keys are not for the game while the cheat panel has them: the paddle stands still.
        // (2026-12-25 #TOUCH1) A finger in this player's half of the screen: the paddle goes to its height, never faster than with the keys.
        float height;
        if (!SuperFastPongCheatPanel.BlocksGameInput && TouchPaddles.TryGetHeight(Mathf.RoundToInt(playerIndex), out height))
        {
            // (2026-12-26 #TOUCH2) The physics repeats this velocity until the next frame: on a slow frame (a phone saving battery draws
            // 30 a second) that is two steps or more, and the paddle went past the finger and shook. So it aims at the whole frame.
            float share = Mathf.Min(1f, Time.fixedDeltaTime / Mathf.Max(Time.deltaTime, 0.0001f));
            paddleRigidbody.velocity = new Vector2(0, Mathf.Clamp(VelocityTo(height) * share, -speed, speed));
            return;
        }
        // (2026-12-26 #PONG-PAUSE2) Unity eases a key in and out, and that stands still while the match is stopped: a key let go in
        // the pause still counted as held after it, and the paddle slid by itself. (#CHEAT-CLOSE3) The same with the cheat panel.
        float key = Input.GetAxisRaw(axisName), eased = Input.GetAxis(axisName);
        if (PauseMenu.IsPaused || SuperFastPongCheatPanel.BlocksGameInput)
            oldEase = true;
        else if (key != 0f || eased == 0f)
            oldEase = false;
        float verticalMovement = SuperFastPongCheatPanel.BlocksGameInput || (oldEase && key == 0f) ? 0f : eased;
        // (2026-12-25 #GAMEPAD1) The gamepad, when it is pushed.
        float push = SuperFastPongCheatPanel.BlocksGameInput ? 0f : PongGamepads.Vertical(Mathf.RoundToInt(playerIndex));
        if (push != 0f)
            verticalMovement = push;
        paddleRigidbody.velocity = new Vector2(0, verticalMovement * speed);
    }

    /// <summary>Cheat "Auto": the paddle plays perfectly, at whatever speed it takes to be level with the ball after the
    /// next physics step (not limited by Speed), so a rally can go on until the ball is very fast: the test for the Fast
    /// Ball Guard. It aims inside the walls only, so it never slams into them.</summary>
    private float AutoVelocity()
    {
        if (game == null)
            game = FindObjectOfType<GameController>();
        Ball ball = game != null ? game.CurrentBall : null;
        if (ball == null)
            return 0f;
        float step = Mathf.Max(Time.fixedDeltaTime, 0.0001f);
        return VelocityTo(ball.transform.position.y + ball.Velocity.y * step);   // where the ball will be after the next step
    }

    /// <summary>The velocity that takes the paddle to a height in one physics step, inside the walls.</summary>
    private float VelocityTo(float height)
    {
        float reach = Reach();
        if (reach > 0f)
            height = Mathf.Clamp(height, -reach, reach);
        return (height - paddleRigidbody.position.y) / Mathf.Max(Time.fixedDeltaTime, 0.0001f);
    }

    /// <summary>The paddle's body.</summary>
    public Rigidbody2D Body { get { return paddleRigidbody; } }

    /// <summary>(2026-12-24 #PONG-FASTBALL2) How the paddle really moves in the coming physics step: a wall stops it, also with
    /// the key still held. The Fast Ball Guard asks this: with the velocity alone it took a paddle held against a wall for
    /// a moving one, and a fast ball went through its free end.</summary>
    public Vector2 VelocityInStep(float step)
    {
        Vector2 velocity = paddleRigidbody.velocity;
        float reach = Reach();
        if (reach <= 0f || step <= 0f)
            return velocity;
        float y = paddleRigidbody.position.y;
        float up = Mathf.Max(0f, reach - y) / step, down = Mathf.Max(0f, reach + y) / step;
        return new Vector2(velocity.x, Mathf.Clamp(velocity.y, -down, up));
    }

    private float reachFound = -1f;

    /// <summary>How far up or down the paddle's centre can go before it touches a wall (Limits), measured once.
    /// 0 = no walls found (no clamp).</summary>
    private float Reach()
    {
        if (reachFound >= 0f)
            return reachFound;
        Collider2D own = GetComponent<Collider2D>();
        float inner = float.MaxValue;
        foreach (GameObject wall in GameObject.FindGameObjectsWithTag("Limit"))
        {
            Collider2D c = wall.GetComponent<Collider2D>();
            if (c != null)
                inner = Mathf.Min(inner, Mathf.Min(Mathf.Abs(c.bounds.min.y), Mathf.Abs(c.bounds.max.y)));
        }
        reachFound = own != null && inner < float.MaxValue ? Mathf.Max(0f, inner - own.bounds.extents.y - 0.01f) : 0f;
        return reachFound;
    }
}
