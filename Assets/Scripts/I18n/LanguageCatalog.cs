using System;
using UnityEngine;

namespace Jumpalia2DVEA.I18n
{
    public enum ScriptFamily
    {
        Latin,
        Cyrillic,
        Armenian,
        Georgian,
        Arabic,
        CjkSimplified,
        Japanese,
        Greek
    }

    [Serializable]
    public struct LanguageInfo
    {
        public string Code;
        public string Endonym;
        public ScriptFamily Script;
        public bool Rtl;
        public int PaletteIndex;
    }

    /// <summary>
    /// Ordered language list (priority = UI order). Russian is default.
    /// </summary>
    public static class LanguageCatalog
    {
        public const string DefaultCode = "ru";
        public const string PrefsKey = "Settings.Language";

        public static readonly LanguageInfo[] All =
        {
            new LanguageInfo { Code = "ru", Endonym = "Русский", Script = ScriptFamily.Cyrillic, Rtl = false, PaletteIndex = 0 },
            new LanguageInfo { Code = "en", Endonym = "English", Script = ScriptFamily.Latin, Rtl = false, PaletteIndex = 1 },
            new LanguageInfo { Code = "uz", Endonym = "Oʻzbekcha", Script = ScriptFamily.Latin, Rtl = false, PaletteIndex = 2 },
            new LanguageInfo { Code = "tt", Endonym = "Татарча", Script = ScriptFamily.Cyrillic, Rtl = false, PaletteIndex = 3 },
            new LanguageInfo { Code = "hy", Endonym = "Հայերեն", Script = ScriptFamily.Armenian, Rtl = false, PaletteIndex = 4 },
            new LanguageInfo { Code = "ka", Endonym = "ქართული", Script = ScriptFamily.Georgian, Rtl = false, PaletteIndex = 5 },
            new LanguageInfo { Code = "ce", Endonym = "Нохчийн", Script = ScriptFamily.Cyrillic, Rtl = false, PaletteIndex = 6 },
            new LanguageInfo { Code = "zh", Endonym = "中文", Script = ScriptFamily.CjkSimplified, Rtl = false, PaletteIndex = 7 },
            new LanguageInfo { Code = "vi", Endonym = "Tiếng Việt", Script = ScriptFamily.Latin, Rtl = false, PaletteIndex = 8 },
            new LanguageInfo { Code = "ja", Endonym = "日本語", Script = ScriptFamily.Japanese, Rtl = false, PaletteIndex = 9 },
            new LanguageInfo { Code = "es-MX", Endonym = "Español (México)", Script = ScriptFamily.Latin, Rtl = false, PaletteIndex = 10 },
            new LanguageInfo { Code = "pt", Endonym = "Português", Script = ScriptFamily.Latin, Rtl = false, PaletteIndex = 11 },
            new LanguageInfo { Code = "it", Endonym = "Italiano", Script = ScriptFamily.Latin, Rtl = false, PaletteIndex = 12 },
            new LanguageInfo { Code = "de", Endonym = "Deutsch", Script = ScriptFamily.Latin, Rtl = false, PaletteIndex = 13 },
            new LanguageInfo { Code = "fr", Endonym = "Français", Script = ScriptFamily.Latin, Rtl = false, PaletteIndex = 14 },
            new LanguageInfo { Code = "es", Endonym = "Español", Script = ScriptFamily.Latin, Rtl = false, PaletteIndex = 15 },
            new LanguageInfo { Code = "uk", Endonym = "Українська", Script = ScriptFamily.Cyrillic, Rtl = false, PaletteIndex = 16 },
            new LanguageInfo { Code = "be", Endonym = "Беларуская", Script = ScriptFamily.Cyrillic, Rtl = false, PaletteIndex = 17 },
            new LanguageInfo { Code = "el", Endonym = "Ελληνικά", Script = ScriptFamily.Greek, Rtl = false, PaletteIndex = 18 },
            new LanguageInfo { Code = "az", Endonym = "Azərbaycan", Script = ScriptFamily.Latin, Rtl = false, PaletteIndex = 19 },
            new LanguageInfo { Code = "tr", Endonym = "Türkçe", Script = ScriptFamily.Latin, Rtl = false, PaletteIndex = 20 },
            new LanguageInfo { Code = "xal", Endonym = "Хальмг", Script = ScriptFamily.Cyrillic, Rtl = false, PaletteIndex = 21 },
            new LanguageInfo { Code = "ady", Endonym = "Адыгэбзэ", Script = ScriptFamily.Cyrillic, Rtl = false, PaletteIndex = 22 },
            new LanguageInfo { Code = "ro", Endonym = "Română", Script = ScriptFamily.Latin, Rtl = false, PaletteIndex = 23 },
            new LanguageInfo { Code = "pl", Endonym = "Polski", Script = ScriptFamily.Latin, Rtl = false, PaletteIndex = 24 },
            new LanguageInfo { Code = "lt", Endonym = "Lietuvių", Script = ScriptFamily.Latin, Rtl = false, PaletteIndex = 25 },
            new LanguageInfo { Code = "et", Endonym = "Eesti", Script = ScriptFamily.Latin, Rtl = false, PaletteIndex = 26 },
            new LanguageInfo { Code = "lv", Endonym = "Latviešu", Script = ScriptFamily.Latin, Rtl = false, PaletteIndex = 27 },
            new LanguageInfo { Code = "cs", Endonym = "Čeština", Script = ScriptFamily.Latin, Rtl = false, PaletteIndex = 28 },
            new LanguageInfo { Code = "pt-BR", Endonym = "Português (Brasil)", Script = ScriptFamily.Latin, Rtl = false, PaletteIndex = 29 },
            new LanguageInfo { Code = "fa", Endonym = "فارسی", Script = ScriptFamily.Arabic, Rtl = true, PaletteIndex = 30 },
            new LanguageInfo { Code = "ar-EG", Endonym = "العربية (مصر)", Script = ScriptFamily.Arabic, Rtl = true, PaletteIndex = 31 },
            new LanguageInfo { Code = "av", Endonym = "Авар мацӏ", Script = ScriptFamily.Cyrillic, Rtl = false, PaletteIndex = 32 },
            new LanguageInfo { Code = "eo", Endonym = "Esperanto", Script = ScriptFamily.Latin, Rtl = false, PaletteIndex = 33 },
        };

