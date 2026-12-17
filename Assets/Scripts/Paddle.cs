using UnityEngine;

/// <summary>
/// A player's paddle: moves up and down with its input axis (Vertical1 = W / S, Vertical2 = the up / down arrows,
/// in Project Settings > Input Manager). The walls (Limits) stop it.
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

    private void Awake()
    {
        paddleRigidbody = GetComponent<Rigidbody2D>();
        axisName = "Vertical" + Mathf.RoundToInt(playerIndex);
    }

    void Update()
    {
        if (SuperFastPongCheatPanel.IsAuto(Mathf.RoundToInt(playerIndex)))
        {
            paddleRigidbody.velocity = new Vector2(0, AutoVelocity());
            return;
        }
        float verticalMovement = Input.GetAxis(axisName);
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
        float target = ball.transform.position.y + ball.Velocity.y * step;   // where the ball will be after the next step
        float reach = AutoReach();
        if (reach > 0f)
            target = Mathf.Clamp(target, -reach, reach);
        return (target - paddleRigidbody.position.y) / step;
    }

    private float autoReach = -1f;

    /// <summary>How far up or down the paddle's centre can go before it touches a wall (Limits), measured once.
    /// 0 = no walls found (no clamp).</summary>
    private float AutoReach()
    {
        if (autoReach >= 0f)
            return autoReach;
        Collider2D own = GetComponent<Collider2D>();
        float inner = float.MaxValue;
        foreach (GameObject wall in GameObject.FindGameObjectsWithTag("Limit"))
        {
            Collider2D c = wall.GetComponent<Collider2D>();
            if (c != null)
                inner = Mathf.Min(inner, Mathf.Min(Mathf.Abs(c.bounds.min.y), Mathf.Abs(c.bounds.max.y)));
        }
        autoReach = own != null && inner < float.MaxValue ? Mathf.Max(0f, inner - own.bounds.extents.y - 0.01f) : 0f;
        return autoReach;
    }
}
