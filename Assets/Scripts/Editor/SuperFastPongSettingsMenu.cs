using UnityEditor;
using UnityEngine;

/// <summary>(2026-12-16 #SOCIAL1) Tools > SUPER FAST Pong Settings: selects the settings asset, and makes it if it is missing.</summary>
static class SuperFastPongSettingsMenu
{
    [MenuItem("Tools/SUPER FAST Pong Settings", false, 60)]
    static void Select()
    {
        string path = "Assets/Resources/" + SuperFastPongSettings.ResourcesName + ".asset";
        SuperFastPongSettings asset = AssetDatabase.LoadAssetAtPath<SuperFastPongSettings>(path);
        if (asset == null)
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");
            asset = ScriptableObject.CreateInstance<SuperFastPongSettings>();
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
        }
        Selection.activeObject = asset;
        EditorGUIUtility.PingObject(asset);
    }
}
