using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

/// <summary>
/// (2026-12-25 #GAMEPAD1) Gamepads: the first one moves the left paddle and the second one the right paddle, with the left stick or
/// the cross; Start pauses. With only one gamepad its right stick moves the right paddle, so two people can share it. The keys and
/// the fingers go on working at the same time. Settings > Gamepads turns it off.
/// <para>In a build and in the editor it reads the axes "Pad 1 Stick"... of Project Settings > Input Manager. A browser numbers the
/// buttons its own way, so on the web it asks the page (Plugins/WebGL/GameGamepads.jslib). The cross and the shared right stick
/// need an Xbox gamepad on Windows, or any gamepad the browser knows: other gamepads put other things on those axes.</para>
/// </summary>
public static class PongGamepads
{
    private const float DeadZone = 0.2f;
    private const float RememberSeconds = 20f;
    private const int MostSlots = 4;       // the gamepads the Input Manager has axes for

    private static readonly int[] slots = new int[2];      // the joystick number (1, 2...) of the first and second gamepad; 0 = none
    private static readonly bool[] xbox = new bool[2];
    private static readonly float[] lastUse = new float[2];
    private static readonly bool[] crossWas = new bool[2];
    private static float nextLook;
    private static int startFrame = -1;
    private static bool startHeld, startDown;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        nextLook = 0f;
        startFrame = -1;
        startHeld = startDown = false;
        for (int i = 0; i < 2; i++)
        {
            slots[i] = 0;
            xbox[i] = false;
            crossWas[i] = false;
            lastUse[i] = float.NegativeInfinity;
        }
    }

    /// <summary>How the player's gamepad pushes the paddle: -1 (down) to 1 (up). 0 = it does not.</summary>
    public static float Vertical(int player)
    {
        if (!SuperFastPongSettings.GamepadsOn || player < 1 || player > 2)
            return 0f;
        LookForGamepads();
        bool shared = player == 2 && slots[1] == 0;
        int pad = shared ? 0 : player - 1;
        if (slots[pad] == 0)
            return 0f;
        float push = shared ? Read(pad, Part.Right) : Strongest(Read(pad, Part.Stick), Read(pad, Part.Cross));
        if (Mathf.Abs(push) < DeadZone)
            return 0f;
        lastUse[player - 1] = Time.unscaledTime;
        return Mathf.Clamp(push, -1f, 1f);
    }

    /// <summary>The gamepad this player moved a paddle with a moment ago: 0 the first, 1 the second, -1 none.</summary>
    public static int PadOf(int player)
    {
        if (player < 1 || player > 2 || Time.unscaledTime - lastUse[player - 1] > RememberSeconds)
            return -1;
        return player == 2 && slots[1] == 0 ? 0 : player - 1;
    }

    /// <summary>The cross of a gamepad went up (1) or down (-1) now: the pause menu. Its stick is read by the Event System.</summary>
    public static int CrossPressed()
    {
        if (!SuperFastPongSettings.GamepadsOn)
            return 0;
        LookForGamepads();
        int pressed = 0;
        for (int pad = 0; pad < 2; pad++)
        {
            float cross = slots[pad] == 0 ? 0f : Read(pad, Part.Cross);
            bool held = Mathf.Abs(cross) > 0.5f;
            if (held && !crossWas[pad])
                pressed = cross > 0f ? 1 : -1;
            crossWas[pad] = held;
        }
        return pressed;
    }

    /// <summary>Start (Options, Menu) of a gamepad went down in this frame.</summary>
    public static bool PauseDown()
    {
        if (!SuperFastPongSettings.GamepadsOn)
            return false;
        if (startFrame == Time.frameCount)
            return startDown;
        startFrame = Time.frameCount;
        LookForGamepads();
        bool held = false;
        for (int pad = 0; pad < 2; pad++)
            held |= slots[pad] != 0 && StartHeld(pad);
        startDown = held && !startHeld;
        startHeld = held;
        return startDown;
    }

    /// <summary>(2026-12-26 #GAMEPAD3) What is held now does not count as pressed: a match that opens with Start still down.</summary>
    public static void Forget()
    {
        PauseDown();
        CrossPressed();
        startDown = false;
    }

    private enum Part { Stick, Cross, Right }

    private static float Strongest(float a, float b)
    {
        return Mathf.Abs(a) >= Mathf.Abs(b) ? a : b;
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern int GameGamepadCount();
    [DllImport("__Internal")] private static extern float GameGamepadVertical(int pad, int part);
    [DllImport("__Internal")] private static extern int GameGamepadStart(int pad);

    private static void LookForGamepads()
    {
        if (Time.unscaledTime < nextLook)
            return;
        nextLook = Time.unscaledTime + 1f;
        int count = GameGamepadCount();
        slots[0] = count > 0 ? 1 : 0;
        slots[1] = count > 1 ? 2 : 0;
    }

    private static float Read(int pad, Part part) { return GameGamepadVertical(pad, (int)part); }

    private static bool StartHeld(int pad) { return GameGamepadStart(pad) != 0; }
#else
    private static readonly string[] Parts = { " Stick", " Cross", " Right" };
    private static readonly string[] axes = MakeAxes();   // made once: joining words every frame makes garbage

    private static string[] MakeAxes()
    {
        var names = new string[MostSlots * 3];
        for (int slot = 0; slot < MostSlots; slot++)
            for (int part = 0; part < 3; part++)
                names[slot * 3 + part] = "Pad " + (slot + 1) + Parts[part];
        return names;
    }

    private static void LookForGamepads()
    {
        if (Time.unscaledTime < nextLook)
            return;
        nextLook = Time.unscaledTime + 1f;   // the names make garbage: once a second
        slots[0] = slots[1] = 0;
        string[] names = Input.GetJoystickNames();   // one that was unplugged leaves its place with no name
        for (int i = 0, found = 0; i < names.Length && i < MostSlots && found < 2; i++)
        {
            if (string.IsNullOrEmpty(names[i]))
                continue;
            slots[found] = i + 1;
            // (2026-12-26 #GAMEPAD2) Gamepads of the Xbox kind from other makers have names such as "Controller (Gamepad F310)", with no
            // "Xbox" in them: their cross and right stick did nothing and Start was looked for on another button.
            xbox[found] = OnWindows && (names[i].StartsWith("Controller (", System.StringComparison.OrdinalIgnoreCase)
                || names[i].IndexOf("xbox", System.StringComparison.OrdinalIgnoreCase) >= 0
                || names[i].IndexOf("xinput", System.StringComparison.OrdinalIgnoreCase) >= 0);
            found++;
        }
    }

    private static bool OnWindows
    {
        get { return Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor; }
    }

    private static float Read(int pad, Part part)
    {
        return part != Part.Stick && !xbox[pad] ? 0f : Input.GetAxisRaw(axes[(slots[pad] - 1) * 3 + (int)part]);
    }

    private static bool StartHeld(int pad)
    {
        // Start is button 7 on an Xbox gamepad (Windows, Linux) and 9 on the others; 20 buttons per gamepad.
        bool seven = xbox[pad] || Application.platform == RuntimePlatform.LinuxPlayer;
        return Input.GetKey(KeyCode.Joystick1Button0 + (slots[pad] - 1) * 20 + (seven ? 7 : 9));
    }
#endif
}
