using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Jumpalia2DVEA.Editor
{
    /// <summary>
    /// Keeps MainMenu + Level1..Level7 in Editor Build Settings / shared scene list.
    /// Unity 6 Build Profiles with OverrideGlobalSceneList=0 use this list.
    /// </summary>
    public static class CampaignBuildSettings
    {
        const string MainMenuPath = "Assets/Scenes/MainMenu.unity";

        [InitializeOnLoadMethod]
        static void AutoSync()
        {
            EditorApplication.delayCall += SyncSilent;
        }

        [MenuItem("JAMPALIA2DVEA/Sync Campaign Build Settings")]
        public static void SyncFromMenu()
        {
            Sync(log: true);
            EditorUtility.DisplayDialog(
                "Campaign Build Settings",
                "MainMenu + Level1..Level7 synced into Build Settings / shared scene list.",
                "OK");
        }

        static void SyncSilent()
        {
            // Avoid fighting batchmode / first-import churn.
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;
            Sync(log: false);
        }

        public static void Sync(bool log)
        {
            var desired = new List<EditorBuildSettingsScene>();
            if (File.Exists(MainMenuPath))
                desired.Add(new EditorBuildSettingsScene(MainMenuPath, true));

            for (int i = 1; i <= 7; i++)
            {
                var path = $"Assets/Scenes/Level{i}.unity";
                if (File.Exists(path))
                    desired.Add(new EditorBuildSettingsScene(path, true));
            }

            if (desired.Count == 0)
                return;

            var desiredPaths = new HashSet<string>();
            foreach (var s in desired)
                desiredPaths.Add(s.path);

            // Keep any extra scenes the user added (e.g. SampleScene) after campaign entries.
            if (EditorBuildSettings.scenes != null)
            {
                foreach (var existing in EditorBuildSettings.scenes)
                {
                    if (existing == null || string.IsNullOrEmpty(existing.path))
                        continue;
                    if (desiredPaths.Contains(existing.path))
                        continue;
                    desired.Add(existing);
                }
            }

            if (ListsMatch(EditorBuildSettings.scenes, desired))
                return;

            EditorBuildSettings.scenes = desired.ToArray();
            if (log)
                Debug.Log($"CampaignBuildSettings: synced {desired.Count} scenes.");
        }

        static bool ListsMatch(EditorBuildSettingsScene[] current, List<EditorBuildSettingsScene> desired)
        {
            if (current == null || current.Length != desired.Count)
                return false;
            for (int i = 0; i < desired.Count; i++)
            {
                if (current[i] == null ||
                    current[i].path != desired[i].path ||
                    current[i].enabled != desired[i].enabled ||
                    current[i].guid != desired[i].guid)
                    return false;
            }
            return true;
        }
    }
}
