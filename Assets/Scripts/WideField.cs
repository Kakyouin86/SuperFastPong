using UnityEngine;

/// <summary>
/// (2026-12-25 #WIDE-FIELD1) The field reaches the sides of a screen wider than 16:9 (a phone held sideways, an ultrawide monitor).
/// Before, the drawing of the field ended at 16:9 with empty black at both sides. Now the walls, the paddles and the goals
/// go out to the edge. The ball is served as much faster to the sides as the field is wider, so a crossing takes the same time.
/// <para>On a 16:9 or narrower screen everything is as in the scene. The height, the paddles' size, the ball and the net never
/// change. Follows the screen live (a phone that turns, a window that changes size).</para>
/// <para>Settings > Screen > Screen Shape = Exact 16x9 turns it off (bars at the sides).</para>
/// </summary>
public class WideField : MonoBehaviour
{
    [Tooltip("The drawing of the field (its two walls and the net). Its walls (the Limits, children) grow with it.")]
    public SpriteRenderer field;
    [Tooltip("The left and the right paddle.")]
    public Rigidbody2D[] paddles;
    [Tooltip("The match: its goals (Score Coordinates) move with the field.")]
    public GameController game;
    [Tooltip("The part of the drawing, in the middle, that is not stretched, in pixels: the net and its glow.")]
    public int netPixels = 40;
    [Tooltip("The field never gets wider than this many times the 16:9 one. 2 = up to a 32:9 screen.")]
    [Range(1f, 3f)] public float maxStretch = 2f;

    /// <summary>How many times wider than on a 16:9 screen the field is now (1 = as in the scene).</summary>
    public static float Stretch { get; private set; }

    private Camera view;
    private Transform[] walls;
    private float[] wallWidths;
    private float[] paddleX;
    private float goalX;
    private float halfWidth;                         // of a 16:9 screen, world units
    private SpriteRenderer left, middle, right;      // the drawing in three parts, while it is wider
    private float unitsPerPixel;                     // of the drawing, across

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Stretch = 1f;
    }

    private void Awake()
    {
        Stretch = 1f;
        view = Camera.main;
        halfWidth = view.orthographicSize * GameScreenShape.TargetAspect;
        goalX = game.scoreCoordinates;
        paddleX = new float[paddles.Length];
        for (int i = 0; i < paddles.Length; i++)
            paddleX[i] = paddles[i].transform.position.x;
        Collider2D[] found = field.GetComponentsInChildren<Collider2D>();
        walls = new Transform[found.Length];
        wallWidths = new float[found.Length];
        for (int i = 0; i < found.Length; i++)
        {
            walls[i] = found[i].transform;
            wallWidths[i] = walls[i].localScale.x;
        }
        unitsPerPixel = field.transform.lossyScale.x / field.sprite.pixelsPerUnit;
        Fit();   // before the first ball is served (GameController.Start)
    }

    private void OnDestroy()
    {
        Stretch = 1f;
    }

    private void Update()
    {
        Fit();
    }

    private void Fit()
    {
        // (2026-12-26 #WIDE-FIELD2) Exact 16x9 is asked here too: the bars come at the end of the first frame, after the first serve,
        // so on a wide screen that first ball went out as fast as on the wide field.
        bool exact = SuperFastPongSettings.ScreenShape == GameScreenShape.Mode.Exact16x9;
        float stretch = exact ? 1f : Mathf.Clamp(view.aspect / GameScreenShape.TargetAspect, 1f, maxStretch);
        if (Mathf.Abs(stretch - Stretch) < 0.001f)
            return;
        Stretch = stretch;
        float extra = halfWidth * (stretch - 1f);

        game.scoreCoordinates = goalX + extra;
        for (int i = 0; i < walls.Length; i++)
        {
            Vector3 scale = walls[i].localScale;
            scale.x = wallWidths[i] * (goalX + extra) / goalX;   // to the goals, as in the scene
            walls[i].localScale = scale;
        }
        for (int i = 0; i < paddles.Length; i++)
        {
            Vector3 place = paddles[i].transform.position;
            place.x = paddleX[i] + Mathf.Sign(paddleX[i]) * extra;
            paddles[i].transform.position = place;
            paddles[i].position = place;
        }
        Draw(extra);
        GameDiagnostics.Event("Screen", "Field " + stretch.ToString("0.00") + " times as wide as on 16:9 (" + Screen.width + "x" + Screen.height + ")", this);
    }

    /// <summary>The drawing in three parts: the net as it is, and the walls at each side of it as long as it takes.</summary>
    private void Draw(float extra)
    {
        bool wider = extra > 0f;
        field.enabled = !wider;
        if (wider && left == null)
        {
            Rect whole = field.sprite.rect;
            float side = (whole.width - netPixels) * 0.5f;
            left = Part("Field Left", new Rect(whole.x, whole.y, side, whole.height));
            middle = Part("Field Net", new Rect(whole.x + side, whole.y, netPixels, whole.height));
            right = Part("Field Right", new Rect(whole.x + side + netPixels, whole.y, side, whole.height));
        }
        if (left == null)
            return;
        left.enabled = middle.enabled = right.enabled = wider;
        if (!wider)
            return;
        float net = netPixels * unitsPerPixel;
        float drawn = left.sprite.rect.width * unitsPerPixel;
        float needed = drawn + extra + unitsPerPixel;   // one pixel under the net, so no line shows between the parts
        float centre = (net + needed) * 0.5f - unitsPerPixel;
        Place(middle, 0f, 1f);
        Place(left, -centre, needed / drawn);
        Place(right, centre, needed / drawn);
    }

    private SpriteRenderer Part(string partName, Rect pixels)
    {
        SpriteRenderer part = new GameObject(partName).AddComponent<SpriteRenderer>();
        part.transform.SetParent(field.transform, false);
        part.sprite = Sprite.Create(field.sprite.texture, pixels, new Vector2(0.5f, 0.5f), field.sprite.pixelsPerUnit, 0, SpriteMeshType.FullRect);
        part.sharedMaterial = field.sharedMaterial;
        part.color = field.color;
        part.sortingLayerID = field.sortingLayerID;
        part.sortingOrder = field.sortingOrder;
        return part;
    }

    private void Place(SpriteRenderer part, float x, float width)
    {
        part.transform.localPosition = new Vector3(x / field.transform.lossyScale.x, 0f, 0f);
        part.transform.localScale = new Vector3(width, 1f, 1f);
    }
}
