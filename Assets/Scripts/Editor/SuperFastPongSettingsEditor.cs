#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// (2026-12-17 #PONG-SETTINGS1) Inspector of SuperFastPongSettings (Assets/Resources/SuperFastPongSettings.asset), opened by
/// Tools ▸ SUPER FAST Pong Settings. Same as the other games' settings: every field with its header and tooltip
/// (DrawFields; "Restore Defaults" on top, drawn in the header by SettingsResetDefaultsHeader), then
/// "QA cheats (Play only)": every button of the cheat panel except Go to scene, same sections, order and labels, as
/// coloured rows. Each row calls SuperFastPongCheatPanel.Do / PickSpeed, the same code the panel's buttons call, so the
/// two can never drift. Repaints at ~10 Hz in Play only.
/// </summary>
[CustomEditor(typeof(SuperFastPongSettings))]
public class SuperFastPongSettingsEditor : Editor
{
    static readonly Color Jade = new Color(0.35f, 0.85f, 0.45f);
    static readonly Color Sky = new Color(0.30f, 0.75f, 0.98f);
    static readonly Color Ember = new Color(0.98f, 0.55f, 0.18f);
    static readonly Color Gold = new Color(0.98f, 0.82f, 0.25f);
    static readonly Color Violet = new Color(0.72f, 0.55f, 0.98f);
    static readonly Color On = new Color(0.25f, 0.95f, 0.40f);

    const float TitleWidth = 70f;

    public override void OnInspectorGUI()
    {
        // Live ON switches and "Last:" line in Play at ~10 Hz; nothing in Edit mode.
        InspectorLiveRepaint.Keep(this);

        DrawFields();

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("QA cheats (Play only)", EditorStyles.boldLabel);
        DrawCheats();
    }

    /// <summary>(2026-12-24 #SETTINGS-HIDE1) The default Inspector without the fields that do nothing right now: the key while
    /// the cheat panel is off, the volume while the goal sound is off, the row of icons while the icons are hidden. Hidden
    /// only: their values stay.</summary>
    void DrawFields()
    {
        var settings = (SuperFastPongSettings)target;
        serializedObject.UpdateIfRequiredOrScript();
        SerializedProperty field = serializedObject.GetIterator();
        for (bool enter = true; field.NextVisible(enter); enter = false)
        {
            if (field.name == nameof(SuperFastPongSettings.cheatPanelKey) && settings.cheatPanel == SuperFastPongSettings.OnOff.Off)
                continue;
            if (field.name == nameof(SuperFastPongSettings.goalVolume) && settings.goalSound == SuperFastPongSettings.GoalSoundMode.Off)
                continue;
            if (field.name == nameof(SuperFastPongSettings.socialIconRow) && settings.socialIcons == SuperFastPongSettings.SocialIconsMode.Hidden)
                continue;
            if (field.name == nameof(SuperFastPongSettings.vibrationStrength) && settings.vibration == SuperFastPongSettings.VibrationMode.Off)
                continue;
            using (new EditorGUI.DisabledScope(field.name == "m_Script"))
                EditorGUILayout.PropertyField(field, true);
        }
        serializedObject.ApplyModifiedProperties();
    }

