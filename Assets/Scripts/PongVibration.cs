using UnityEngine;
#if (UNITY_WEBGL && !UNITY_EDITOR) || UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
using System.Runtime.InteropServices;
#endif

/// <summary>
/// (2026-12-25 #VIBRATE1) A tick when the ball hits a paddle and a longer one for a goal, on what each player plays with: their
/// gamepad, or the phone when it is played with fingers. With the keys nothing vibrates. The walls do not either.
/// <para>Settings > Vibration chooses which devices may and how strong. The gamepads need Windows (Xbox and compatible) or a browser
/// that lets a page vibrate them. An iPhone does not let a web page vibrate it.</para>
/// </summary>
public class PongVibration : MonoBehaviour
{
    // Strength 0-1, seconds.
    private static readonly Vector2 PaddleHit = new Vector2(0.4f, 0.07f);
    private static readonly Vector2 Goal = new Vector2(0.9f, 0.3f);

    /// <summary>The ball hit this player's paddle.</summary>
    public static void Hit(int player)
    {
        int pad = PongGamepads.PadOf(player);
        if (pad >= 0)
            Gamepad(pad, PaddleHit);
        else if (TouchPaddles.InUse)
            Phone(PaddleHit);
    }

    /// <summary>A goal: everybody feels it.</summary>
    public static void GoalScored()
    {
        int first = PongGamepads.PadOf(1), second = PongGamepads.PadOf(2);
        if (first >= 0)
            Gamepad(first, Goal);
        if (second >= 0 && second != first)
            Gamepad(second, Goal);
        if (first < 0 && second < 0 && TouchPaddles.InUse)
            Phone(Goal);
    }

    private static float Strength { get { return SuperFastPongSettings.VibrationStrength; } }

    private static void Gamepad(int pad, Vector2 pulse)
    {
        if (SuperFastPongSettings.GamepadVibrationOn && Strength > 0f)
            Shake(pad, Mathf.Clamp01(pulse.x * Strength), pulse.y);
    }

    private static void Phone(Vector2 pulse)
    {
        // A phone has no strength: a weaker one is shorter.
        if (SuperFastPongSettings.PhoneVibrationOn && Strength > 0f)
            ShakePhone(Mathf.Clamp(Mathf.RoundToInt(pulse.y * 1000f * pulse.x * Strength), 12, 500));
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void GameVibrationPhone(int milliseconds);
    [DllImport("__Internal")] private static extern void GameVibrationPad(int pad, float strong, float weak, int milliseconds);

    private static void Shake(int pad, float strength, float seconds)
    {
        GameVibrationPad(pad, strength, strength, Mathf.RoundToInt(seconds * 1000f));
    }

    private static void ShakePhone(int milliseconds) { GameVibrationPhone(milliseconds); }
#elif UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
    // Unity's old input has no vibration: Windows itself does it. It does not stop alone, so a hidden object counts the time.
    [StructLayout(LayoutKind.Sequential)]
    private struct Motors { public ushort strong, weak; }

    [DllImport("xinput1_4.dll")] private static extern int XInputSetState(int index, ref Motors motors);
    [DllImport("xinput1_4.dll")] private static extern int XInputGetCapabilities(int index, int flags, byte[] capabilities);

    private const int Ports = 4;
    private static PongVibration clock;
    private static bool missing;   // a Windows without that library
    private readonly float[] until = new float[Ports];

    private static void Shake(int pad, float strength, float seconds)
    {
        if (missing)
            return;
        try
        {
            int port = PortOf(pad);
            if (port < 0)
                return;
            if (clock == null)
            {
                var holder = new GameObject("Vibration Clock") { hideFlags = HideFlags.HideInHierarchy };
                DontDestroyOnLoad(holder);
                clock = holder.AddComponent<PongVibration>();
            }
            Set(port, strength);
            clock.until[port] = Time.unscaledTime + seconds;
        }
        catch (System.Exception e)
        {
            missing = true;
            Debug.LogWarning("[Vibration] This Windows cannot vibrate a gamepad: " + e.Message);
        }
    }

    /// <summary>The nth connected gamepad, as Windows numbers them.</summary>
    private static int PortOf(int pad)
    {
        var capabilities = new byte[20];
        for (int port = 0; port < Ports; port++)
            if (XInputGetCapabilities(port, 0, capabilities) == 0 && pad-- == 0)
                return port;
        return -1;
    }

    private static void Set(int port, float strength)
    {
        var motors = new Motors { strong = (ushort)(strength * 65535f), weak = (ushort)(strength * 65535f) };
        XInputSetState(port, ref motors);
    }

    private void Update()
    {
        for (int port = 0; port < Ports; port++)
            if (until[port] > 0f && Time.unscaledTime >= until[port])
                StopPort(port);
    }

    private void OnDestroy()   // closing the game, or leaving Play, in the middle of one
    {
        for (int port = 0; port < Ports; port++)
            if (until[port] > 0f)
                StopPort(port);
    }

    private void StopPort(int port)
    {
        until[port] = 0f;
        Set(port, 0f);
    }

    private static void ShakePhone(int milliseconds) { }
#else
    private static void Shake(int pad, float strength, float seconds) { }

    private static void ShakePhone(int milliseconds) { }
#endif
}
