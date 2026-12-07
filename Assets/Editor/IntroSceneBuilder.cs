using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using TheDeserter.Intro;
using TheDeserter.Shared;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace TheDeserter.EditorTools
{
    /// <summary>
    /// Menu: The Deserter/Setup Intro Scene.
    /// Wires the shipped intro stills, writes IntroSequenceData, and builds IntroScene plus CityHub.
    /// Safe to run again: scene files are rebuilt and the sequence asset is updated in place.
    /// </summary>
    public static class IntroSceneBuilder
    {
        const string ArtFolder = "Assets/Art/Intro";
        const string PlaceholderFolder = "Assets/Art/Intro/Placeholders";
        const string FontFolder = "Assets/Art/Intro/Fonts";
        const string DataFolder = "Assets/Data/Intro";
        const string FontPath = FontFolder + "/IntroCaptionSDF.asset";
        const string DataPath = DataFolder + "/IntroSequenceData.asset";
        const string IntroScenePath = "Assets/Scenes/IntroScene.unity";
        const string CityHubScenePath = "Assets/Scenes/CityHub.unity";
        const string InputActionsPath = "Assets/Settings/InputSystem_Actions.inputactions";
        const float FadeSeconds = 0.6f;
        const float CaptionPanelHeight = 248f;
        const string ResumePrefKey = "TheDeserter.ResumeIntroSetup";

        static bool waitingForTmpImport;
        static bool buildQueued;

        const string LogoFile = "Logo_TheDeserter.png";
        const float LogoDelaySeconds = 1.4f;
        const float LogoFadeSeconds = 0.8f;
        const int LogoFrameIndex = 2;

        static readonly string[] FrameFiles =
        {
            "Frame01_CityBefore.png",
            "Frame02_CityWar.png",
            "Frame03_DeserterVan.png",
            "Frame04_NewCity.png",
        };

        static readonly string[] DefaultCaptions =
        {
            "Our city wasn't perfect. But it was ours.",
            "Until those pigs from the north came.",
            "I fought for it. But there are no winners in war. So I ran\u2014and became...",
            "A new border. A new city. Nothing left to my name\u2014time to start over.",
        };

        [InitializeOnLoadMethod]
        static void ResumeIntroSetupAfterReload()
        {
            if (!EditorPrefs.HasKey(ResumePrefKey))
                return;

            long ticks;
            if (!long.TryParse(EditorPrefs.GetString(ResumePrefKey), out ticks))
            {
                EditorPrefs.DeleteKey(ResumePrefKey);
                return;
            }

            var started = new DateTime(ticks, DateTimeKind.Utc);
            if ((DateTime.UtcNow - started).TotalMinutes > 10d)
            {
                EditorPrefs.DeleteKey(ResumePrefKey);
                return;
            }

            QueueBuild();
        }

        [MenuItem("The Deserter/Setup Intro Scene", priority = 0)]
        public static void SetupIntroScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog(
                    "The Deserter",
                    "Exit Play mode, then run The Deserter/Setup Intro Scene again.",
                    "OK");
                return;
            }

            if (waitingForTmpImport)
            {
                EditorUtility.DisplayDialog(
                    "The Deserter",
                    "TextMesh Pro essentials are still importing. Setup continues when that finishes.",
                    "OK");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            // CreateFontAsset returns null on a fresh project: Shader.Find("TextMeshPro/Distance Field")
            // fails until TMP Essential Resources have been imported into Assets.
            if (FindExistingTmpFont() == null && !AssetDatabase.IsValidFolder("Assets/TextMesh Pro"))
            {
                string package = FindTmpEssentialsPackage();
                if (!string.IsNullOrEmpty(package))
                {
                    BeginTmpEssentialsImport(package);
                    return;
                }

                Debug.LogWarning(
                    "[The Deserter] TMP Essential Resources were not found beside com.unity.ugui. Captions will use Unity UI text.");
            }

            BuildScenes();
        }

        static void BeginTmpEssentialsImport(string packagePath)
        {
            waitingForTmpImport = true;
            EditorPrefs.SetString(ResumePrefKey, DateTime.UtcNow.Ticks.ToString());
            AssetDatabase.importPackageCompleted -= OnTmpEssentialsImported;
            AssetDatabase.importPackageFailed -= OnTmpEssentialsFailed;
            AssetDatabase.importPackageCancelled -= OnTmpEssentialsCancelled;
            AssetDatabase.importPackageCompleted += OnTmpEssentialsImported;
            AssetDatabase.importPackageFailed += OnTmpEssentialsFailed;
            AssetDatabase.importPackageCancelled += OnTmpEssentialsCancelled;
            Debug.Log("[The Deserter] Importing TextMesh Pro Essential Resources from " + packagePath);
            AssetDatabase.ImportPackage(packagePath.Replace('\\', '/'), false);
        }

        static void OnTmpEssentialsImported(string packageName)
        {
            if (!waitingForTmpImport)
                return;

            waitingForTmpImport = false;
            UnhookTmpImport();
            Debug.Log("[The Deserter] Imported TextMesh Pro resources from " + packageName);
            AssetDatabase.Refresh();
            QueueBuild();
        }

        static void OnTmpEssentialsFailed(string packageName, string errorMessage)
        {
            if (!waitingForTmpImport)
                return;

            waitingForTmpImport = false;
            UnhookTmpImport();
            Debug.LogWarning(
                "[The Deserter] Could not import TextMesh Pro essentials from " + packageName
                + " (" + errorMessage + "). Captions will use Unity UI text.");
            QueueBuild();
        }

        static void OnTmpEssentialsCancelled(string packageName)
        {
            if (!waitingForTmpImport)
                return;

            waitingForTmpImport = false;
            UnhookTmpImport();
            Debug.LogWarning(
                "[The Deserter] TextMesh Pro essentials import was cancelled (" + packageName
                + "). Captions will use Unity UI text.");
            QueueBuild();
        }

        static void UnhookTmpImport()
        {
            AssetDatabase.importPackageCompleted -= OnTmpEssentialsImported;
            AssetDatabase.importPackageFailed -= OnTmpEssentialsFailed;
            AssetDatabase.importPackageCancelled -= OnTmpEssentialsCancelled;
        }

        static void QueueBuild()
        {
            if (buildQueued)
                return;

            buildQueued = true;
            EditorApplication.delayCall += () =>
            {
                buildQueued = false;
                BuildScenes();
            };
        }

        static void BuildScenes()
        {
            EditorPrefs.DeleteKey(ResumePrefKey);
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            try
            {
                EditorUtility.DisplayProgressBar("The Deserter", "Loading intro art...", 0.1f);
                EnsureFolder(PlaceholderFolder);
                EnsureFolder(FontFolder);
                EnsureFolder(DataFolder);

                Sprite white = LoadOrCreateWhiteSprite();
                Sprite[] frames = new Sprite[FrameFiles.Length];
                for (int i = 0; i < FrameFiles.Length; i++)
                    frames[i] = LoadArtSprite(ArtFolder + "/" + FrameFiles[i]);
                Sprite logo = LoadArtSprite(ArtFolder + "/" + LogoFile);

                EditorUtility.DisplayProgressBar("The Deserter", "Preparing caption font...", 0.35f);
                TMP_FontAsset font = EnsureFont();
                Font uiFont = font == null ? ResolveUiFont() : null;
                if (font == null && uiFont == null)
                {
                    throw new InvalidOperationException(
                        "Could not create the intro caption font. TextMesh Pro has no distance-field shader, and no UI font was available.");
                }

                EditorUtility.DisplayProgressBar("The Deserter", "Writing intro sequence...", 0.5f);
                IntroSequenceData data = LoadOrCreateData(frames, logo);

                EditorUtility.DisplayProgressBar("The Deserter", "Building IntroScene...", 0.7f);
                BuildIntroScene(data, font, uiFont, white);

                EditorUtility.DisplayProgressBar("The Deserter", "Building CityHub...", 0.85f);
                BuildCityHub(font, uiFont, white, frames[frames.Length - 1]);

                SetBuildScenes();
                AssetDatabase.SaveAssets();
                EditorSceneManager.OpenScene(IntroScenePath);

                Debug.Log("[The Deserter] IntroScene is ready. Press Play to watch the four frames, then CityHub.");
                EditorUtility.DisplayDialog(
                    "The Deserter",
                    "Intro sequence is ready.\n\nIntroScene plays four frames. The title fades in on the third.\nPress Play to preview.",
                    "OK");
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorUtility.DisplayDialog(
                    "The Deserter",
                    "Setup failed. See the Console for details.\n\n" + exception.Message,
                    "OK");
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        static IntroSequenceData LoadOrCreateData(Sprite[] sprites, Sprite logo)
        {
            var data = AssetDatabase.LoadAssetAtPath<IntroSequenceData>(DataPath);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<IntroSequenceData>();
                AssetDatabase.CreateAsset(data, DataPath);
            }

            var serialized = new SerializedObject(data);
            SerializedProperty frames = serialized.FindProperty("frames");
            frames.arraySize = sprites.Length;
            for (int i = 0; i < sprites.Length; i++)
            {
                SerializedProperty element = frames.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("image").objectReferenceValue = sprites[i];
                element.FindPropertyRelative("caption").stringValue = DefaultCaptions[i];
                element.FindPropertyRelative("durationSeconds").floatValue = IntroFrame.DefaultDurationSeconds;
                bool showLogo = i == LogoFrameIndex;
                element.FindPropertyRelative("overlay").objectReferenceValue = showLogo ? logo : null;
                element.FindPropertyRelative("overlayDelaySeconds").floatValue = showLogo ? LogoDelaySeconds : 0f;
                element.FindPropertyRelative("overlayFadeSeconds").floatValue = LogoFadeSeconds;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(data);
            return data;
        }

        static void BuildIntroScene(IntroSequenceData data, TMP_FontAsset font, Font uiFont, Sprite white)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateWorldFoundation();
            CreateEventSystem();

            Canvas canvas = CreateCanvas("IntroCanvas");
            Transform root = canvas.transform;

            var host = new GameObject("Intro", typeof(RectTransform));
            host.transform.SetParent(root, false);
            Stretch(host.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);
            var controller = host.AddComponent<IntroController>();

            RectTransform artWell = ChildRect("Artwork", host.transform);
            Stretch(artWell, 0f, 0f, 0f, 0f);
            artWell.gameObject.AddComponent<RectMask2D>();

            RectTransform stillRect = ChildRect("Still", artWell);
            stillRect.anchorMin = stillRect.anchorMax = new Vector2(0.5f, 0.5f);
            stillRect.pivot = new Vector2(0.5f, 0.5f);
            stillRect.sizeDelta = Vector2.zero;
            var artwork = stillRect.gameObject.AddComponent<Image>();
            artwork.raycastTarget = false;
            artwork.preserveAspect = false;
            artwork.color = Color.white;
            Sprite first = data.FrameCount > 0 && data.GetFrame(0).image != null
                ? data.GetFrame(0).image
                : null;
            artwork.sprite = first;
            var fitter = stillRect.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = first != null && first.rect.height > 0.01f
                ? first.rect.width / first.rect.height
                : 16f / 9f;

            RectTransform overlayWell = ChildRect("FrameOverlay", host.transform);
            Stretch(overlayWell, 0f, 0f, 0f, 0f);
            overlayWell.gameObject.AddComponent<RectMask2D>();
            var overlayGroup = overlayWell.gameObject.AddComponent<CanvasGroup>();
            overlayGroup.alpha = 0f;
            overlayGroup.blocksRaycasts = false;
            overlayGroup.interactable = false;

            RectTransform overlayRect = ChildRect("Overlay", overlayWell);
            overlayRect.anchorMin = overlayRect.anchorMax = new Vector2(0.5f, 0.5f);
            overlayRect.pivot = new Vector2(0.5f, 0.5f);
            overlayRect.sizeDelta = Vector2.zero;
            var frameOverlay = overlayRect.gameObject.AddComponent<Image>();
            frameOverlay.raycastTarget = false;
            frameOverlay.preserveAspect = false;
            frameOverlay.color = Color.white;
            frameOverlay.enabled = false;
            var overlayFitter = overlayRect.gameObject.AddComponent<AspectRatioFitter>();
            overlayFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            overlayFitter.aspectRatio = 16f / 9f;

            Image panel = SolidImage("CaptionPanel", host.transform, white, IntroPalette.Ui(IntroPalette.Ink, 0.94f));
            RectTransform panelRect = panel.rectTransform;
            panelRect.anchorMin = new Vector2(0f, 0f);
            panelRect.anchorMax = new Vector2(1f, 0f);
            panelRect.pivot = new Vector2(0.5f, 0f);
            panelRect.sizeDelta = new Vector2(0f, CaptionPanelHeight);
            panelRect.anchoredPosition = Vector2.zero;
            panel.gameObject.AddComponent<SafeAreaInset>();

            Image accent = SolidImage("Accent", panel.transform, white, IntroPalette.Ui(IntroPalette.Amber));
            RectTransform accentRect = accent.rectTransform;
            accentRect.anchorMin = new Vector2(0f, 1f);
            accentRect.anchorMax = new Vector2(1f, 1f);
            accentRect.pivot = new Vector2(0.5f, 1f);
            accentRect.sizeDelta = new Vector2(0f, 3f);
            accentRect.anchoredPosition = Vector2.zero;

            string captionText = data.FrameCount > 0 ? data.GetFrame(0).caption : string.Empty;
            BuiltCaption caption = CreateText(
                "Caption",
                panel.transform,
                font,
                uiFont,
                captionText ?? string.Empty,
                34f,
                IntroPalette.Ui(IntroPalette.Bone),
                TextAlignmentOptions.Center,
                true);
            Stretch(caption.Rect, 72f, 22f, 72f, 28f);

            Image track = SolidImage("ProgressTrack", panel.transform, white, IntroPalette.Ui(IntroPalette.Bone, 0.14f));
            RectTransform trackRect = track.rectTransform;
            trackRect.anchorMin = new Vector2(0f, 0f);
            trackRect.anchorMax = new Vector2(1f, 0f);
            trackRect.pivot = new Vector2(0.5f, 0f);
            trackRect.sizeDelta = new Vector2(0f, 5f);
            trackRect.anchoredPosition = Vector2.zero;

            Image fill = SolidImage("ProgressFill", track.transform, white, IntroPalette.Ui(IntroPalette.Amber, 0.9f));
            Stretch(fill.rectTransform, 0f, 0f, 0f, 0f);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = (int)Image.OriginHorizontal.Left;
            fill.fillAmount = 0f;

            Image fadeImage = SolidImage("FadeOverlay", host.transform, white, Color.black);
            Stretch(fadeImage.rectTransform, 0f, 0f, 0f, 0f);
            var fade = fadeImage.gameObject.AddComponent<CanvasGroup>();
            fade.alpha = 0f;
            fade.blocksRaycasts = false;
            fade.interactable = false;

            Image catcherImage = SolidImage("TapCatcher", host.transform, white, new Color(0f, 0f, 0f, 0f));
            Stretch(catcherImage.rectTransform, 0f, 0f, 0f, 0f);
            catcherImage.raycastTarget = true;
            var input = catcherImage.gameObject.AddComponent<IntroAdvanceInput>();

            var serialized = new SerializedObject(controller);
            serialized.FindProperty("sequence").objectReferenceValue = data;
            serialized.FindProperty("artwork").objectReferenceValue = artwork;
            serialized.FindProperty("artworkFitter").objectReferenceValue = fitter;
            serialized.FindProperty("frameOverlay").objectReferenceValue = frameOverlay;
            serialized.FindProperty("frameOverlayFitter").objectReferenceValue = overlayFitter;
            serialized.FindProperty("frameOverlayGroup").objectReferenceValue = overlayGroup;
            serialized.FindProperty("caption").objectReferenceValue = caption.TextMesh;
            serialized.FindProperty("legacyCaption").objectReferenceValue = caption.UiText;
            serialized.FindProperty("progressFill").objectReferenceValue = fill;
            serialized.FindProperty("fadeOverlay").objectReferenceValue = fade;
            serialized.FindProperty("fadeSeconds").floatValue = FadeSeconds;
            serialized.FindProperty("nextSceneName").stringValue = SceneNames.CityHub;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            var inputSerialized = new SerializedObject(input);
            inputSerialized.FindProperty("controller").objectReferenceValue = controller;
            inputSerialized.ApplyModifiedPropertiesWithoutUndo();

            Canvas.ForceUpdateCanvases();
            if (!EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), IntroScenePath))
                throw new InvalidOperationException("Could not save " + IntroScenePath + ".");
        }

        static void BuildCityHub(TMP_FontAsset font, Font uiFont, Sprite white, Sprite backdrop)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateWorldFoundation();
            CreateEventSystem();

            Canvas canvas = CreateCanvas("CityCanvas");
            Transform root = canvas.transform;

            if (backdrop != null)
            {
                RectTransform well = ChildRect("Artwork", root);
                Stretch(well, 0f, 0f, 0f, 0f);
                well.gameObject.AddComponent<RectMask2D>();
                RectTransform still = ChildRect("Still", well);
                still.anchorMin = still.anchorMax = new Vector2(0.5f, 0.5f);
                still.pivot = new Vector2(0.5f, 0.5f);
                still.sizeDelta = Vector2.zero;
                var image = still.gameObject.AddComponent<Image>();
                image.sprite = backdrop;
                image.raycastTarget = false;
                image.color = Color.white;
                var fitter = still.gameObject.AddComponent<AspectRatioFitter>();
                fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fitter.aspectRatio = backdrop.rect.height > 0.01f
                    ? backdrop.rect.width / backdrop.rect.height
                    : 16f / 9f;
            }
            else
            {
                Image background = SolidImage("Background", root, white, IntroPalette.Ui(IntroPalette.SlateShadow));
                Stretch(background.rectTransform, 0f, 0f, 0f, 0f);
            }

            Image panel = SolidImage("TitlePanel", root, white, IntroPalette.Ui(IntroPalette.Ink, 0.92f));
            RectTransform panelRect = panel.rectTransform;
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(920f, 280f);
            panelRect.anchoredPosition = new Vector2(0f, -20f);

            Image rule = SolidImage("Rule", panel.transform, white, IntroPalette.Ui(IntroPalette.Amber));
            RectTransform ruleRect = rule.rectTransform;
            ruleRect.anchorMin = ruleRect.anchorMax = new Vector2(0.5f, 1f);
            ruleRect.pivot = new Vector2(0.5f, 1f);
            ruleRect.sizeDelta = new Vector2(72f, 3f);
            ruleRect.anchoredPosition = new Vector2(0f, -36f);

            BuiltCaption year = CreateText(
                "Year",
                panel.transform,
                font,
                uiFont,
                "1992",
                22f,
                IntroPalette.Ui(IntroPalette.Amber),
                TextAlignmentOptions.Center,
                false);
            RectTransform yearRect = year.Rect;
            yearRect.anchorMin = yearRect.anchorMax = new Vector2(0.5f, 1f);
            yearRect.pivot = new Vector2(0.5f, 1f);
            yearRect.sizeDelta = new Vector2(400f, 36f);
            yearRect.anchoredPosition = new Vector2(0f, -52f);
            year.characterSpacing = 8f;

            BuiltCaption title = CreateText(
                "Title",
                panel.transform,
                font,
                uiFont,
                "THE CITY",
                68f,
                IntroPalette.Ui(IntroPalette.Bone),
                TextAlignmentOptions.Center,
                false);
            RectTransform titleRect = title.Rect;
            titleRect.anchorMin = titleRect.anchorMax = new Vector2(0.5f, 0.5f);
            titleRect.pivot = new Vector2(0.5f, 0.5f);
            titleRect.sizeDelta = new Vector2(840f, 90f);
            titleRect.anchoredPosition = new Vector2(0f, 16f);
            title.characterSpacing = 14f;

            BuiltCaption subtitle = CreateText(
                "Subtitle",
                panel.transform,
                font,
                uiFont,
                "He has arrived. The city has not noticed.",
                28f,
                IntroPalette.Ui(IntroPalette.BoneDim),
                TextAlignmentOptions.Center,
                true);
            RectTransform subtitleRect = subtitle.Rect;
            subtitleRect.anchorMin = subtitleRect.anchorMax = new Vector2(0.5f, 0f);
            subtitleRect.pivot = new Vector2(0.5f, 0f);
            subtitleRect.sizeDelta = new Vector2(800f, 70f);
            subtitleRect.anchoredPosition = new Vector2(0f, 36f);

            Image fadeImage = SolidImage("FadeOverlay", root, white, Color.black);
            Stretch(fadeImage.rectTransform, 0f, 0f, 0f, 0f);
            var fade = fadeImage.gameObject.AddComponent<CanvasGroup>();
            fade.alpha = 0f;
            fade.blocksRaycasts = false;
            fade.interactable = false;
            var fadeIn = fadeImage.gameObject.AddComponent<SceneFadeIn>();
            var serialized = new SerializedObject(fadeIn);
            serialized.FindProperty("overlay").objectReferenceValue = fade;
            serialized.FindProperty("duration").floatValue = FadeSeconds;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            if (!EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), CityHubScenePath))
                throw new InvalidOperationException("Could not save " + CityHubScenePath + ".");
        }

        static void SetBuildScenes()
        {
            AssetDatabase.Refresh();
            var ordered = new List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(IntroScenePath, true),
                new EditorBuildSettingsScene(CityHubScenePath, true),
            };

            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            {
                if (scene == null || string.IsNullOrEmpty(scene.path))
                    continue;
                if (scene.path == IntroScenePath || scene.path == CityHubScenePath)
                    continue;
                ordered.Add(scene);
            }

            EditorBuildSettings.scenes = ordered.ToArray();
        }

        static void CreateWorldFoundation()
        {
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5.4f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = IntroPalette.Ui(IntroPalette.Ink);
            camera.nearClipPlane = 0.3f;
            camera.farClipPlane = 100f;
            camera.transform.position = new Vector3(0f, 0f, -10f);
            cameraObject.AddComponent<AudioListener>();
            if (cameraObject.GetComponent<UniversalAdditionalCameraData>() == null)
                cameraObject.AddComponent<UniversalAdditionalCameraData>();

            var lightObject = new GameObject("Global Light 2D");
            var light = lightObject.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;
            light.intensity = 1f;
            light.color = Color.white;
        }

        static void CreateEventSystem()
        {
            var eventObject = new GameObject(
                "EventSystem",
                typeof(EventSystem),
                typeof(InputSystemUIInputModule),
                typeof(UiPointerModule));
            var module = eventObject.GetComponent<InputSystemUIInputModule>();
            WireUiActions(module);
        }

        static void WireUiActions(InputSystemUIInputModule module)
        {
            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
            if (actions == null)
            {
                module.AssignDefaultActions();
                return;
            }

            InputActionReference point = FindUiReference(actions, "Point");
            InputActionReference click = FindUiReference(actions, "Click");
            if (point == null || click == null)
            {
                module.AssignDefaultActions();
                return;
            }

            module.actionsAsset = actions;
            module.point = point;
            module.leftClick = click;
            AssignIfFound(actions, "RightClick", reference => module.rightClick = reference);
            AssignIfFound(actions, "MiddleClick", reference => module.middleClick = reference);
            AssignIfFound(actions, "ScrollWheel", reference => module.scrollWheel = reference);
            AssignIfFound(actions, "Navigate", reference => module.move = reference);
            AssignIfFound(actions, "Submit", reference => module.submit = reference);
            AssignIfFound(actions, "Cancel", reference => module.cancel = reference);
            AssignIfFound(actions, "TrackedDevicePosition", reference => module.trackedDevicePosition = reference);
            AssignIfFound(actions, "TrackedDeviceOrientation", reference => module.trackedDeviceOrientation = reference);
        }

        static void AssignIfFound(InputActionAsset actions, string actionName, Action<InputActionReference> assign)
        {
            InputActionReference reference = FindUiReference(actions, actionName);
            if (reference != null)
                assign(reference);
        }

        static InputActionReference FindUiReference(InputActionAsset actions, string actionName)
        {
            string path = AssetDatabase.GetAssetPath(actions);
            UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
            for (int i = 0; i < assets.Length; i++)
            {
                var reference = assets[i] as InputActionReference;
                if (reference == null || reference.action == null || reference.action.actionMap == null)
                    continue;
                if (reference.action.actionMap.name == "UI" && reference.action.name == actionName)
                    return reference;
            }

            return null;
        }

        static Canvas CreateCanvas(string name)
        {
            var canvasObject = new GameObject(name, typeof(RectTransform));
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = false;
            canvas.additionalShaderChannels =
                AdditionalCanvasShaderChannels.TexCoord1
                | AdditionalCanvasShaderChannels.Normal
                | AdditionalCanvasShaderChannels.Tangent;

            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            scaler.referencePixelsPerUnit = 100f;

            canvasObject.AddComponent<GraphicRaycaster>();
            Stretch(canvasObject.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);
            return canvas;
        }

        static Image SolidImage(string name, Transform parent, Sprite sprite, Color color)
        {
            var imageObject = new GameObject(name, typeof(RectTransform));
            imageObject.transform.SetParent(parent, false);
            var image = imageObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        static BuiltCaption CreateText(
            string name,
            Transform parent,
            TMP_FontAsset tmpFont,
            Font uiFont,
            string text,
            float size,
            Color color,
            TextAlignmentOptions alignment,
            bool wrap)
        {
            var textObject = new GameObject(name, typeof(RectTransform));
            textObject.transform.SetParent(parent, false);
            var built = new BuiltCaption();
            if (tmpFont != null)
            {
                var label = textObject.AddComponent<TextMeshProUGUI>();
                label.font = tmpFont;
                label.text = text;
                label.fontSize = size;
                label.color = color;
                label.alignment = alignment;
                label.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
                label.richText = false;
                label.raycastTarget = false;
                label.overflowMode = TextOverflowModes.Ellipsis;
                if (wrap)
                {
                    label.enableAutoSizing = true;
                    label.fontSizeMin = 22f;
                    label.fontSizeMax = size;
                }

                built.TextMesh = label;
                return built;
            }

            var ui = textObject.AddComponent<Text>();
            ui.font = uiFont;
            ui.text = text;
            ui.fontSize = Mathf.RoundToInt(size);
            ui.color = color;
            ui.alignment = TextAnchor.MiddleCenter;
            ui.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
            ui.verticalOverflow = VerticalWrapMode.Truncate;
            ui.supportRichText = false;
            ui.raycastTarget = false;
            if (wrap)
            {
                ui.resizeTextForBestFit = true;
                ui.resizeTextMinSize = 22;
                ui.resizeTextMaxSize = Mathf.Max(22, Mathf.RoundToInt(size));
            }

            built.UiText = ui;
            return built;
        }

        static RectTransform ChildRect(string name, Transform parent)
        {
            var child = new GameObject(name, typeof(RectTransform));
            child.transform.SetParent(parent, false);
            return child.GetComponent<RectTransform>();
        }

        static void Stretch(RectTransform rect, float left, float bottom, float right, float top)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
            rect.pivot = new Vector2(0.5f, 0.5f);
        }

        static TMP_FontAsset FindExistingTmpFont()
        {
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            if (existing != null)
                return existing;

            string[] guids = AssetDatabase.FindAssets("LiberationSans SDF t:TMP_FontAsset");
            for (int i = 0; i < guids.Length; i++)
            {
                var liberation = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guids[i]));
                if (liberation != null)
                    return liberation;
            }

            return null;
        }

        static bool HasDistanceFieldShader()
        {
            string[] guids = AssetDatabase.FindAssets("t:Shader TMP_SDF");
            for (int i = 0; i < guids.Length; i++)
                AssetDatabase.LoadAssetAtPath<Shader>(AssetDatabase.GUIDToAssetPath(guids[i]));

            return Shader.Find("TextMeshPro/Distance Field") != null
                || Shader.Find("TextMeshPro/Mobile/Distance Field") != null;
        }

        static string FindTmpEssentialsPackage()
        {
            var roots = new List<string>();
            UnityEditor.PackageManager.PackageInfo[] packages = UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages();
            for (int i = 0; i < packages.Length; i++)
            {
                UnityEditor.PackageManager.PackageInfo package = packages[i];
                if (package != null && package.name == "com.unity.ugui" && !string.IsNullOrEmpty(package.resolvedPath))
                    roots.Add(package.resolvedPath);
            }

            if (!string.IsNullOrEmpty(EditorApplication.applicationContentsPath))
            {
                roots.Add(Path.Combine(
                    EditorApplication.applicationContentsPath,
                    "Resources",
                    "PackageManager",
                    "BuiltInPackages",
                    "com.unity.ugui"));
            }

            for (int i = 0; i < roots.Count; i++)
            {
                if (string.IsNullOrEmpty(roots[i]) || !Directory.Exists(roots[i]))
                    continue;

                string[] matches;
                try
                {
                    matches = Directory.GetFiles(roots[i], "*Essential*.unitypackage", SearchOption.AllDirectories);
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("[The Deserter] Could not search " + roots[i] + " for TMP essentials. " + exception.Message);
                    continue;
                }

                for (int m = 0; m < matches.Length; m++)
                {
                    if (Path.GetFileName(matches[m]).IndexOf("TMP", StringComparison.OrdinalIgnoreCase) >= 0)
                        return matches[m];
                }
            }

            return null;
        }

        static Font ResolveUiFont()
        {
            Font builtin = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (builtin != null)
                return builtin;

            return Font.CreateDynamicFontFromOSFont(new[] { "Segoe UI", "Arial", "Liberation Sans" }, 90);
        }

        static TMP_FontAsset EnsureFont()
        {
            TMP_FontAsset existing = FindExistingTmpFont();
            if (existing != null)
                return existing;

            if (!HasDistanceFieldShader())
            {
                Debug.LogWarning(
                    "[The Deserter] TMP_FontAsset.CreateFontAsset needs TextMeshPro/Distance Field. "
                    + "That shader is not in the project until TMP Essential Resources are imported.");
                return null;
            }

            Font source = ResolveUiFont();
            if (source == null)
                return null;

            TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(
                source,
                90,
                9,
                UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA,
                1024,
                1024,
                TMPro.AtlasPopulationMode.Dynamic,
                true);
            if (fontAsset == null)
            {
                Debug.LogWarning("[The Deserter] TMP_FontAsset.CreateFontAsset returned null.");
                return null;
            }

            fontAsset.name = "IntroCaptionSDF";
            if (fontAsset.material == null || fontAsset.atlasTextures == null || fontAsset.atlasTextures.Length == 0)
            {
                Debug.LogWarning("[The Deserter] TextMesh Pro did not create a caption font atlas.");
                UnityEngine.Object.DestroyImmediate(fontAsset);
                return null;
            }

            try
            {
                fontAsset.TryAddCharacters(PrintableAscii(), out string missing);
                if (!string.IsNullOrEmpty(missing))
                    Debug.LogWarning("[The Deserter] Caption font is missing glyphs: " + missing);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[The Deserter] Caption glyphs will be added on first use. " + exception.Message);
            }

            AssetDatabase.CreateAsset(fontAsset, FontPath);
            if (fontAsset.atlasTextures != null)
            {
                for (int i = 0; i < fontAsset.atlasTextures.Length; i++)
                {
                    Texture2D atlas = fontAsset.atlasTextures[i];
                    if (atlas == null || AssetDatabase.Contains(atlas))
                        continue;

                    atlas.name = fontAsset.name + " Atlas " + i;
                    atlas.hideFlags = HideFlags.None;
                    AssetDatabase.AddObjectToAsset(atlas, fontAsset);
                }
            }

            if (fontAsset.material != null && !AssetDatabase.Contains(fontAsset.material))
            {
                fontAsset.material.name = fontAsset.name + " Material";
                fontAsset.material.hideFlags = HideFlags.None;
                AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
            }

            EditorUtility.SetDirty(fontAsset);
            AssetDatabase.SaveAssets();
            return fontAsset;
        }

        static string PrintableAscii()
        {
            var builder = new StringBuilder(95);
            for (int code = 32; code <= 126; code++)
                builder.Append((char)code);
            return builder.ToString();
        }

        static Sprite LoadOrCreateWhiteSprite()
        {
            string assetPath = PlaceholderFolder + "/UiWhite.png";
            string absolute = Path.Combine(Directory.GetParent(Application.dataPath).FullName, assetPath);
            if (!File.Exists(absolute))
                return WriteSprite(assetPath, IntroPlaceholderPainter.PaintWhitePng(), true);

            return LoadArtSprite(assetPath, true);
        }

        static Sprite LoadArtSprite(string assetPath, bool pointFilter)
        {
            if (AssetImporter.GetAtPath(assetPath) == null)
            {
                throw new InvalidOperationException(
                    "Missing intro art at " + assetPath + ". The stills ship in Assets/Art/Intro.");
            }

            ApplySpriteImporter(assetPath, pointFilter);
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (sprite == null)
                throw new InvalidOperationException("Unity did not import a sprite at " + assetPath);

            return sprite;
        }

        static Sprite LoadArtSprite(string assetPath)
        {
            return LoadArtSprite(assetPath, false);
        }

        static Sprite WriteSprite(string assetPath, byte[] png, bool pointFilter)
        {
            string absolute = Path.Combine(Directory.GetParent(Application.dataPath).FullName, assetPath);
            Directory.CreateDirectory(Path.GetDirectoryName(absolute));
            File.WriteAllBytes(absolute, png);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            ApplySpriteImporter(assetPath, pointFilter);
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        static void ApplySpriteImporter(string assetPath, bool pointFilter)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
                return;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.sRGBTexture = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = pointFilter ? FilterMode.Point : FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 2048;
            importer.isReadable = false;
            importer.spritePixelsPerUnit = 100f;

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMode = (int)SpriteImportMode.Single;
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteExtrude = 0;
            settings.spriteGenerateFallbackPhysicsShape = false;
            settings.spriteAlignment = (int)SpriteAlignment.Center;
            settings.spritePivot = new Vector2(0.5f, 0.5f);
            settings.mipmapEnabled = false;
            settings.alphaIsTransparency = true;
            settings.readable = false;
            settings.filterMode = pointFilter ? FilterMode.Point : FilterMode.Bilinear;
            settings.wrapMode = TextureWrapMode.Clamp;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }

        static void EnsureFolder(string assetPath)
        {
            if (AssetDatabase.IsValidFolder(assetPath))
                return;

            string parent = Path.GetDirectoryName(assetPath).Replace('\\', '/');
            string name = Path.GetFileName(assetPath);
            if (!AssetDatabase.IsValidFolder(parent))
                EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }

        sealed class BuiltCaption
        {
            public TMP_Text TextMesh;
            public Text UiText;

            public RectTransform Rect
            {
                get { return TextMesh != null ? TextMesh.rectTransform : UiText.rectTransform; }
            }

            public float characterSpacing
            {
                set
                {
                    if (TextMesh != null)
                        TextMesh.characterSpacing = value;
                }
            }
        }
    }
}
