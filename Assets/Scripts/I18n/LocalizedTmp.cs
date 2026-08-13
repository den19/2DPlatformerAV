using TMPro;
using UnityEngine;

namespace Jumpalia2DVEA.I18n
{
    /// <summary>
    /// Binds a TMP label to a localization key and refreshes on language change.
    /// </summary>
    [RequireComponent(typeof(TextMeshProUGUI))]
    public sealed class LocalizedTmp : MonoBehaviour
    {
        [SerializeField] string key;
        [SerializeField] bool applyRtl = true;

        TextMeshProUGUI _tmp;

        public string Key
        {
            get => key;
            set
            {
                key = value;
                Refresh();
            }
        }

        void Awake()
        {
            _tmp = GetComponent<TextMeshProUGUI>();
        }

        void OnEnable()
        {
            if (_tmp == null)
                _tmp = GetComponent<TextMeshProUGUI>();
            if (LocalizationService.Instance != null)
                LocalizationService.Instance.Changed += Refresh;
            Refresh();
        }

        void OnDisable()
        {
            if (LocalizationService.Instance != null)
                LocalizationService.Instance.Changed -= Refresh;
        }

        public void Refresh()
        {
            if (_tmp == null)
                _tmp = GetComponent<TextMeshProUGUI>();
            if (_tmp == null)
                return;

            var loc = LocalizationService.Instance;
            if (loc == null)
                return;

            if (!string.IsNullOrEmpty(key))
                _tmp.text = loc.Get(key);

            if (applyRtl)
                _tmp.isRightToLeftText = loc.IsRtl;

            // Defer atlas creation until after the first frame (past Unity splash).
            if (loc.FontsReady)
                TmpFontCatalog.ApplyTo(_tmp, loc.CurrentInfo);
        }
    }
}
