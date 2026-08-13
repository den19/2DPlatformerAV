using Jumpalia2DVEA.I18n;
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
    /// Title-screen logic: navigation, share, credits stub, and language picker.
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
        [SerializeField] LanguagePickerController languagePicker;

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

        void OnEnable()
        {
            if (LocalizationService.Instance != null)
                LocalizationService.Instance.Changed += OnLanguageChanged;
        }

        void OnDisable()
        {
            if (LocalizationService.Instance != null)
                LocalizationService.Instance.Changed -= OnLanguageChanged;
        }

        void OnLanguageChanged()
        {
            // LocalizedTmp components refresh themselves; keep stub closed language-safe.
        }

        public AudioSource MenuAudio => audioSource;
        public AudioClip ClickClip => clickClip != null ? clickClip : GetOrCreateClickClip();

        public void OnContinue()
        {
            var scene = PlayerPrefs.GetString(LastLevelKey, string.Empty);
            if (string.IsNullOrEmpty(scene) || !LevelProgression.IsCampaignLevel(scene))
                scene = string.IsNullOrEmpty(continueFallbackScene) ? DefaultLevel : continueFallbackScene;
            SceneManager.LoadScene(scene);
        }

        public void OnStart()
        {
            var scene = string.IsNullOrEmpty(startScene) ? DefaultLevel : startScene;
            PlayerPrefs.SetString(LastLevelKey, scene);
            PlayerPrefs.Save();
            SceneManager.LoadScene(scene);
        }

        public void OnOptions()
        {
            if (languagePicker != null)
            {
                HideStub();
                languagePicker.Show();
                return;
            }

            var loc = LocalizationService.Instance;
            ShowStub(
                loc != null ? loc.Get("options.title") : "OPTIONS",
                loc != null ? loc.Get("options.language") : "Language");
        }

        public void OnCredits()
        {
            var loc = LocalizationService.Instance;
            ShowStub(
                loc != null ? loc.Get("menu.credits") : "CREDITS",
                loc != null ? loc.Get("credits.body") : "JAMPALIA 2D VEA\ndensappstudio\nMade with Unity");
        }

        public void OnShare()
        {
            var loc = LocalizationService.Instance;
            string message = loc != null ? loc.Get("share.message") : "I'm playing JAMPALIA 2D VEA!";
            string shareTitle = loc != null ? loc.Get("menu.share") : "Share";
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
                    using (var chooser = intentClass.CallStatic<AndroidJavaObject>("createChooser", intent, shareTitle))
                    {
                        activity.Call("startActivity", chooser);
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("Share failed: " + e.Message);
                ShowStub(shareTitle, message);
            }
#else
            GUIUtility.systemCopyBuffer = message;
            string copied = loc != null
                ? string.Format(loc.Get("share.copied"), message)
                : "Message copied to clipboard:\n" + message;
            ShowStub(shareTitle, copied);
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
            if (languagePicker != null)
                languagePicker.Hide();
            if (stubTitle != null)
            {
                stubTitle.text = title;
                var loc = LocalizationService.Instance;
                if (loc != null)
                {
                    stubTitle.isRightToLeftText = loc.IsRtl;
                    TmpFontCatalog.ApplyTo(stubTitle, loc.CurrentInfo);
                }
            }

            if (stubBody != null)
            {
                stubBody.text = body;
                var loc = LocalizationService.Instance;
                if (loc != null)
                {
                    stubBody.isRightToLeftText = loc.IsRtl;
                    TmpFontCatalog.ApplyTo(stubBody, loc.CurrentInfo);
                }
            }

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