        public static bool TryGet(string code, out LanguageInfo info)
        {
            if (!string.IsNullOrEmpty(code))
            {
                for (int i = 0; i < All.Length; i++)
                {
                    if (string.Equals(All[i].Code, code, StringComparison.OrdinalIgnoreCase))
                    {
                        info = All[i];
                        return true;
                    }
                }
            }

            info = default;
            return false;
        }

        public static string ResolveStartupCode()
        {
            var saved = PlayerPrefs.GetString(PrefsKey, string.Empty);
            if (TryGet(saved, out _))
                return saved;

            var sys = Application.systemLanguage;
            var mapped = MapSystemLanguage(sys);
            if (TryGet(mapped, out _))
                return mapped;

            return DefaultCode;
        }

        static string MapSystemLanguage(SystemLanguage lang)
        {
            switch (lang)
            {
                case SystemLanguage.Russian: return "ru";
                case SystemLanguage.English: return "en";
                case SystemLanguage.Chinese:
                case SystemLanguage.ChineseSimplified:
                case SystemLanguage.ChineseTraditional: return "zh";
                case SystemLanguage.Japanese: return "ja";
                case SystemLanguage.Vietnamese: return "vi";
                case SystemLanguage.Spanish: return "es";
                case SystemLanguage.Portuguese: return "pt";
                case SystemLanguage.Italian: return "it";
                case SystemLanguage.German: return "de";
                case SystemLanguage.French: return "fr";
                case SystemLanguage.Ukrainian: return "uk";
                case SystemLanguage.Belarusian: return "be";
                case SystemLanguage.Greek: return "el";
                case SystemLanguage.Turkish: return "tr";
                case SystemLanguage.Romanian: return "ro";
                case SystemLanguage.Polish: return "pl";
                case SystemLanguage.Lithuanian: return "lt";
                case SystemLanguage.Estonian: return "et";
                case SystemLanguage.Latvian: return "lv";
                case SystemLanguage.Czech: return "cs";
                case SystemLanguage.Arabic: return "ar-EG";
                default: return DefaultCode;
            }
        }
    }
}
