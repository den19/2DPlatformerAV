using Platformer.Mechanics;
using Platformer.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using Platformer.Core;

namespace Platformer.Gameplay
{
    /// <summary>
    /// Loads the next campaign level after a victory celebration delay.
    /// </summary>
    public class LoadNextLevel : Simulation.Event<LoadNextLevel>
    {
        public override void Execute()
        {
            var current = SceneManager.GetActiveScene().name;
            var next = LevelProgression.NextAfter(current);
            if (string.IsNullOrEmpty(next))
            {
                PlayerPrefs.SetString(MainMenuController.LastLevelKey, LevelProgression.Levels[0]);
                PlayerPrefs.Save();
                SceneManager.LoadScene(MainMenuController.SceneName);
                return;
            }

            PlayerPrefs.SetString(MainMenuController.LastLevelKey, next);
            PlayerPrefs.Save();
            SceneManager.LoadScene(next);
        }
    }
}
