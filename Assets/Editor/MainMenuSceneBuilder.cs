using Jumpalia2DVEA.I18n;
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

namespace Jumpalia2DVEA.Editor
{
    /// <summary>
    /// Builds a static MainMenu scene hierarchy (Canvas UI authored in the scene),
    /// wires button events, localization, language picker, and pins MainMenu as build index 0.
    /// </summary>
    public static class MainMenuSceneBuilder
    {
        const string ScenePath = "Assets/Scenes/MainMenu.unity";
        const string OrbitronPath = "Assets/Mod Assets/Mod Resources/Fonts/Orbitron-Regular SDF.asset";
        const string UiWhitePath = "Assets/Art/UI/UiWhite.png";

        static readonly Color Bg = new Color(0.04f, 0.06f, 0.14f, 1f);
        static readonly Color Vignette = new Color(0.15f, 0.05f, 0.28f, 0.35f);
        static readonly Color Scan = new Color(0.33f, 0.80f, 0.95f, 0.06f);

        struct TileDef
        {
            public string Name;
            public string LocKey;
            public string FallbackLabel;
            public Color Accent;
            public string Method;
        }

        static readonly TileDef[] Tiles =
        {
            new TileDef { Name = "ContinueTile", LocKey = "menu.continue", FallbackLabel = "CONTINUE", Accent = new Color(0.98f, 0.45f, 0.32f, 1f), Method = nameof(MainMenuController.OnContinue) },
            new TileDef { Name = "StartTile", LocKey = "menu.start", FallbackLabel = "START", Accent = new Color(0.24f, 0.81f, 0.76f, 1f), Method = nameof(MainMenuController.OnStart) },
            new TileDef { Name = "OptionsTile", LocKey = "menu.options", FallbackLabel = "OPTIONS", Accent = new Color(0.48f, 0.42f, 1f, 1f), Method = nameof(MainMenuController.OnOptions) },
            new TileDef { Name = "CreditsTile", LocKey = "menu.credits", FallbackLabel = "CREDITS", Accent = new Color(0.95f, 0.79f, 0.30f, 1f), Method = nameof(MainMenuController.OnCredits) },
            new TileDef { Name = "ShareTile", LocKey = "menu.share", FallbackLabel = "SHARE", Accent = new Color(0.44f, 0.81f, 0.59f, 1f), Method = nameof(MainMenuController.OnShare) },
            new TileDef { Name = "ExitTile", LocKey = "menu.exit", FallbackLabel = "EXIT", Accent = new Color(0.92f, 0.34f, 0.34f, 1f), Method = nameof(MainMenuController.OnExit) },
        };

        [MenuItem("JAMPALIA2DVEA/Create Main Menu Scene")]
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

            BuildHeader(canvasGo.transform, white, titleFont);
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

            var languagePicker = BuildLanguagePicker(canvasGo.transform, white, titleFont, body);

            var so = new SerializedObject(controller);
            so.FindProperty("versionLabel").objectReferenceValue = version;
            so.FindProperty("stubOverlay").objectReferenceValue = stubOverlay;
            so.FindProperty("stubTitle").objectReferenceValue = stubTitle;
            so.FindProperty("stubBody").objectReferenceValue = stubBody;
            so.FindProperty("languagePicker").objectReferenceValue = languagePicker;
            so.FindProperty("audioSource").objectReferenceValue = audio;
            so.FindProperty("startScene").stringValue = "Level1";
            so.FindProperty("continueFallbackScene").stringValue = "Level1";
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(controller);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
            EnsureBuildSettings();
            Debug.Log($"MainMenuSceneBuilder: saved static UI at {ScenePath}");
        }

