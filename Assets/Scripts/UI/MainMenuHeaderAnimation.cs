using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Platformer.UI
{
    /// <summary>
    /// Animates serialized header widgets (rings / core / titles). Layout is authored in the scene.
    /// </summary>
    public class MainMenuHeaderAnimation : MonoBehaviour
    {
        [SerializeField] float ringSpeedA = 28f;
        [SerializeField] float ringSpeedB = -42f;
        [SerializeField] float pulseSpeed = 2.2f;

        [SerializeField] RectTransform ringA;
        [SerializeField] RectTransform ringB;
        [SerializeField] Image core;
        [SerializeField] TextMeshProUGUI title;
        [SerializeField] TextMeshProUGUI subtitle;

        Color _coreBase;
        float _t;

        void Awake()
        {
            if (core != null)
                _coreBase = core.color;
        }

        void Update()
        {
            _t += Time.unscaledDeltaTime;
            if (ringA != null)
                ringA.Rotate(0f, 0f, ringSpeedA * Time.unscaledDeltaTime);
            if (ringB != null)
                ringB.Rotate(0f, 0f, ringSpeedB * Time.unscaledDeltaTime);

            if (core != null)
            {
                float pulse = 0.75f + 0.25f * Mathf.Sin(_t * pulseSpeed);
                core.color = new Color(_coreBase.r, _coreBase.g, _coreBase.b, _coreBase.a * pulse);
                float scale = 0.92f + 0.08f * Mathf.Sin(_t * pulseSpeed * 1.3f);
                core.rectTransform.localScale = new Vector3(scale, scale, 1f);
            }

            if (title != null)
            {
                float glow = 0.85f + 0.15f * Mathf.Sin(_t * 1.7f);
                title.color = new Color(glow, glow, 1f, 1f);
            }

            if (subtitle != null)
            {
                float a = 0.55f + 0.35f * (0.5f + 0.5f * Mathf.Sin(_t * 3.1f));
                var c = subtitle.color;
                c.a = a;
                subtitle.color = c;
            }
        }
    }
}
