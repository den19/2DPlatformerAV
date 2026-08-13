using System.Collections;
using Jumpalia2DVEA.I18n;
using Platformer.Mechanics;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Platformer.UI
{
    /// <summary>
    /// Title card at the start of each campaign level. Built at runtime so Level1..Level7
    /// do not need scene edits. Holds for 3 seconds, then closes with a scale/fade.
    /// </summary>
    public sealed class LevelIntroOverlay : MonoBehaviour
    {
        const float HoldSeconds = 3f;
        const float OpenSeconds = 0.45f;
        const float CloseSeconds = 0.4f;
        const float SkipAfterSeconds = 0.35f;
        const int SortingOrder = 200;

        CanvasGroup _group;
        RectTransform _card;
        Image _dim;
        Image _timerFill;
        Image _accent;
        Image _core;
        TextMeshProUGUI _word;
        TextMeshProUGUI _number;
        TextMeshProUGUI _ready;
        PlayerController _player;
        bool _closing;
        float _elapsed;
        Color _accentBase;
        Color _coreBase;

        static Sprite _white;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoCreate()
        {
            SceneManager.sceneLoaded -= OnSceneLoadedAutoCreate;
            SceneManager.sceneLoaded += OnSceneLoadedAutoCreate;
            TryCreateForScene(SceneManager.GetActiveScene());
        }

        static void OnSceneLoadedAutoCreate(Scene scene, LoadSceneMode mode)
        {
            TryCreateForScene(scene);
        }

        static void TryCreateForScene(Scene scene)
        {
            if (!LevelProgression.IsCampaignLevel(scene.name))
                return;
            if (FindAnyObjectByType<LevelIntroOverlay>() != null)
                return;

            var go = new GameObject("LevelIntroOverlay");
            go.AddComponent<LevelIntroOverlay>();
        }

        void Awake()
        {
            var scene = SceneManager.GetActiveScene();
            if (!LevelProgression.IsCampaignLevel(scene.name))
            {
                Destroy(gameObject);
                return;
            }

            BuildUi(LevelProgression.NumberOf(scene.name));
        }

        void Start()
        {
            CapturePlayer();
            ApplyPlayerLock(true);
            RefreshCopy();
            if (LocalizationService.Instance != null)
                LocalizationService.Instance.Changed += RefreshCopy;
        }

        void OnDestroy()
        {
            if (LocalizationService.Instance != null)
                LocalizationService.Instance.Changed -= RefreshCopy;
            ApplyPlayerLock(false);
        }

        void CapturePlayer()
        {
            _player = GameController.Instance != null ? GameController.Instance.model.player : null;
        }

        void ApplyPlayerLock(bool locked)
        {
            if (_player == null)
                CapturePlayer();
            if (_player == null)
                return;

            if (locked)
            {
                _player.controlEnabled = false;
                _player.BecomeInvulnerable(HoldSeconds + CloseSeconds + 0.25f);
            }
            else if (_player.health != null && _player.health.IsAlive)
            {
                _player.controlEnabled = true;
            }
        }

        void RefreshCopy()
        {
            var loc = LocalizationService.Instance;
            var info = loc != null ? loc.CurrentInfo : default;
            bool rtl = loc != null && loc.IsRtl;

            if (_word != null)
            {
                _word.text = loc != null ? loc.Get("level.intro.word") : "LEVEL";
                _word.isRightToLeftText = rtl;
                if (loc != null && loc.FontsReady)
                    TmpFontCatalog.ApplyTo(_word, info);
            }

            if (_ready != null)
            {
                _ready.text = loc != null ? loc.Get("level.intro.ready") : "GET READY";
                _ready.isRightToLeftText = rtl;
                if (loc != null && loc.FontsReady)
                    TmpFontCatalog.ApplyTo(_ready, info);
            }
        }

        void Update()
        {
            _elapsed += Time.unscaledDeltaTime;

            float pulse = 0.5f + 0.5f * Mathf.Sin(_elapsed * 3.1f);
            if (_accent != null)
            {
                var c = _accentBase;
                c.a = 0.55f + 0.35f * pulse;
                _accent.color = c;
            }

            if (_core != null)
            {
                float s = 0.92f + 0.08f * Mathf.Sin(_elapsed * 2.4f);
                _core.rectTransform.localScale = new Vector3(s, s, 1f);
                var c = _coreBase;
                c.a = _coreBase.a * (0.7f + 0.3f * pulse);
                _core.color = c;
            }

            float holdT = Mathf.Clamp01(_elapsed / HoldSeconds);
            if (_timerFill != null)
                _timerFill.rectTransform.anchorMax = new Vector2(1f - holdT, 1f);

            if (_closing)
                return;

            if (_elapsed < OpenSeconds)
            {
                float u = EaseOutBack(_elapsed / OpenSeconds);
                ApplyOpen(u);
                return;
            }

            ApplyOpen(1f);

            if (_elapsed >= HoldSeconds)
                BeginClose();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_closing || _elapsed < SkipAfterSeconds)
                return;
            BeginClose();
        }

        void BeginClose()
        {
            if (_closing)
                return;
            _closing = true;
            StartCoroutine(CloseRoutine());
        }

        IEnumerator CloseRoutine()
        {
            float t = 0f;
            while (t < CloseSeconds)
            {
                t += Time.unscaledDeltaTime;
                float u = Mathf.Clamp01(t / CloseSeconds);
                float ease = u * u * u;
                if (_card != null)
                    _card.localScale = Vector3.one * Mathf.Lerp(1f, 0.82f, ease);
                if (_group != null)
                    _group.alpha = 1f - ease;
                if (_dim != null)
                {
                    var c = _dim.color;
                    c.a = Mathf.Lerp(0.72f, 0f, ease);
                    _dim.color = c;
                }

                yield return null;
            }

            Destroy(gameObject);
        }

        void ApplyOpen(float u)
        {
            if (_card != null)
                _card.localScale = Vector3.one * Mathf.LerpUnclamped(0.78f, 1f, u);
            if (_group != null)
                _group.alpha = Mathf.Clamp01(u);
            if (_dim != null)
            {
                var c = _dim.color;
                c.a = Mathf.Lerp(0f, 0.72f, Mathf.Clamp01(u));
                _dim.color = c;
            }
        }

        static float EaseOutBack(float t)
        {
            t = Mathf.Clamp01(t);
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
        }

        void BuildUi(int levelNumber)
        {
            EnsureWhiteSprite();

            var canvasGo = new GameObject("LevelIntroCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = SortingOrder;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            _group = canvasGo.AddComponent<CanvasGroup>();
            _group.alpha = 0f;
            _group.blocksRaycasts = true;
            _group.interactable = true;

            _dim = CreateImage("Dim", canvasGo.transform, new Color(0.02f, 0.02f, 0.05f, 0f), true);
            var relay = _dim.gameObject.AddComponent<ClickRelay>();
            relay.owner = this;
            var dimRt = _dim.rectTransform;
            dimRt.anchorMin = Vector2.zero;
            dimRt.anchorMax = Vector2.one;
            dimRt.offsetMin = Vector2.zero;
            dimRt.offsetMax = Vector2.zero;

            var cardGo = CreateImage("Card", canvasGo.transform, new Color(0.07f, 0.09f, 0.18f, 0.97f), false).gameObject;
            _card = cardGo.GetComponent<RectTransform>();
            _card.anchorMin = _card.anchorMax = _card.pivot = new Vector2(0.5f, 0.5f);
            _card.sizeDelta = new Vector2(760f, 360f);
            _card.localScale = Vector3.one * 0.78f;

            var inset = CreateImage("Inset", _card, new Color(0.04f, 0.05f, 0.12f, 0.92f), false);
            var irt = inset.rectTransform;
            irt.anchorMin = Vector2.zero;
            irt.anchorMax = Vector2.one;
            irt.offsetMin = new Vector2(10f, 10f);
            irt.offsetMax = new Vector2(-10f, -10f);

            _accentBase = new Color(0.33f, 0.80f, 0.95f, 0.85f);
            _accent = CreateImage("AccentBar", _card, _accentBase, false);
            var art = _accent.rectTransform;
            art.anchorMin = new Vector2(0.08f, 1f);
            art.anchorMax = new Vector2(0.92f, 1f);
            art.pivot = new Vector2(0.5f, 1f);
            art.anchoredPosition = new Vector2(0f, -22f);
            art.sizeDelta = new Vector2(0f, 6f);

            var accentB = CreateImage("AccentBarWarm", _card, new Color(0.98f, 0.45f, 0.32f, 0.7f), false);
            var brt = accentB.rectTransform;
            brt.anchorMin = new Vector2(0.28f, 0f);
            brt.anchorMax = new Vector2(0.72f, 0f);
            brt.pivot = new Vector2(0.5f, 0f);
            brt.anchoredPosition = new Vector2(0f, 22f);
            brt.sizeDelta = new Vector2(0f, 4f);

            _coreBase = new Color(0.55f, 0.85f, 1f, 0.9f);
            _core = CreateImage("Core", _card, _coreBase, false);
            var crt = _core.rectTransform;
            crt.anchorMin = crt.anchorMax = crt.pivot = new Vector2(0.5f, 1f);
            crt.anchoredPosition = new Vector2(0f, -48f);
            crt.sizeDelta = new Vector2(18f, 18f);

            var font = TMP_Settings.defaultFontAsset;
            _word = CreateTmp("Word", _card, font, "LEVEL", 28f, new Color(0.40f, 0.85f, 0.90f, 0.9f));
            var wrt = _word.rectTransform;
            wrt.anchorMin = wrt.anchorMax = wrt.pivot = new Vector2(0.5f, 0.5f);
            wrt.anchoredPosition = new Vector2(0f, 96f);
            wrt.sizeDelta = new Vector2(680f, 40f);
            _word.characterSpacing = 14f;

            _number = CreateTmp("Number", _card, font, levelNumber.ToString(), 148f, Color.white);
            var nrt = _number.rectTransform;
            nrt.anchorMin = nrt.anchorMax = nrt.pivot = new Vector2(0.5f, 0.5f);
            nrt.anchoredPosition = new Vector2(0f, 8f);
            nrt.sizeDelta = new Vector2(680f, 170f);
            _number.fontStyle = FontStyles.Bold;
            _number.outlineWidth = 0.18f;
            _number.outlineColor = new Color(0.33f, 0.80f, 0.95f, 0.85f);

            _ready = CreateTmp("Ready", _card, font, "GET READY", 22f, new Color(0.98f, 0.45f, 0.32f, 0.9f));
            var rrt = _ready.rectTransform;
            rrt.anchorMin = rrt.anchorMax = rrt.pivot = new Vector2(0.5f, 0.5f);
            rrt.anchoredPosition = new Vector2(0f, -108f);
            rrt.sizeDelta = new Vector2(680f, 36f);
            _ready.characterSpacing = 8f;

            var timerTrack = CreateImage("TimerTrack", _card, new Color(1f, 1f, 1f, 0.12f), false);
            var trt = timerTrack.rectTransform;
            trt.anchorMin = new Vector2(0.12f, 0f);
            trt.anchorMax = new Vector2(0.88f, 0f);
            trt.pivot = new Vector2(0.5f, 0f);
            trt.anchoredPosition = new Vector2(0f, 38f);
            trt.sizeDelta = new Vector2(0f, 6f);

            _timerFill = CreateImage("TimerFill", timerTrack.transform, new Color(0.33f, 0.80f, 0.95f, 0.95f), true);
            var frt = _timerFill.rectTransform;
            frt.anchorMin = Vector2.zero;
            frt.anchorMax = Vector2.one;
            frt.offsetMin = Vector2.zero;
            frt.offsetMax = Vector2.zero;
        }

        static Image CreateImage(string name, Transform parent, Color color, bool raycast)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = _white;
            img.color = color;
            img.raycastTarget = raycast;
            img.type = Image.Type.Simple;
            return img;
        }

        static TextMeshProUGUI CreateTmp(string name, Transform parent, TMP_FontAsset font, string text, float size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.font = font;
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.enableWordWrapping = false;
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.raycastTarget = false;
            return tmp;
        }

        static void EnsureWhiteSprite()
        {
            if (_white != null)
                return;
            var tex = Texture2D.whiteTexture;
            _white = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 4f);
            _white.name = "LevelIntroWhite";
        }

        sealed class ClickRelay : MonoBehaviour, IPointerClickHandler
        {
            public LevelIntroOverlay owner;

            public void OnPointerClick(PointerEventData eventData)
            {
                owner?.OnPointerClick(eventData);
            }
        }
    }
}
