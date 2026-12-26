using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// (2026-12-16 #VERSION-LABEL1) The game version, under the social icons. The text is written at start from
/// <see cref="Application.version"/> (Player Settings, Version), so a new version shows here with no scene edit. The text
/// typed in the scene is only what the Editor shows outside Play.
/// (2026-12-17 #PONG-HUD-CLEAN1) Shown or hidden as SuperFastPongSettings > Version Label says (Hidden by default: it
/// covered the bottom of the field). Checked every frame, so a change in the Inspector during Play shows at once. Only the
/// text component is switched off; the object stays, so the Editor still shows the layout.
/// </summary>
public class MenuVersionLabel : MonoBehaviour
{
    [Tooltip("Written before the version number: \"v\" shows \"v3.01\". Empty = the number alone.")]
    public string prefix = "v";

    private Text text;
    private TMP_Text tmp;

    private void Awake()
    {
        string version = prefix + Application.version;
        text = GetComponent<Text>();
        if (text != null) text.text = version;
        tmp = GetComponent<TMP_Text>();
        if (tmp != null) tmp.text = version;
        Apply();
    }

    private void LateUpdate() => Apply();

    private void Apply()
    {
        bool shown = SuperFastPongSettings.VersionLabelShown;
        if (text != null && text.enabled != shown) text.enabled = shown;
        if (tmp != null && tmp.enabled != shown) tmp.enabled = shown;
    }
}
