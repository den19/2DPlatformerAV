using Platformer.UI;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace PlatformerAV.Editor
{
    /// <summary>
    /// Builds a static MainMenu scene hierarchy (Canvas UI authored in the scene),
    /// wires button events, and pins MainMenu as build index 0.
    /// </summary>
    public static class MainMenuSceneBuilder
    {
        const string ScenePath = "Assets/Scenes/MainMenu.unity";
        const string Level1Path = "Assets/Scenes/Level1.unity";
        const string OrbitronPath = "Assets/Mod Assets/Mod Resources/Fonts/Orbitron-Regular SDF.asset";
        const string UiWhitePath = "Assets/Art/UI/UiWhite.png";

        static readonly Color Bg = new Color(0.04f, 0.06f, 0.14f, 1f);
        static readonly Color Vignette = new Color(0.15f, 0.05f, 0.28f, 0.35f);
        static readonly Color Scan = new Color(0.33f, 0.80f, 0.95f, 0.06f);

        struct TileDef
        {
            public string Name;
            public string Label;
            public Color Accent;
            public string Method;
        }

        static readonly TileDef[] Tiles =
        {
            new TileDef { Name = "ContinueTile", Label = "CONTINUE", Accent = new Color(0.98f, 0.45f, 0.32f, 1f), Method = nameof(MainMenuController.OnContinue) },
            new TileDef { Name = "LevelSelectTile", Label = "LEVEL SELECT", Accent = new Color(0.24f, 0.81f, 0.76f, 1f), Method = nameof(MainMenuController.OnLevelSelect) },
            new TileDef { Name = "OptionsTile", Label = "OPTIONS", Accent = new Color(0.48f, 0.42f, 1f, 1f), Method = nameof(MainMenuController.OnOptions) },
            new TileDef { Name = "CreditsTile", Label = "CREDITS", Accent = new Color(0.95f, 0.79f, 0.30f, 1f), Method = nameof(MainMenuController.OnCredits) },
            new TileDef { Name = "ShareTile", Label = "SHARE", Accent = new Color(0.44f, 0.81f, 0.59f, 1f), Method = nameof(MainMenuController.OnShare) },
            new TileDef { Name = "ExitTile", Label = "EXIT", Accent = new Color(0.92f, 0.34f, 0.34f, 1f), Method = nameof(MainMenuController.OnExit) },
        };

        [MenuItem("PlatformerAV/Create Main Menu Scene")]
        public static void CreateFromMenu()
        {
            CreateOrRefresh();
            EditorUtility.DisplayDialog("Main Menu", "Static MainMenu scene UI created (Build Settings index 0).", "OK");
        }

        public static void BuildFromBatch()
        {
            CreateOrRefresh();
            Debug.Log("MainMenuSceneBuilder: MainMenu scene ready at " + ScenePath);
        }

        public static void CreateOrRefresh()
        {
            var white = AssetDatabase.LoadAssetAtPath<Sprite>(UiWhitePath);
            if (white == null)
            {
                AssetDatabase.ImportAsset(UiWhitePath);
                white = AssetDatabase.LoadAssetAtPath<Sprite>(UiWhitePath);
            }

            var orbitron = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(OrbitronPath);
            var body = TMP_Settings.defaultFontAsset;
            var titleFont = orbitron != null ? orbitron : body;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraGo = new GameObject("Main Camera");
            var camera = cameraGo.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Bg;
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            cameraGo.tag = "MainCamera";
            cameraGo.AddComponent<AudioListener>();

            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();

            var menuGo = new GameObject("MainMenu");
            var audio = menuGo.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            audio.spatialBlend = 0f;
            var controller = menuGo.AddComponent<MainMenuController>();

            var canvasGo = CreateUiObject("MainMenuCanvas", menuGo.transform);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();
            Stretch(canvasGo.GetComponent<RectTransform>());

            CreateImage("Background", canvasGo.transform, white, Bg, true);
            CreateImage("Vignette", canvasGo.transform, white, Vignette, true);
            var scan = CreateImage("ScanBand", canvasGo.transform, white, Scan, false);
            var srt = scan.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0f, 0.55f);
            srt.anchorMax = new Vector2(1f, 0.72f);
            srt.offsetMin = Vector2.zero;
            srt.offsetMax = Vector2.zero;

            BuildHeader(canvasGo.transform, white, titleFont, out var headerAnim);
            BuildTileGrid(canvasGo.transform, white, titleFont, controller, audio);
            var version = CreateTmp("Version", canvasGo.transform, body, $"v{Application.version}", 22f,
                new Color(0.70f, 0.78f, 0.92f, 0.75f));
            var vrt = version.rectTransform;
            vrt.anchorMin = new Vector2(0.5f, 0f);
            vrt.anchorMax = new Vector2(0.5f, 0f);
            vrt.pivot = new Vector2(0.5f, 0f);
            vrt.anchoredPosition = new Vector2(0f, 28f);
            vrt.sizeDelta = new Vector2(600f, 40f);

            BuildStubOverlay(canvasGo.transform, white, titleFont, body, controller,
                out var stubOverlay, out var stubTitle, out var stubBody);

            var so = new SerializedObject(controller);
            so.FindProperty("versionLabel").objectReferenceValue = version;
            so.FindProperty("stubOverlay").objectReferenceValue = stubOverlay;
            so.FindProperty("stubTitle").objectReferenceValue = stubTitle;
            so.FindProperty("stubBody").objectReferenceValue = stubBody;
            so.FindProperty("audioSource").objectReferenceValue = audio;
            so.FindProperty("levelSelectScene").stringValue = "Level1";
            so.FindProperty("continueFallbackScene").stringValue = "Level1";
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(controller);
            EditorUtility.SetDirty(headerAnim);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
            EnsureBuildSettings();
            Debug.Log($"MainMenuSceneBuilder: saved static UI at {ScenePath}");
        }

        static void BuildHeader(Transform canvas, Sprite white, TMP_FontAsset font, out MainMenuHeaderAnimation anim)
        {
            var header = CreateUiObject("Header", canvas);
            var hrt = header.GetComponent<RectTransform>();
            hrt.anchorMin = new Vector2(0.5f, 1f);
            hrt.anchorMax = new Vector2(0.5f, 1f);
            hrt.pivot = new Vector2(0.5f, 1f);
            hrt.anchoredPosition = new Vector2(0f, -20f);
            hrt.sizeDelta = new Vector2(900f, 260f);

            anim = header.AddComponent<MainMenuHeaderAnimation>();
            var ringA = CreateRing(header.transform, "RingA", white, 120f, new Color(0.33f, 0.80f, 0.95f, 0.55f), 5f, 52f);
            var ringB = CreateRing(header.transform, "RingB", white, 150f, new Color(0.98f, 0.45f, 0.32f, 0.40f), 3f, 52f);
            var core = CreateImage("Core", header.transform, white, new Color(0.55f, 0.85f, 1f, 0.85f), false);
            var crt = core.GetComponent<RectTransform>();
            crt.anchorMin = crt.anchorMax = crt.pivot = new Vector2(0.5f, 0.5f);
            crt.anchoredPosition = new Vector2(0f, 52f);
            crt.sizeDelta = new Vector2(40f, 40f);

            var title = CreateTmp("Title", header.transform, font, "PLATFORMER AV", 58f, Color.white);
            var trt = title.rectTransform;
            trt.anchorMin = trt.anchorMax = trt.pivot = new Vector2(0.5f, 0.5f);
            trt.anchoredPosition = new Vector2(0f, -48f);
            trt.sizeDelta = new Vector2(860f, 70f);

            var subtitle = CreateTmp("Subtitle", header.transform, font, "// MAINFRAME LINK READY", 20f,
                new Color(0.40f, 0.85f, 0.90f, 0.85f));
            var srt = subtitle.rectTransform;
            srt.anchorMin = srt.anchorMax = srt.pivot = new Vector2(0.5f, 0.5f);
            srt.anchoredPosition = new Vector2(0f, -96f);
            srt.sizeDelta = new Vector2(720f, 36f);

            var so = new SerializedObject(anim);
            so.FindProperty("ringA").objectReferenceValue = ringA;
            so.FindProperty("ringB").objectReferenceValue = ringB;
            so.FindProperty("core").objectReferenceValue = core.GetComponent<Image>();
            so.FindProperty("title").objectReferenceValue = title;
            so.FindProperty("subtitle").objectReferenceValue = subtitle;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static RectTransform CreateRing(Transform parent, string name, Sprite white, float size, Color color, float thickness, float y)
        {
            var outer = CreateImage(name, parent, white, color, false);
            var ort = outer.GetComponent<RectTransform>();
            ort.anchorMin = ort.anchorMax = ort.pivot = new Vector2(0.5f, 0.5f);
            ort.anchoredPosition = new Vector2(0f, y);
            ort.sizeDelta = new Vector2(size, size);

            var hole = CreateImage("Hole", outer.transform, white, Bg, false);
            var hrt = hole.GetComponent<RectTransform>();
            hrt.anchorMin = hrt.anchorMax = hrt.pivot = new Vector2(0.5f, 0.5f);
            hrt.anchoredPosition = Vector2.zero;
            hrt.sizeDelta = new Vector2(size - thickness * 2f, size - thickness * 2f);

            for (int i = 0; i < 4; i++)
            {
                var tick = CreateImage("Tick" + i, outer.transform, white, color, false);
                var trt = tick.GetComponent<RectTransform>();
                trt.anchorMin = trt.anchorMax = trt.pivot = new Vector2(0.5f, 0.5f);
                trt.sizeDelta = new Vector2(10f, thickness + 8f);
                trt.localRotation = Quaternion.Euler(0f, 0f, i * 90f);
                trt.anchoredPosition = Quaternion.Euler(0f, 0f, i * 90f) * new Vector3(0f, size * 0.5f - 2f, 0f);
            }

            return ort;
        }

        static void BuildTileGrid(Transform canvas, Sprite white, TMP_FontAsset font, MainMenuController controller, AudioSource audio)
        {
            var gridGo = CreateUiObject("TileGrid", canvas);
            var grt = gridGo.GetComponent<RectTransform>();
            grt.anchorMin = grt.anchorMax = grt.pivot = new Vector2(0.5f, 0.5f);
            grt.anchoredPosition = new Vector2(0f, -70f);
            grt.sizeDelta = new Vector2(980f, 500f);

            var grid = gridGo.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(300f, 150f);
            grid.spacing = new Vector2(28f, 24f);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 3;
            grid.childAlignment = TextAnchor.MiddleCenter;
            grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            grid.startAxis = GridLayoutGroup.Axis.Horizontal;

            foreach (var def in Tiles)
                CreateTile(gridGo.transform, white, font, def, controller, audio);
        }

        static void CreateTile(Transform parent, Sprite white, TMP_FontAsset font, TileDef def, MainMenuController controller, AudioSource audio)
        {
            var tileGo = CreateUiObject(def.Name, parent);
            var frame = tileGo.AddComponent<Image>();
            frame.sprite = white;
            frame.color = new Color(def.Accent.r * 0.22f, def.Accent.g * 0.22f, def.Accent.b * 0.28f, 0.92f);
            frame.raycastTarget = true;

            var inset = CreateImage("Inset", tileGo.transform, white, new Color(0.06f, 0.08f, 0.16f, 0.88f), false);
            Stretch(inset.GetComponent<RectTransform>(), 6f);

            var accent = CreateImage("Accent", tileGo.transform, white, def.Accent, false);
            var art = accent.GetComponent<RectTransform>();
            art.anchorMin = new Vector2(0f, 0f);
            art.anchorMax = new Vector2(1f, 0f);
            art.pivot = new Vector2(0.5f, 0f);
            art.anchoredPosition = Vector2.zero;
            art.sizeDelta = new Vector2(0f, 8f);

            var glow = CreateImage("CornerGlow", tileGo.transform, white, new Color(def.Accent.r, def.Accent.g, def.Accent.b, 0.35f), false);
            var glrt = glow.GetComponent<RectTransform>();
            glrt.anchorMin = glrt.anchorMax = glrt.pivot = new Vector2(1f, 1f);
            glrt.anchoredPosition = new Vector2(-10f, -10f);
            glrt.sizeDelta = new Vector2(36f, 36f);

            var ring = CreateImage("ClickRing", tileGo.transform, white, new Color(def.Accent.r, def.Accent.g, def.Accent.b, 0.65f), false);
            Stretch(ring.GetComponent<RectTransform>(), -8f);
            ring.SetActive(false);

            var label = CreateTmp("Label", tileGo.transform, font, def.Label, 34f, Color.white);
            Stretch(label.rectTransform);
            label.rectTransform.offsetMin = new Vector2(12f, 16f);
            label.rectTransform.offsetMax = new Vector2(-12f, -12f);

            var button = tileGo.AddComponent<Button>();
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.1f, 1.1f, 1.1f, 1f);
            colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            colors.selectedColor = Color.white;
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            button.targetGraphic = frame;

            var feedback = tileGo.AddComponent<MainMenuTileFeedback>();
            var fso = new SerializedObject(feedback);
            fso.FindProperty("audioSource").objectReferenceValue = audio;
            fso.FindProperty("accent").colorValue = def.Accent;
            fso.FindProperty("ringTemplate").objectReferenceValue = ring.GetComponent<Image>();
            fso.ApplyModifiedPropertiesWithoutUndo();

            UnityEventTools.AddVoidPersistentListener(button.onClick, (UnityAction)System.Delegate.CreateDelegate(typeof(UnityAction), controller, def.Method));
            UnityEventTools.AddVoidPersistentListener(button.onClick, feedback.PlayClickFeedback);
        }

        static void BuildStubOverlay(Transform canvas, Sprite white, TMP_FontAsset titleFont, TMP_FontAsset bodyFont,
            MainMenuController controller, out GameObject stubOverlay, out TextMeshProUGUI stubTitle, out TextMeshProUGUI stubBody)
        {
            stubOverlay = CreateUiObject("StubOverlay", canvas);
            Stretch(stubOverlay.GetComponent<RectTransform>());
            var dim = stubOverlay.AddComponent<Image>();
            dim.sprite = white;
            dim.color = new Color(0.02f, 0.03f, 0.08f, 0.72f);
            dim.raycastTarget = true;

            var card = CreateImage("Card", stubOverlay.transform, white, new Color(0.10f, 0.12f, 0.22f, 0.96f), false);
            var crt = card.GetComponent<RectTransform>();
            crt.anchorMin = crt.anchorMax = crt.pivot = new Vector2(0.5f, 0.5f);
            crt.sizeDelta = new Vector2(640f, 280f);

            stubTitle = CreateTmp("Title", card.transform, titleFont, "COMING SOON", 36f, new Color(0.55f, 0.85f, 1f, 1f));
            var trt = stubTitle.rectTransform;
            trt.anchorMin = new Vector2(0f, 1f);
            trt.anchorMax = new Vector2(1f, 1f);
            trt.pivot = new Vector2(0.5f, 1f);
            trt.anchoredPosition = new Vector2(0f, -24f);
            trt.sizeDelta = new Vector2(-48f, 48f);

            stubBody = CreateTmp("Body", card.transform, bodyFont, "", 26f, Color.white);
            var brt = stubBody.rectTransform;
            brt.anchorMin = Vector2.zero;
            brt.anchorMax = Vector2.one;
            brt.offsetMin = new Vector2(36f, 72f);
            brt.offsetMax = new Vector2(-36f, -80f);

            var hint = CreateTmp("CloseHint", card.transform, bodyFont, "Tap anywhere to close", 20f,
                new Color(0.70f, 0.78f, 0.92f, 0.8f));
            var hrt = hint.rectTransform;
            hrt.anchorMin = new Vector2(0f, 0f);
            hrt.anchorMax = new Vector2(1f, 0f);
            hrt.pivot = new Vector2(0.5f, 0f);
            hrt.anchoredPosition = new Vector2(0f, 18f);
            hrt.sizeDelta = new Vector2(-48f, 36f);

            var button = stubOverlay.AddComponent<Button>();
            button.targetGraphic = dim;
            UnityEventTools.AddVoidPersistentListener(button.onClick, controller.HideStub);
            stubOverlay.SetActive(false);
        }

        static GameObject CreateUiObject(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = LayerMask.NameToLayer("UI");
            go.transform.SetParent(parent, false);
            return go;
        }

        static GameObject CreateImage(string name, Transform parent, Sprite sprite, Color color, bool stretchFull)
        {
            var go = CreateUiObject(name, parent);
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            if (stretchFull)
                Stretch(go.GetComponent<RectTransform>());
            return go;
        }

        static TextMeshProUGUI CreateTmp(string name, Transform parent, TMP_FontAsset font, string text, float size, Color color)
        {
            var go = CreateUiObject(name, parent);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.font = font;
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
            return tmp;
        }

        static void Stretch(RectTransform rt, float inset = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(inset, inset);
            rt.offsetMax = new Vector2(-inset, -inset);
        }

        static void EnsureBuildSettings()
        {
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };

            if (System.IO.File.Exists(Level1Path))
                list.Add(new EditorBuildSettingsScene(Level1Path, true));

            foreach (var existing in EditorBuildSettings.scenes)
            {
                if (existing == null || string.IsNullOrEmpty(existing.path))
                    continue;
                if (existing.path == ScenePath || existing.path == Level1Path)
                    continue;
                list.Add(existing);
            }

            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
