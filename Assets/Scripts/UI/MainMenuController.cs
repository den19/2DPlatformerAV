using Platformer.Mechanics;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Platformer.UI
{
    /// <summary>
    /// Title-screen stub logic. UI layout lives in the MainMenu scene hierarchy;
    /// this component only wires actions, version text, and stub overlays.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        public const string SceneName = "MainMenu";
        public const string LastLevelKey = "MainMenu.LastLevel";
        const string DefaultLevel = "Level1";

        [Header("UI")]
        [SerializeField] TextMeshProUGUI versionLabel;
        [SerializeField] GameObject stubOverlay;
        [SerializeField] TextMeshProUGUI stubTitle;
        [SerializeField] TextMeshProUGUI stubBody;

        [Header("Navigation")]
        [SerializeField] string startScene = DefaultLevel;
        [SerializeField] string continueFallbackScene = DefaultLevel;

        [Header("Audio")]
        [SerializeField] AudioSource audioSource;
        [SerializeField] AudioClip clickClip;

        static AudioClip _generatedClick;

        void Awake()
        {
            if (audioSource == null)
                audioSource = GetComponent<AudioSource>();
            if (audioSource != null)
            {
                audioSource.playOnAwake = false;
                audioSource.spatialBlend = 0f;
            }

            if (clickClip == null)
                clickClip = GetOrCreateClickClip();

            if (stubOverlay != null)
                stubOverlay.SetActive(false);

            if (versionLabel != null)
                versionLabel.text = $"v{Application.version}";
        }

        public AudioSource MenuAudio => audioSource;
        public AudioClip ClickClip => clickClip != null ? clickClip : GetOrCreateClickClip();

        /// <summary>
        /// Resume the campaign at the last saved level (set on victory / new Start).
        /// </summary>
        public void OnContinue()
        {
            var scene = PlayerPrefs.GetString(LastLevelKey, string.Empty);
            if (string.IsNullOrEmpty(scene) || !LevelProgression.IsCampaignLevel(scene))
                scene = string.IsNullOrEmpty(continueFallbackScene) ? DefaultLevel : continueFallbackScene;
            SceneManager.LoadScene(scene);
        }

        /// <summary>
        /// Start a new campaign from Level1 and reset saved progress.
        /// </summary>
        public void OnStart()
        {
            var scene = string.IsNullOrEmpty(startScene) ? DefaultLevel : startScene;
            PlayerPrefs.SetString(LastLevelKey, scene);
            PlayerPrefs.Save();
            SceneManager.LoadScene(scene);
        }

        public void OnOptions()
        {
            ShowStub("OPTIONS", "Options stub. Audio / controls settings will land here.");
        }

        public void OnCredits()
        {
            ShowStub("CREDITS", "2D Platformer AV\ndensappstudio\nMade with Unity");
        }

        public void OnShare()
        {
            const string message = "I'm playing 2D Platformer AV!";
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var intentClass = new AndroidJavaClass("android.content.Intent"))
                using (var intent = new AndroidJavaObject("android.content.Intent"))
                {
                    intent.Call<AndroidJavaObject>("setAction", intentClass.GetStatic<string>("ACTION_SEND"));
                    intent.Call<AndroidJavaObject>("setType", "text/plain");
                    intent.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_TEXT"), message);
                    using (var unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                    using (var activity = unity.GetStatic<AndroidJavaObject>("currentActivity"))
                    using (var chooser = intentClass.CallStatic<AndroidJavaObject>("createChooser", intent, "Share"))
                    {
                        activity.Call("startActivity", chooser);
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("Share failed: " + e.Message);
                ShowStub("SHARE", message);
            }
#else
            GUIUtility.systemCopyBuffer = message;
            ShowStub("SHARE", "Message copied to clipboard:\n" + message);
#endif
        }

        public void OnExit()
        {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void HideStub()
        {
            if (stubOverlay != null)
                stubOverlay.SetActive(false);
        }

        void ShowStub(string title, string body)
        {
            if (stubOverlay == null)
                return;
            if (stubTitle != null)
                stubTitle.text = title;
            if (stubBody != null)
                stubBody.text = body;
            stubOverlay.SetActive(true);
        }

        static AudioClip GetOrCreateClickClip()
        {
            if (_generatedClick != null)
                return _generatedClick;

            const int sampleRate = 44100;
            const float duration = 0.09f;
            int samples = Mathf.CeilToInt(sampleRate * duration);
            _generatedClick = AudioClip.Create("MainMenuClick", samples, 1, sampleRate, false);
            var data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)sampleRate;
                float env = Mathf.Pow(1f - t / duration, 2.2f);
                data[i] = env * (
                    0.38f * Mathf.Sin(2f * Mathf.PI * 920f * t) +
                    0.22f * Mathf.Sin(2f * Mathf.PI * 1380f * t) +
                    0.10f * Mathf.Sin(2f * Mathf.PI * 1840f * t));
            }

            _generatedClick.SetData(data, 0);
            return _generatedClick;
        }
    }
}
