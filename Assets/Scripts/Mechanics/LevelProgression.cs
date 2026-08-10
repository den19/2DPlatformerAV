using UnityEngine;

namespace Platformer.Mechanics
{
    /// <summary>
    /// Ordered accessible Italian-evening campaign levels (Level1..Level7).
    /// </summary>
    public static class LevelProgression
    {
        public static readonly string[] Levels =
        {
            "Level1",
            "Level2",
            "Level3",
            "Level4",
            "Level5",
            "Level6",
            "Level7",
        };

        public static string NextAfter(string currentScene)
        {
            if (string.IsNullOrEmpty(currentScene))
                return Levels[0];

            for (int i = 0; i < Levels.Length; i++)
            {
                if (Levels[i] == currentScene)
                    return i + 1 < Levels.Length ? Levels[i + 1] : null;
            }

            return Levels[0];
        }

        public static bool IsCampaignLevel(string sceneName)
        {
            for (int i = 0; i < Levels.Length; i++)
            {
                if (Levels[i] == sceneName)
                    return true;
            }
            return false;
        }
    }
}
