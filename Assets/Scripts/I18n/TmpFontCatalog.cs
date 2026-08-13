using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace Jumpalia2DVEA.I18n
{
    /// <summary>
    /// Lazily builds dynamic TMP font assets from Noto TTF sources.
    /// Only the script(s) needed for the active language are loaded — never eager-load CJK at startup.
    /// </summary>
    public static class TmpFontCatalog
    {
        const string NotoSansPath = "Fonts/Noto/NotoSans-Regular";
        const string NotoArmenianPath = "Fonts/Noto/NotoSansArmenian-Regular";
        const string NotoGeorgianPath = "Fonts/Noto/NotoSansGeorgian-Regular";
        const string NotoArabicPath = "Fonts/Noto/NotoSansArabic-Regular";
        const string NotoScPath = "Fonts/Noto/NotoSansSC-Regular";
        const string NotoJpPath = "Fonts/Noto/NotoSansJP-Regular";

        static TMP_FontAsset _primary;
        static TMP_FontAsset _armenian;
        static TMP_FontAsset _georgian;
        static TMP_FontAsset _arabic;
        static TMP_FontAsset _cjkSc;
        static TMP_FontAsset _cjkJp;
        static bool _primaryWiredToDefault;

        public static void ApplyForLanguage(LanguageInfo info)
        {
            EnsureForScript(info.Script);
        }

        public static void ApplyTo(TMP_Text tmp, LanguageInfo info)
        {
            if (tmp == null)
                return;

            var primary = EnsureForScript(info.Script);
            if (primary != null)
                tmp.font = primary;
            tmp.isRightToLeftText = info.Rtl;
        }

        /// <summary>
        /// Loads at most the fonts required for <paramref name="script"/> (plus shared Noto Sans for Latin/Cyrillic/Greek).
        /// </summary>
        public static TMP_FontAsset EnsureForScript(ScriptFamily script)
        {
            EnsurePrimary();

            switch (script)
            {
                case ScriptFamily.Armenian:
                    _armenian = LazyCreate(ref _armenian, NotoArmenianPath);
                    WireFallback(_primary, _armenian);
                    return _armenian != null ? _armenian : _primary;
                case ScriptFamily.Georgian:
                    _georgian = LazyCreate(ref _georgian, NotoGeorgianPath);
                    WireFallback(_primary, _georgian);
                    return _georgian != null ? _georgian : _primary;
                case ScriptFamily.Arabic:
                    _arabic = LazyCreate(ref _arabic, NotoArabicPath);
                    WireFallback(_primary, _arabic);
                    return _arabic != null ? _arabic : _primary;
                case ScriptFamily.CjkSimplified:
                    _cjkSc = LazyCreate(ref _cjkSc, NotoScPath);
                    WireFallback(_primary, _cjkSc);
                    return _cjkSc != null ? _cjkSc : _primary;
                case ScriptFamily.Japanese:
                    _cjkJp = LazyCreate(ref _cjkJp, NotoJpPath);
                    WireFallback(_primary, _cjkJp);
                    return _cjkJp != null ? _cjkJp : _primary;
                default:
                    return _primary;
            }
        }

        static void EnsurePrimary()
        {
            if (_primary != null)
                return;

            _primary = CreateDynamic(NotoSansPath);
            if (_primary == null)
                _primary = TMP_Settings.defaultFontAsset;

            if (!_primaryWiredToDefault &&
                _primary != null &&
                TMP_Settings.defaultFontAsset != null &&
                _primary != TMP_Settings.defaultFontAsset)
            {
                WireFallback(TMP_Settings.defaultFontAsset, _primary);
                _primaryWiredToDefault = true;
            }
        }

        static TMP_FontAsset LazyCreate(ref TMP_FontAsset slot, string resourcesPath)
        {
            if (slot != null)
                return slot;
            slot = CreateDynamic(resourcesPath);
            return slot;
        }

        static TMP_FontAsset CreateDynamic(string resourcesPath)
        {
            var font = Resources.Load<Font>(resourcesPath);
            if (font == null)
                return null;

            var asset = TMP_FontAsset.CreateFontAsset(
                font,
                90,
                9,
                GlyphRenderMode.SDFAA,
                1024,
                1024,
                AtlasPopulationMode.Dynamic);
            if (asset == null)
                return null;

            asset.name = font.name + " SDF Dynamic";
            return asset;
        }

        static void WireFallback(TMP_FontAsset root, TMP_FontAsset fallback)
        {
            if (root == null || fallback == null || fallback == root)
                return;
            if (root.fallbackFontAssetTable == null)
                root.fallbackFontAssetTable = new List<TMP_FontAsset>();
            if (!root.fallbackFontAssetTable.Contains(fallback))
                root.fallbackFontAssetTable.Add(fallback);
        }
    }
}