        static void BuildHeader(Transform canvas, Sprite white, TMP_FontAsset font)
        {
            var header = CreateUiObject("Header", canvas);
            var hrt = header.GetComponent<RectTransform>();
            hrt.anchorMin = new Vector2(0.5f, 1f);
            hrt.anchorMax = new Vector2(0.5f, 1f);
            hrt.pivot = new Vector2(0.5f, 1f);
            hrt.anchoredPosition = new Vector2(0f, -20f);
            hrt.sizeDelta = new Vector2(900f, 260f);

            var anim = header.AddComponent<MainMenuHeaderAnimation>();
            var ringA = CreateRing(header.transform, "RingA", white, 120f, new Color(0.33f, 0.80f, 0.95f, 0.55f), 5f, 52f);
            var ringB = CreateRing(header.transform, "RingB", white, 150f, new Color(0.98f, 0.45f, 0.32f, 0.40f), 3f, 52f);
            var core = CreateImage("Core", header.transform, white, new Color(0.55f, 0.85f, 1f, 0.85f), false);
            var crt = core.GetComponent<RectTransform>();
            crt.anchorMin = crt.anchorMax = crt.pivot = new Vector2(0.5f, 0.5f);
            crt.anchoredPosition = new Vector2(0f, 52f);
            crt.sizeDelta = new Vector2(40f, 40f);

            var title = CreateLocalizedTmp("Title", header.transform, font, "menu.title", "JAMPALIA 2D VEA", 58f, Color.white);
            var trt = title.rectTransform;
            trt.anchorMin = trt.anchorMax = trt.pivot = new Vector2(0.5f, 0.5f);
            trt.anchoredPosition = new Vector2(0f, -48f);
            trt.sizeDelta = new Vector2(860f, 70f);

            var subtitle = CreateLocalizedTmp("Subtitle", header.transform, font, "menu.subtitle", "// JUMP WITH PLEASURE", 20f,
                new Color(0.40f, 0.85f, 0.90f, 0.85f));
            var srt = subtitle.rectTransform;
            srt.anchorMin = srt.anchorMax = srt.pivot = new Vector2(0.5f, 0.5f);
            srt.anchoredPosition = new Vector2(0f, -96f);
            srt.sizeDelta = new Vector2(860f, 36f);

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

            var label = CreateLocalizedTmp("Label", tileGo.transform, font, def.LocKey, def.FallbackLabel, 34f, Color.white);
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

            var hint = CreateLocalizedTmp("CloseHint", card.transform, bodyFont, "menu.tap_to_close", "Tap anywhere to close", 20f,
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

        static LanguagePickerController BuildLanguagePicker(Transform canvas, Sprite white, TMP_FontAsset titleFont, TMP_FontAsset bodyFont)
        {
            var root = CreateUiObject("LanguagePickerOverlay", canvas);
            Stretch(root.GetComponent<RectTransform>());
            var dim = root.AddComponent<Image>();
            dim.sprite = white;
            dim.color = IttenLanguagePalette.ScreenBg;
            dim.raycastTarget = true;

            var panel = CreateUiObject("Panel", root.transform);
            Stretch(panel.GetComponent<RectTransform>(), 48f);

            var title = CreateLocalizedTmp("Title", panel.transform, titleFont, "lang.picker.title", "LANGUAGE", 56f, Color.white);
            var trt = title.rectTransform;
            trt.anchorMin = new Vector2(0f, 1f);
            trt.anchorMax = new Vector2(1f, 1f);
            trt.pivot = new Vector2(0.5f, 1f);
            trt.anchoredPosition = new Vector2(0f, -8f);
            trt.sizeDelta = new Vector2(-24f, 72f);

            var priority = CreateUiObject("PriorityRow", panel.transform);
            var prt = priority.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0f, 1f);
            prt.anchorMax = new Vector2(1f, 1f);
            prt.pivot = new Vector2(0.5f, 1f);
            prt.anchoredPosition = new Vector2(0f, -96f);
            prt.sizeDelta = new Vector2(0f, 168f);
            var pLayout = priority.AddComponent<HorizontalLayoutGroup>();
            pLayout.spacing = 16f;
            pLayout.childControlHeight = true;
            pLayout.childControlWidth = true;
            pLayout.childForceExpandHeight = true;
            pLayout.childForceExpandWidth = true;
            pLayout.padding = new RectOffset(8, 8, 0, 0);

            var scrollGo = CreateUiObject("Scroll", panel.transform);
            var srt = scrollGo.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0f, 0f);
            srt.anchorMax = new Vector2(1f, 1f);
            srt.offsetMin = new Vector2(0f, 140f);
            srt.offsetMax = new Vector2(0f, -280f);
            var scroll = scrollGo.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40f;

            var viewport = CreateUiObject("Viewport", scrollGo.transform);
            Stretch(viewport.GetComponent<RectTransform>());
            viewport.AddComponent<RectMask2D>();
            var vpImg = viewport.AddComponent<Image>();
            vpImg.sprite = white;
            vpImg.color = new Color(1f, 1f, 1f, 0.02f);
            vpImg.raycastTarget = true;

            var content = CreateUiObject("Content", viewport.transform);
            var crt = content.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0f, 1f);
            crt.anchorMax = new Vector2(1f, 1f);
            crt.pivot = new Vector2(0.5f, 1f);
            crt.anchoredPosition = Vector2.zero;
            crt.sizeDelta = new Vector2(0f, 0f);
            var vLayout = content.AddComponent<VerticalLayoutGroup>();
            vLayout.spacing = 14f;
            vLayout.childControlHeight = true;
            vLayout.childControlWidth = true;
            vLayout.childForceExpandHeight = false;
            vLayout.childForceExpandWidth = true;
            vLayout.padding = new RectOffset(8, 8, 8, 8);
            var fitter = content.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = viewport.GetComponent<RectTransform>();
            scroll.content = crt;

