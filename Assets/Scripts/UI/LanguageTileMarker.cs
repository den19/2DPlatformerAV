using Jumpalia2DVEA.I18n;
using UnityEngine;
using UnityEngine.UI;

namespace Platformer.UI
{
    /// <summary>Static canvas language tile authored in the scene.</summary>
    public sealed class LanguageTileMarker : MonoBehaviour
    {
        [SerializeField] string code;
        [SerializeField] Image outline;
        [SerializeField] GameObject check;
        [SerializeField] Button button;

        LanguagePickerController _picker;

        public string Code => code;

        public void Bind(LanguagePickerController picker)
        {
            _picker = picker;
        }

        /// <summary>Wired as a persistent Button.onClick listener in the scene.</summary>
        public void OnClicked()
        {
            var picker = _picker != null
                ? _picker
                : GetComponentInParent<LanguagePickerController>(true);
            if (picker != null)
                picker.SelectLanguage(code);
            else
                LocalizationService.Instance?.SetLanguage(code);
        }

        public void SetSelected(bool selected)
        {
            if (outline != null)
                outline.enabled = selected;
            if (check != null)
                check.SetActive(selected);
        }
    }
}
