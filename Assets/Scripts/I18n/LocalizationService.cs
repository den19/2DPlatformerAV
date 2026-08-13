using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Jumpalia2DVEA.I18n
{
    /// <summary>
    /// Lightweight JSON string table loader. Missing keys fall back to Russian, then the key itself.
    /// Font assets are applied after the first frame so cold start does not load heavy Noto faces during splash.
    /// </summary>
    public sealed class LocalizationService : MonoBehaviour
    {
        public static LocalizationService Instance { get; private set; }

        public event Action Changed;

        public string CurrentCode { get; private set; } = LanguageCatalog.DefaultCode;
        public LanguageInfo CurrentInfo { get; private set; }
        public bool IsRtl => CurrentInfo.Rtl;
        public bool FontsReady => _fontsReady;

        Dictionary<string, string> _strings = new Dictionary<string, string>();
        Dictionary<string, string> _fallbackRu = new Dictionary<string, string>();
        bool _fontsReady;

        [Serializable]
        class StringTable
        {
            public Entry[] entries;
        }

        [Serializable]
        class Entry
        {
            public string key;
            public string value;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Bootstrap()
        {
            if (Instance != null)
                return;
            var go = new GameObject("LocalizationService");
            DontDestroyOnLoad(go);
            go.AddComponent<LocalizationService>();
        }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            _fallbackRu = LoadTable(LanguageCatalog.DefaultCode);
            // Strings only — defer font atlas creation past splash / first frame.
            SetLanguage(LanguageCatalog.ResolveStartupCode(), persist: false, applyFonts: false);
        }

        IEnumerator Start()
        {
            // Wait past splash + first layout so Android does not treat startup as low-memory.
            yield return null;
            yield return null;
            yield return null;
            _fontsReady = true;
            TmpFontCatalog.ApplyForLanguage(CurrentInfo);
            Changed?.Invoke();
        }

        public void SetLanguage(string code, bool persist = true)
        {
            SetLanguage(code, persist, applyFonts: true);
        }

        void SetLanguage(string code, bool persist, bool applyFonts)
        {
            if (!LanguageCatalog.TryGet(code, out var info))
                info = LanguageCatalog.All[0];

            CurrentCode = info.Code;
            CurrentInfo = info;
            _strings = LoadTable(CurrentCode);
            if (_strings.Count == 0 && CurrentCode != LanguageCatalog.DefaultCode)
                _strings = new Dictionary<string, string>(_fallbackRu);

            if (persist)
            {
                PlayerPrefs.SetString(LanguageCatalog.PrefsKey, CurrentCode);
                PlayerPrefs.Save();
            }

            if (applyFonts && _fontsReady)
                TmpFontCatalog.ApplyForLanguage(info);

            Changed?.Invoke();
        }

        public string Get(string key)
        {
            if (string.IsNullOrEmpty(key))
                return string.Empty;
            if (_strings != null && _strings.TryGetValue(key, out var v) && !string.IsNullOrEmpty(v))
                return v;
            if (_fallbackRu != null && _fallbackRu.TryGetValue(key, out var ru) && !string.IsNullOrEmpty(ru))
                return ru;
            return key;
        }

        static Dictionary<string, string> LoadTable(string code)
        {
            var map = new Dictionary<string, string>();
            var asset = Resources.Load<TextAsset>("I18n/" + code);
            if (asset == null)
                return map;

            try
            {
                var table = JsonUtility.FromJson<StringTable>(asset.text);
                if (table?.entries == null)
                    return map;
                for (int i = 0; i < table.entries.Length; i++)
                {
                    var e = table.entries[i];
                    if (e == null || string.IsNullOrEmpty(e.key))
                        continue;
                    map[e.key] = e.value ?? string.Empty;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"LocalizationService: failed to parse I18n/{code}: {ex.Message}");
            }

            return map;
        }
    }
}
