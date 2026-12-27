using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// (2026-12-25 #TOUCH1) The paddles with a finger, for a phone or tablet that plays the web build. The left half of the screen is
/// player 1, the right half player 2: the paddle goes to the height of the finger, at its own speed (the same as with the keys).
/// Two fingers move both at once. A finger belongs to the half where it came down, also if it slides to the other one.
/// <para>With a mouse and keys nothing here does anything: a finger has to touch the screen first. Settings > Touch Controls
/// turns it off.</para>
/// </summary>
public static class TouchPaddles
{
    private static readonly Dictionary<int, int> owners = new Dictionary<int, int>();   // finger > player (1, 2; 0 = nobody: the pause button's, or let go)
    private static bool fingerSeen;
    private static int readFrame = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        owners.Clear();
        fingerSeen = false;
        readFrame = -1;
    }

    /// <summary>The game is played with fingers: it runs on a phone or tablet, or a finger has touched the screen.</summary>
    public static bool InUse
    {
        get
        {
            if (!SuperFastPongSettings.TouchControlsOn)
                return false;
            Read();
            return fingerSeen || Application.isMobilePlatform;
        }
    }

    /// <summary>The height (world units) the player's finger points at. False = no finger in that half: the keys move the paddle.</summary>
    public static bool TryGetHeight(int player, out float height)
    {
        height = 0f;
        if (!SuperFastPongSettings.TouchControlsOn)
            return false;
        Read();
        Camera view = Camera.main;
        if (view == null)
            return false;
        for (int i = 0; i < GameFingers.Count; i++)
        {
            Touch touch = GameFingers.Get(i);
            int owner;
            if (!owners.TryGetValue(touch.fingerId, out owner) || owner != player)
                continue;
            height = view.ScreenToWorldPoint(touch.position).y;
            return true;
        }
        return false;
    }

    /// <summary>(2026-12-26 #AUTO-PAUSE1) The fingers on the screen now move nothing until they touch it again.</summary>
    public static void LetGo()
    {
        Read();
        for (int i = 0; i < GameFingers.Count; i++)
            owners[GameFingers.Get(i).fingerId] = 0;
    }

    /// <summary>Once a frame: which player each finger on the screen belongs to.</summary>
    private static void Read()
    {
        if (readFrame == Time.frameCount)
            return;
        readFrame = Time.frameCount;
        if (GameFingers.Count == 0)
        {
            if (owners.Count > 0)
                owners.Clear();
            return;
        }
        fingerSeen = true;
        for (int i = 0; i < GameFingers.Count; i++)
        {
            Touch touch = GameFingers.Get(i);
            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                owners.Remove(touch.fingerId);
            else if (touch.phase == TouchPhase.Began || !owners.ContainsKey(touch.fingerId))
                owners[touch.fingerId] = PauseMenu.IsOnPauseButton(touch.position) ? 0 : touch.position.x < Screen.width * 0.5f ? 1 : 2;
        }
    }
}