            var langs = LanguageCatalog.All;
            var markers = new LanguageTileMarker[langs.Length];
            for (int i = 0; i < langs.Length; i++)
            {
                bool priorityTile = i < 3;
                var parent = priorityTile ? priority.transform : content.transform;
                markers[i] = CreateLanguageTile(parent, white, bodyFont != null ? bodyFont : titleFont, langs[i], priorityTile);
            }

            var closeGo = CreateUiObject("CloseButton", panel.transform);
            var closeRt = closeGo.GetComponent<RectTransform>();
            closeRt.anchorMin = new Vector2(0.15f, 0f);
            closeRt.anchorMax = new Vector2(0.85f, 0f);
            closeRt.pivot = new Vector2(0.5f, 0f);
            closeRt.anchoredPosition = new Vector2(0f, 24f);
            closeRt.sizeDelta = new Vector2(0f, 100f);
            var closeImg = closeGo.AddComponent<Image>();
            closeImg.sprite = white;
            closeImg.color = new Color(0.24f, 0.81f, 0.76f, 1f);
            var closeBtn = closeGo.AddComponent<Button>();
            closeBtn.targetGraphic = closeImg;
            var closeLabel = CreateLocalizedTmp("Label", closeGo.transform, titleFont, "lang.picker.close", "DONE", 44f,
                new Color(0.05f, 0.05f, 0.07f, 1f));
            Stretch(closeLabel.rectTransform, 8f);

            var picker = root.AddComponent<LanguagePickerController>();
            var so = new SerializedObject(picker);
            so.FindProperty("root").objectReferenceValue = root;
            so.FindProperty("titleLabel").objectReferenceValue = title;
            so.FindProperty("closeLabel").objectReferenceValue = closeLabel;
            so.FindProperty("closeButton").objectReferenceValue = closeBtn;
            var tilesProp = so.FindProperty("tiles");
            tilesProp.arraySize = markers.Length;
            for (int i = 0; i < markers.Length; i++)
                tilesProp.GetArrayElementAtIndex(i).objectReferenceValue = markers[i];
            so.ApplyModifiedPropertiesWithoutUndo();

