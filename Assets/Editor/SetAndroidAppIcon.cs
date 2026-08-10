using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEngine;

/// <summary>
/// Applies the friendly peach-character app icon to Android Player Settings.
/// Runs once after scripts reload if icons are still empty; also available via menu.
/// </summary>
public static class SetAndroidAppIcon
{
    const string BackgroundPath = "Assets/Art/AppIcon/AppIconBackground.png";
    const string ForegroundPath = "Assets/Art/AppIcon/AppIconForeground.png";
    const string FullPath = "Assets/Art/AppIcon/AppIcon.png";
    const string AppliedKey = "2DPlatformerAV.AndroidAppIconApplied";

    [InitializeOnLoadMethod]
    static void AutoApplyOnce()
    {
        if (SessionState.GetBool(AppliedKey, false))
            return;

        EditorApplication.delayCall += () =>
        {
            if (SessionState.GetBool(AppliedKey, false))
                return;
            if (ApplyIcons(quiet: true))
                SessionState.SetBool(AppliedKey, true);
        };
    }

    [MenuItem("Tools/Apply Android App Icon")]
    static void ApplyFromMenu()
    {
        if (ApplyIcons(quiet: false))
            SessionState.SetBool(AppliedKey, true);
    }

    static bool ApplyIcons(bool quiet)
    {
        var background = AssetDatabase.LoadAssetAtPath<Texture2D>(BackgroundPath);
        var foreground = AssetDatabase.LoadAssetAtPath<Texture2D>(ForegroundPath);
        var full = AssetDatabase.LoadAssetAtPath<Texture2D>(FullPath);

        if (background == null || foreground == null || full == null)
        {
            if (!quiet)
                Debug.LogError("App icon textures not found under Assets/Art/AppIcon/.");
            return false;
        }

        var platform = NamedBuildTarget.Android;

        var adaptive = PlayerSettings.GetPlatformIcons(platform, AndroidPlatformIconKind.Adaptive);
        for (int i = 0; i < adaptive.Length; i++)
            adaptive[i].SetTextures(new[] { background, foreground });
        PlayerSettings.SetPlatformIcons(platform, AndroidPlatformIconKind.Adaptive, adaptive);

        var round = PlayerSettings.GetPlatformIcons(platform, AndroidPlatformIconKind.Round);
        for (int i = 0; i < round.Length; i++)
            round[i].SetTexture(full);
        PlayerSettings.SetPlatformIcons(platform, AndroidPlatformIconKind.Round, round);

        var legacy = PlayerSettings.GetPlatformIcons(platform, AndroidPlatformIconKind.Legacy);
        for (int i = 0; i < legacy.Length; i++)
            legacy[i].SetTexture(full);
        PlayerSettings.SetPlatformIcons(platform, AndroidPlatformIconKind.Legacy, legacy);

        // Default project icon (Editor / fallback).
        PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { full }, IconKind.Application);

        AssetDatabase.SaveAssets();

        if (!quiet)
            Debug.Log("Android app icon applied (Adaptive, Round, Legacy + default).");
        return true;
    }
}