    /// <summary>The cheat panel's sections in its order: Score, Ball, Paddles, Speed, Screen (Go to scene stays in the panel).</summary>
    static void DrawCheats()
    {
        bool ready = Application.isPlaying && SuperFastPongCheatPanel.Ready;
        string last = ready ? SuperFastPongCheatPanel.LastStatus : "";
        string note = "The same cheats as the cheat panel (the panel also has Go to scene).";
        if (!Application.isPlaying)
            note += "\nEnter Play, then use these.";
        else if (!ready)
            note += "\nCheat Panel is Off (now or when Play started): these need it On.";
        if (!string.IsNullOrEmpty(last))
            note += "\nLast: " + last;
        EditorGUILayout.HelpBox(note, ready ? MessageType.None : MessageType.Info);

        using (new EditorGUI.DisabledScope(!ready))
        {
            using (Row("Score", Jade))
            {
                Do(SuperFastPongCheatPanel.Cheat.PointP1, Jade);
                Do(SuperFastPongCheatPanel.Cheat.PointP2, Jade);
                Do(SuperFastPongCheatPanel.Cheat.ResetScore, Jade);
            }

            using (Row("Ball", Ember))
            {
                Do(SuperFastPongCheatPanel.Cheat.ServeAgain, Ember);
                Switch(SuperFastPongCheatPanel.Cheat.SpeedUp, Ember);
            }

            using (Row("Paddles", Violet))
            {
                Switch(SuperFastPongCheatPanel.Cheat.AutoP1, Violet);
                Switch(SuperFastPongCheatPanel.Cheat.AutoP2, Violet);
            }

            using (Row("Speed", Sky))
            {
                float[] speeds = SuperFastPongCheatPanel.SpeedChoices;
                for (int i = 0; i < speeds.Length; i++)
                {
                    bool on = ready && Mathf.Approximately(SuperFastPongCheatPanel.CurrentSpeed, speeds[i]);
                    if (Tinted(SuperFastPongCheatPanel.SpeedLabel(speeds[i]), on ? On : Sky, true, "Game speed " + SuperFastPongCheatPanel.SpeedLabel(speeds[i]) + "."))
                        SuperFastPongCheatPanel.PickSpeed(speeds[i]);
                }
            }

            using (Row("Screen", Gold))
                Switch(SuperFastPongCheatPanel.Cheat.HideUi, Gold);
        }
    }

    /// <summary>A coloured row: the section name in its colour on the left, the buttons after it.</summary>
    static EditorGUILayout.HorizontalScope Row(string title, Color color)
    {
        var scope = new EditorGUILayout.HorizontalScope();
        Color prev = GUI.contentColor;
        GUI.contentColor = color;
        EditorGUILayout.LabelField(title, GUILayout.Width(TitleWidth));
        GUI.contentColor = prev;
        return scope;
    }

    static GUIStyle s_narrow;

    static bool Tinted(string label, Color color, bool narrow, string tip)
    {
        if (narrow && s_narrow == null)
        {
            // Eight speed buttons on one row: 2 px side padding keeps "x0.25" readable (as in the panel).
            GUIStyle b = GUI.skin.button;
            s_narrow = new GUIStyle(b) { padding = new RectOffset(2, 2, b.padding.top, b.padding.bottom) };
        }
        Color was = GUI.backgroundColor;
        GUI.backgroundColor = color;
        // Equal parts per row whatever the text says.
        bool clicked = GUILayout.Button(new GUIContent(label, tip), narrow ? s_narrow : GUI.skin.button,
            GUILayout.Height(22), GUILayout.MinWidth(0f), GUILayout.MaxWidth(10000f));
        GUI.backgroundColor = was;
        return clicked;
    }

    static void Do(SuperFastPongCheatPanel.Cheat cheat, Color color)
    {
        using (new EditorGUI.DisabledScope(!SuperFastPongCheatPanel.CanDo(cheat)))
        {
            if (Tinted(SuperFastPongCheatPanel.Label(cheat), color, false, CheatTip(cheat)))
                SuperFastPongCheatPanel.Do(cheat);
        }
    }

    /// <summary>OFF = the row colour darkened, ON = bright green. The label is the panel's own (it says the state).</summary>
    static void Switch(SuperFastPongCheatPanel.Cheat cheat, Color color)
    {
        bool on = SuperFastPongCheatPanel.IsOn(cheat);
        using (new EditorGUI.DisabledScope(!SuperFastPongCheatPanel.CanDo(cheat)))
        {
            if (Tinted(SuperFastPongCheatPanel.Label(cheat), on ? On : Color.Lerp(color, Color.black, 0.45f), false, CheatTip(cheat)))
                SuperFastPongCheatPanel.Do(cheat);
        }
    }

    /// <summary>The tooltip of a QA cheats button: what it does, and that it is the panel's own button.</summary>
    static string CheatTip(SuperFastPongCheatPanel.Cheat cheat)
    {
        return SuperFastPongCheatPanel.Explain(cheat) + "\nThe cheat panel's \"" + SuperFastPongCheatPanel.Label(cheat)
            + "\" button: the same code, the same status message (Last:) and the same log. Play only.";
    }
}
#endif
