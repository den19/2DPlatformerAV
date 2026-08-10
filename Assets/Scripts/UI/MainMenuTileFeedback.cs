using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Platformer.UI
{
    /// <summary>
    /// Per-tile click punch + expanding ring VFX and UI click SFX.
    /// Audio/accent are authored on the component; ring template is optional scene UI.
    /// </summary>
    public class MainMenuTileFeedback : MonoBehaviour
    {
        [SerializeField] AudioSource audioSource;
        [SerializeField] AudioClip clickClip;
        [SerializeField] Color accent = Color.cyan;
        [SerializeField] Image ringTemplate;

        RectTransform _rt;
        bool _busy;

        void Awake()
        {
            _rt = transform as RectTransform;
            if (ringTemplate != null)
                ringTemplate.gameObject.SetActive(false);

            if (audioSource == null)
            {
                var menu = FindAnyObjectByType<MainMenuController>();
                if (menu != null)
                    audioSource = menu.MenuAudio;
            }

            if (clickClip == null)
            {
                var menu = FindAnyObjectByType<MainMenuController>();
                if (menu != null)
                    clickClip = menu.ClickClip;
            }
        }

        public void PlayClickFeedback()
        {
            if (audioSource != null && clickClip != null)
                audioSource.PlayOneShot(clickClip, 0.7f);

            if (!_busy && _rt != null)
                StartCoroutine(PunchAndRing());
        }

        IEnumerator PunchAndRing()
        {
            _busy = true;
            var ring = ActivateRing();
            float t = 0f;
            const float duration = 0.28f;
            var baseScale = Vector3.one;

            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float u = Mathf.Clamp01(t / duration);

                float punch = u < 0.35f
                    ? Mathf.Lerp(1f, 0.92f, u / 0.35f)
                    : Mathf.Lerp(0.92f, 1.04f, (u - 0.35f) / 0.35f);
                if (u > 0.7f)
                    punch = Mathf.Lerp(1.04f, 1f, (u - 0.7f) / 0.3f);
                _rt.localScale = baseScale * punch;

                if (ring != null)
                {
                    float s = Mathf.Lerp(0.85f, 1.45f, u);
                    ring.rectTransform.localScale = new Vector3(s, s, 1f);
                    var c = accent;
                    c.a = (1f - u) * 0.65f;
                    ring.color = c;
                }

                yield return null;
            }

            _rt.localScale = baseScale;
            if (ring != null)
                ring.gameObject.SetActive(false);
            _busy = false;
        }

        Image ActivateRing()
        {
            if (ringTemplate == null)
                return null;

            ringTemplate.gameObject.SetActive(true);
            ringTemplate.rectTransform.localScale = Vector3.one;
            var c = accent;
            c.a = 0.65f;
            ringTemplate.color = c;
            return ringTemplate;
        }
    }
}
