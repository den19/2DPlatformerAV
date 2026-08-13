using Jumpalia2DVEA.I18n;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Platformer.UI
{
    /// <summary>
    /// Full-screen language picker. Hierarchy and tiles are authored in the MainMenu canvas;
    /// this component only shows/hides, refreshes labels/selection, and applies the chosen language.
    /// </summary>
    public sealed class LanguagePickerController : MonoBehaviour
    {
        [SerializeField] GameObject root;
        [SerializeField] TextMeshProUGUI titleLabel;
        [SerializeField] TextMeshProUGUI closeLabel;
        [SerializeField] Button closeButton;
        [SerializeField] LanguageTileMarker[] tiles;

        void Awake()
        {
            if (root != null)
                root.SetActive(false);

            if (tiles == null || tiles.Length == 0)
                tiles = GetComponentsInChildren<LanguageTileMarker>(true);

            for (int i = 0; i < tiles.Length; i++)
            {
                if (tiles[i] != null)
                    tiles[i].Bind(this);
            }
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

        public void Show()
        {
            RefreshLabels();
            RefreshSelection();
            if (root != null)
                root.SetActive(true);
        }

        public void Hide()
        {
            if (root != null)
                root.SetActive(false);
        }

        public void SelectLanguage(string code)
        {
            LocalizationService.Instance?.SetLanguage(code);
            RefreshSelection();
        }

        void OnLanguageChanged()
        {
            RefreshLabels();
            RefreshSelection();
        }

        void RefreshLabels()
        {
            var loc = LocalizationService.Instance;
            if (loc == null)
                return;
            if (titleLabel != null)
            {
                titleLabel.text = loc.Get("lang.picker.title");
                titleLabel.isRightToLeftText = loc.IsRtl;
                TmpFontCatalog.ApplyTo(titleLabel, loc.CurrentInfo);
            }

            if (closeLabel != null)
            {
                closeLabel.text = loc.Get("lang.picker.close");
                closeLabel.isRightToLeftText = loc.IsRtl;
                TmpFontCatalog.ApplyTo(closeLabel, loc.CurrentInfo);
            }
        }

        void RefreshSelection()
        {
            var current = LocalizationService.Instance != null
                ? LocalizationService.Instance.CurrentCode
                : LanguageCatalog.DefaultCode;

            if (tiles == null)
                return;

            for (int i = 0; i < tiles.Length; i++)
            {
                if (tiles[i] != null)
                    tiles[i].SetSelected(tiles[i].Code == current);
            }
        }
    }
}