            UnityEventTools.AddVoidPersistentListener(closeBtn.onClick, picker.Hide);

            root.SetActive(false);
            return picker;
        }

        static LanguageTileMarker CreateLanguageTile(Transform parent, Sprite white, TMP_FontAsset font, LanguageInfo info, bool priority)
        {
            var colors = IttenLanguagePalette.ForIndex(info.PaletteIndex);
            float h = priority ? 160f : 140f;

            var go = CreateUiObject("Lang_" + info.Code, parent);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0f, h);
            var le = go.AddComponent<LayoutElement>();
            le.minHeight = h;
            le.preferredHeight = h;
            le.flexibleWidth = 1f;

            var outlineGo = CreateImage("Outline", go.transform, white, colors.Outline, true);
            var outline = outlineGo.GetComponent<Image>();
            outline.enabled = false;
            outline.raycastTarget = false;

            var fillGo = CreateImage("Fill", go.transform, white, colors.Fill, false);
            Stretch(fillGo.GetComponent<RectTransform>(), 6f);
            var fill = fillGo.GetComponent<Image>();
            fill.raycastTarget = true;

            var accentGo = CreateImage("Accent", go.transform, white, colors.Accent, false);
            var art = accentGo.GetComponent<RectTransform>();
            art.anchorMin = new Vector2(0f, 0f);
            art.anchorMax = new Vector2(0.2f, 1f);
            art.offsetMin = new Vector2(6f, 6f);
            art.offsetMax = new Vector2(0f, -6f);

            var label = CreateTmp("Label", go.transform, font, info.Endonym, priority ? 48f : 40f, colors.Text);
            label.alignment = TextAlignmentOptions.MidlineLeft;
            label.isRightToLeftText = info.Rtl;
            Stretch(label.rectTransform);
            label.rectTransform.offsetMin = new Vector2(priority ? 72f : 64f, 16f);
            label.rectTransform.offsetMax = new Vector2(-72f, -16f);

            var check = CreateTmp("Check", go.transform, font, "✓", 52f, colors.Text);
            var crt = check.rectTransform;
            crt.anchorMin = crt.anchorMax = crt.pivot = new Vector2(1f, 0.5f);
            crt.anchoredPosition = new Vector2(-28f, 0f);
            crt.sizeDelta = new Vector2(56f, 56f);
            check.gameObject.SetActive(false);

            var button = go.AddComponent<Button>();
            button.targetGraphic = fill;
            var colorsBtn = button.colors;
            colorsBtn.normalColor = Color.white;
            colorsBtn.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
            colorsBtn.pressedColor = new Color(0.9f, 0.9f, 0.9f, 1f);
            colorsBtn.fadeDuration = 0.08f;
            button.colors = colorsBtn;

            var marker = go.AddComponent<LanguageTileMarker>();
            var mso = new SerializedObject(marker);
            mso.FindProperty("code").stringValue = info.Code;
            mso.FindProperty("outline").objectReferenceValue = outline;
            mso.FindProperty("check").objectReferenceValue = check.gameObject;
            mso.FindProperty("button").objectReferenceValue = button;
            mso.ApplyModifiedPropertiesWithoutUndo();
            UnityEventTools.AddVoidPersistentListener(button.onClick, marker.OnClicked);
            return marker;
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

        static TextMeshProUGUI CreateLocalizedTmp(string name, Transform parent, TMP_FontAsset font, string key, string fallback, float size, Color color)
        {
            var tmp = CreateTmp(name, parent, font, fallback, size, color);
            var loc = tmp.gameObject.AddComponent<LocalizedTmp>();
            var so = new SerializedObject(loc);
            so.FindProperty("key").stringValue = key;
            so.ApplyModifiedPropertiesWithoutUndo();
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
            CampaignBuildSettings.Sync(log: false);
        }
    }
}
