using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Platformer.UI
{
    /// <summary>
    /// One-finger floating virtual joystick for Android (and Editor testing).
    /// Touch the bottom of the screen to place the stick; drag horizontally to move,
    /// drag up past the jump threshold to jump (hold for variable height).
    /// Injects a virtual Gamepad so existing Player/Move and Player/Jump bindings work.
    /// </summary>
    public class MobileVirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        const float BottomScreenFraction = 0.42f;
        const float HandleRange = 110f;
        const float DeadZone = 0.12f;
        const float JumpThreshold = 0.55f;

        RectTransform _touchZone;
        RectTransform _stickRoot;
        RectTransform _knob;
        Canvas _canvas;
        GameObject _idleHint;
        Gamepad _virtualPad;
        bool _pointerActive;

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
            if (!PlatformSupported())
                return;
            if (IsMenuScene(scene.name))
                return;
            if (FindAnyObjectByType<MobileVirtualJoystick>() != null)
                return;

            var go = new GameObject("MobileVirtualJoystick");
            go.AddComponent<MobileVirtualJoystick>();
        }

        static bool PlatformSupported()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            return true;
#elif UNITY_EDITOR
            return true;
#else
            return false;
#endif
        }

        static bool IsMenuScene(string sceneName)
        {
            return sceneName == MainMenuController.SceneName;
        }

        void Awake()
        {
            if (!PlatformSupported() || IsMenuScene(SceneManager.GetActiveScene().name))
            {
                Destroy(gameObject);
                return;
            }

            BuildUi();
        }

        void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            EnsureVirtualPad();
            RegisterWithMetaGame();
            PushState(Vector2.zero, false);
        }

        void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            ResetPointerVisuals();
            PushState(Vector2.zero, false);
            RemoveVirtualPad();
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            RegisterWithMetaGame();
        }

        void EnsureVirtualPad()
        {
            if (_virtualPad != null && _virtualPad.added)
                return;
            _virtualPad = InputSystem.AddDevice<Gamepad>("MobileVirtualJoystick");
        }

        void RemoveVirtualPad()
        {
            if (_virtualPad != null && _virtualPad.added)
                InputSystem.RemoveDevice(_virtualPad);
            _virtualPad = null;
        }

        void RegisterWithMetaGame()
        {
            var meta = FindFirstObjectByType<MetaGameController>();
            if (meta == null || _canvas == null)
                return;

            var existing = meta.gamePlayCanvasii ?? Array.Empty<Canvas>();
            for (int i = 0; i < existing.Length; i++)
            {
                if (existing[i] == _canvas)
                    return;
            }

            var expanded = new Canvas[existing.Length + 1];
            Array.Copy(existing, expanded, existing.Length);
            expanded[existing.Length] = _canvas;
            meta.gamePlayCanvasii = expanded;
        }

        void BuildUi()
        {
            var canvasGo = new GameObject("MobileControlsCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            _canvas = canvasGo.GetComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 100;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            var canvasActive = canvasGo.AddComponent<CanvasActiveRelay>();
            canvasActive.owner = this;

            var zoneGo = new GameObject("TouchZone", typeof(RectTransform), typeof(Image));
            zoneGo.transform.SetParent(canvasGo.transform, false);
            _touchZone = zoneGo.GetComponent<RectTransform>();
            _touchZone.anchorMin = new Vector2(0f, 0f);
            _touchZone.anchorMax = new Vector2(1f, BottomScreenFraction);
            _touchZone.offsetMin = Vector2.zero;
            _touchZone.offsetMax = Vector2.zero;
            var zoneImage = zoneGo.GetComponent<Image>();
            zoneImage.color = new Color(1f, 1f, 1f, 0.02f);
            zoneImage.raycastTarget = true;

            var proxy = zoneGo.AddComponent<JoystickPointerProxy>();
            proxy.owner = this;

            var stickGo = new GameObject("Stick", typeof(RectTransform));
            stickGo.transform.SetParent(_touchZone, false);
            _stickRoot = stickGo.GetComponent<RectTransform>();
            _stickRoot.sizeDelta = new Vector2(HandleRange * 2f, HandleRange * 2f);
            _stickRoot.gameObject.SetActive(false);

            CreateCircle(_stickRoot, "Base", HandleRange * 2f, new Color(1f, 1f, 1f, 0.22f));
            _knob = CreateCircle(_stickRoot, "Knob", HandleRange * 0.85f, new Color(1f, 1f, 1f, 0.55f));

            _idleHint = CreateCircle(_touchZone, "IdleHint", HandleRange * 1.4f, new Color(1f, 1f, 1f, 0.12f)).gameObject;
            var hintRt = _idleHint.GetComponent<RectTransform>();
            hintRt.anchorMin = hintRt.anchorMax = new Vector2(0.5f, 0.35f);
            hintRt.anchoredPosition = Vector2.zero;

            EnsureEventSystem();
        }

        static RectTransform CreateCircle(Transform parent, string name, float size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(size, size);
            rt.anchoredPosition = Vector2.zero;
            var image = go.GetComponent<Image>();
            image.sprite = CreateCircleSprite();
            image.color = color;
            image.raycastTarget = false;
            return rt;
        }

        static Sprite _circleSprite;

        static Sprite CreateCircleSprite()
        {
            if (_circleSprite != null)
                return _circleSprite;

            const int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            float r = (size - 1) * 0.5f;
            var center = new Vector2(r, r);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), center);
                    float a = Mathf.Clamp01(r - d);
                    a = Mathf.SmoothStep(0f, 1f, a);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }

            tex.Apply();
            _circleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            return _circleSprite;
        }

        static void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null)
                return;

            new GameObject("EventSystem", typeof(EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_canvas == null || !_canvas.isActiveAndEnabled)
                return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_touchZone, eventData.position, eventData.pressEventCamera, out var local))
                return;

            EnsureVirtualPad();
            _pointerActive = true;
            _stickRoot.gameObject.SetActive(true);
            _stickRoot.anchoredPosition = local;
            _knob.anchoredPosition = Vector2.zero;
            if (_idleHint != null)
                _idleHint.SetActive(false);

            UpdateStick(local, local);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!_pointerActive)
                return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_touchZone, eventData.position, eventData.pressEventCamera, out var local))
                return;
            UpdateStick(_stickRoot.anchoredPosition, local);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!_pointerActive)
                return;
            ResetPointerVisuals();
            PushState(Vector2.zero, false);
        }

        internal void OnCanvasHidden()
        {
            ResetPointerVisuals();
            PushState(Vector2.zero, false);
        }

        void ResetPointerVisuals()
        {
            _pointerActive = false;
            if (_stickRoot != null)
                _stickRoot.gameObject.SetActive(false);
            if (_knob != null)
                _knob.anchoredPosition = Vector2.zero;
            if (_idleHint != null)
                _idleHint.SetActive(true);
        }

        void UpdateStick(Vector2 origin, Vector2 localPointer)
        {
            Vector2 delta = localPointer - origin;
            Vector2 clamped = Vector2.ClampMagnitude(delta, HandleRange);
            _knob.anchoredPosition = clamped;

            Vector2 raw = clamped / HandleRange;
            if (raw.magnitude < DeadZone)
                raw = Vector2.zero;
            else
                raw = raw.normalized * Mathf.InverseLerp(DeadZone, 1f, raw.magnitude);

            // Horizontal movement only; upward stick triggers jump.
            PushState(new Vector2(raw.x, 0f), raw.y >= JumpThreshold);
        }

        void PushState(Vector2 stick, bool jump)
        {
            if (_virtualPad == null || !_virtualPad.added)
                return;

            InputSystem.QueueStateEvent(_virtualPad, new GamepadState
            {
                leftStick = stick,
                buttons = jump ? (1u << (int)GamepadButton.South) : 0u
            });
        }

        class JoystickPointerProxy : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
        {
            public MobileVirtualJoystick owner;

            public void OnPointerDown(PointerEventData eventData) => owner?.OnPointerDown(eventData);
            public void OnDrag(PointerEventData eventData) => owner?.OnDrag(eventData);
            public void OnPointerUp(PointerEventData eventData) => owner?.OnPointerUp(eventData);
        }

        class CanvasActiveRelay : MonoBehaviour
        {
            public MobileVirtualJoystick owner;

            void OnDisable()
            {
                owner?.OnCanvasHidden();
            }
        }
    }
}
