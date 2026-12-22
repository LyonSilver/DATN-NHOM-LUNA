using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ChaosCard.EditorTools
{
    /// <summary>Builds an editable Events scene and connects the existing Lobby button in Edit Mode.</summary>
    public static class EventsSceneInstaller
    {
        private const string LobbyPath = "Assets/Scenes/ChaosCardLobbyScene.unity";
        private const string EventsPath = "Assets/Scenes/Events.unity";
        private const string BackgroundPath = "Assets/AssetGame/UI_N/UI_Update/background-minigame.png";
        private const string FramePath = "Assets/AssetGame/ART/Panels/Main_Dark.png";
        private const string CardPath = "Assets/AssetGame/UI_N/Khung giao diện fantasy vàng xanh tinh xảo.png";
        private const string SnowflakePath = "Assets/AssetGame/UI_N/Snowflake_Crystal.png";
        private const string CoinPath = "Assets/AssetGame/Sprites/GUI Shop/GildedFantasyUIKit_Lite/Coins/coin_icon.png";
        private const string GemPath = "Assets/AssetGame/Sprites/GUI Shop/GildedFantasyUIKit_Lite/Icons/192/icon_gem.png";
        private const string GoldButtonPath = "Assets/AssetGame/Sprites/GUI Shop/GildedFantasyUIKit_Lite/Buttons/button_gold_normal.png";
        private const string GoldHoverPath = "Assets/AssetGame/Sprites/GUI Shop/GildedFantasyUIKit_Lite/Buttons/button_gold_hover.png";
        private const string GoldPressedPath = "Assets/AssetGame/Sprites/GUI Shop/GildedFantasyUIKit_Lite/Buttons/button_gold_pressed.png";
        private const string GoldDisabledPath = "Assets/AssetGame/Sprites/GUI Shop/GildedFantasyUIKit_Lite/Buttons/button_gold_disabled.png";
        private const string WineButtonPath = "Assets/AssetGame/Sprites/GUI Shop/GildedFantasyUIKit_Lite/Buttons/button_wine_normal.png";

        [MenuItem("Chaos Card/Game Completion/Install Events Hub")]
        public static void Install()
        {
            Scene lobby = GetLobbyScene();
            if (!lobby.IsValid() || !lobby.isLoaded)
            {
                EditorUtility.DisplayDialog("Events Hub", "Could not open ChaosCardLobbyScene.", "OK");
                return;
            }

            Canvas lobbyCanvas = FindInScene<Canvas>(lobby, "LobbyCanvas");
            Transform eventsButtonTransform = lobbyCanvas != null
                ? lobbyCanvas.transform.Find("Lobby Shortcuts/Btn_Events") : null;
            Button eventsButton = eventsButtonTransform ? eventsButtonTransform.GetComponent<Button>() : null;
            if (lobbyCanvas == null || eventsButton == null)
            {
                EditorUtility.DisplayDialog("Events Hub", "Btn_Events was not found under LobbyCanvas/Lobby Shortcuts.", "OK");
                return;
            }

            bool sceneWasLoaded = SceneManager.GetSceneByPath(EventsPath).isLoaded;
            Scene eventsScene = GetOrCreateEventsScene();
            if (!eventsScene.IsValid())
            {
                EditorUtility.DisplayDialog("Events Hub", "Could not create or open Events.unity.", "OK");
                return;
            }

            Canvas eventsCanvas = FindInScene<Canvas>(eventsScene, "EventsCanvas");
            EventsSceneController controller = eventsCanvas != null
                ? eventsCanvas.GetComponent<EventsSceneController>() : null;
            if (controller == null)
                controller = CreateEventsUI(eventsScene, lobby);
            else
                WireExistingEventsUI(controller, eventsScene);

            UIWinterBorderSnow winterSnow = ImproveExistingEventsUI(eventsScene);
            var controllerSerialized = new SerializedObject(controller);
            SetObject(controllerSerialized, "winterBorderSnow", winterSnow);
            controllerSerialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(controller);

            LobbyEventsButtonController lobbyController = lobbyCanvas.GetComponent<LobbyEventsButtonController>();
            if (lobbyController == null)
                lobbyController = Undo.AddComponent<LobbyEventsButtonController>(lobbyCanvas.gameObject);
            var lobbySerialized = new SerializedObject(lobbyController);
            lobbySerialized.FindProperty("eventsButton").objectReferenceValue = eventsButton;
            lobbySerialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(lobbyController);

            EnsureEventsCamera(eventsScene);

            EditorSceneManager.MarkSceneDirty(eventsScene);
            EditorSceneManager.SaveScene(eventsScene, EventsPath);
            EditorSceneManager.MarkSceneDirty(lobby);
            EditorSceneManager.SaveScene(lobby);
            AddSceneToBuildSettings();

            if (SceneManager.GetSceneByPath(LobbyPath).IsValid())
                SceneManager.SetActiveScene(SceneManager.GetSceneByPath(LobbyPath));
            if (!sceneWasLoaded && eventsScene.isLoaded)
                EditorSceneManager.CloseScene(eventsScene, true);

            Debug.Log("[Events Hub] Saved Events.unity with serialized daily trial and Winter Star Festival UI, linked Btn_Events, and added the scene to Build Settings.");
        }

        private static Scene GetLobbyScene()
        {
            Scene lobby = SceneManager.GetSceneByPath(LobbyPath);
            if (!lobby.IsValid() || !lobby.isLoaded)
                lobby = EditorSceneManager.OpenScene(LobbyPath, OpenSceneMode.Additive);
            return lobby;
        }

        private static Scene GetOrCreateEventsScene()
        {
            Scene eventsScene = SceneManager.GetSceneByPath(EventsPath);
            if (eventsScene.IsValid() && eventsScene.isLoaded) return eventsScene;
            if (System.IO.File.Exists(EventsPath))
                return EditorSceneManager.OpenScene(EventsPath, OpenSceneMode.Additive);

            eventsScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            eventsScene.name = "Events";
            return eventsScene;
        }

        private static EventsSceneController CreateEventsUI(Scene eventsScene, Scene lobby)
        {
            Scene previousActive = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(eventsScene);

            GameObject canvasObject = new GameObject("EventsCanvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            Undo.RegisterCreatedObjectUndo(canvasObject, "Create Events Canvas");
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 15;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            // The wide page is authored at 1920x1080. Width matching preserves
            // side margins on 4:3 and narrow landscape screens.
            scaler.matchWidthOrHeight = 0f;

            Sprite backgroundSprite = LoadSprite(BackgroundPath);
            Sprite frameSprite = LoadSprite(FramePath);
            Sprite cardSprite = LoadSprite(CardPath);
            Sprite snowflakeSprite = LoadSprite(SnowflakePath);
            Sprite coinSprite = LoadSprite(CoinPath);
            Sprite gemSprite = LoadSprite(GemPath);
            Sprite goldButton = LoadSprite(GoldButtonPath);
            Sprite goldHover = LoadSprite(GoldHoverPath);
            Sprite goldPressed = LoadSprite(GoldPressedPath);
            Sprite goldDisabled = LoadSprite(GoldDisabledPath);
            Sprite wineButton = LoadSprite(WineButtonPath);

            Image background = CreateImage(canvas.transform, "Fantasy Winter Background", Vector2.zero, Vector2.zero,
                new Vector2(1920f, 1080f), backgroundSprite, false);
            Stretch(background.rectTransform);
            background.color = new Color(0.72f, 0.82f, 1f, 0.52f);

            Image shade = CreateImage(canvas.transform, "Purple Frost Overlay", Vector2.zero, Vector2.zero,
                Vector2.zero, null, false);
            Stretch(shade.rectTransform);
            shade.color = new Color(0.07f, 0.03f, 0.16f, 0.35f);
            shade.raycastTarget = false;

            Image mainFrame = CreateImage(canvas.transform, "Events Main Frame", Vector2.zero, Vector2.zero,
                new Vector2(1770f, 910f), frameSprite, false);
            mainFrame.preserveAspect = false;

            TMP_Text title = CreateText(mainFrame.transform, "Events Title", "EVENTS", new Vector2(0f, 397f),
                new Vector2(600f, 72f), 46f, new Color32(255, 222, 151, 255), TextAlignmentOptions.Center, false);
            title.fontStyle = FontStyles.Bold;
            TMP_Text subtitle = CreateText(mainFrame.transform, "Events Subtitle", "Trials, rewards and the Winter Star Festival",
                new Vector2(0f, 350f), new Vector2(980f, 36f), 19f, new Color32(239, 231, 255, 255), TextAlignmentOptions.Center, false);

            Button backButton = CreateButton(mainFrame.transform, "Btn_BackToLobby", new Vector2(180f, 64f),
                new Vector2(-745f, 398f), wineButton, wineButton, wineButton, goldDisabled);
            TMP_Text backLabel = CreateText(backButton.transform, "Label", "BACK TO LOBBY", Vector2.zero,
                new Vector2(160f, 42f), 15f, new Color32(255, 247, 224, 255), TextAlignmentOptions.Center, false);
            backLabel.fontStyle = FontStyles.Bold;

            TMP_Text accountLabel = CreateText(mainFrame.transform, "Account Binding", "ACCOUNT",
                new Vector2(680f, 398f), new Vector2(410f, 34f), 16f,
                new Color32(180, 229, 255, 255), TextAlignmentOptions.Right, false);
            accountLabel.fontStyle = FontStyles.Bold;

            Image dailyPanel = CreateImage(mainFrame.transform, "Daily Trial Panel", new Vector2(760f, 650f),
                new Vector2(-405f, -5f), cardSprite, false);
            dailyPanel.color = new Color(0.87f, 0.93f, 1f, 0.94f);
            Image winterPanel = CreateImage(mainFrame.transform, "Winter Festival Panel", new Vector2(760f, 650f),
                new Vector2(405f, -5f), cardSprite, false);
            winterPanel.color = new Color(0.82f, 0.91f, 1f, 0.98f);

            TMP_Text challengeHeader = CreateText(dailyPanel.transform, "Challenge Header", "TODAY'S TRIAL",
                new Vector2(0f, 264f), new Vector2(650f, 48f), 29f,
                new Color32(255, 224, 151, 255), TextAlignmentOptions.Center, false);
            challengeHeader.fontStyle = FontStyles.Bold;
            TMP_Text featuredStage = CreateText(dailyPanel.transform, "Featured Island", "PURPLE MIST FOREST",
                new Vector2(0f, 188f), new Vector2(650f, 54f), 32f,
                new Color32(255, 247, 222, 255), TextAlignmentOptions.Center, false);
            featuredStage.fontStyle = FontStyles.Bold;
            TMP_Text challengeRules = CreateText(dailyPanel.transform, "Challenge Rules",
                "Win on Normal with all 3 stars.\nUse at most one healing effect.",
                new Vector2(0f, 104f), new Vector2(630f, 88f), 20f,
                new Color32(245, 238, 255, 255), TextAlignmentOptions.Center, true);
            TMP_Text challengeReward = CreateText(dailyPanel.transform, "Challenge Reward", "REWARD · +75 COINS · +1 WINTER STAR",
                new Vector2(0f, 20f), new Vector2(650f, 40f), 18f,
                new Color32(255, 222, 137, 255), TextAlignmentOptions.Center, false);
            challengeReward.fontStyle = FontStyles.Bold;
            TMP_Text challengeStatus = CreateText(dailyPanel.transform, "Challenge Status", "One reward per account each event day.",
                new Vector2(0f, -60f), new Vector2(650f, 45f), 16f,
                new Color32(221, 226, 242, 255), TextAlignmentOptions.Center, true);
            TMP_Text challengeCountdown = CreateText(dailyPanel.transform, "Challenge Countdown", "NEXT TRIAL IN 00:00:00 · 13:00 ICT",
                new Vector2(0f, -111f), new Vector2(650f, 34f), 14f,
                new Color32(195, 206, 236, 255), TextAlignmentOptions.Center, false);

            Image coinIcon = CreateImage(dailyPanel.transform, "Reward Coin Icon", new Vector2(34f, 34f),
                new Vector2(-152f, -166f), coinSprite, false);
            coinIcon.preserveAspect = true;
            Image snowIcon = CreateImage(dailyPanel.transform, "Reward Winter Star Icon", new Vector2(34f, 34f),
                new Vector2(152f, -166f), snowflakeSprite, false);
            snowIcon.preserveAspect = true;

            Button startButton = CreateButton(dailyPanel.transform, "Btn_StartDailyChallenge", new Vector2(390f, 82f),
                new Vector2(0f, -250f), goldButton, goldHover, goldPressed, goldDisabled);
            TMP_Text startLabel = CreateText(startButton.transform, "Label", "ENTER TRIAL", Vector2.zero,
                new Vector2(345f, 47f), 22f, new Color32(255, 249, 229, 255), TextAlignmentOptions.Center, false);
            startLabel.fontStyle = FontStyles.Bold;

            TMP_Text winterHeader = CreateText(winterPanel.transform, "Winter Header", "WINTER STAR FESTIVAL",
                new Vector2(0f, 264f), new Vector2(680f, 48f), 29f,
                new Color32(255, 224, 151, 255), TextAlignmentOptions.Center, false);
            winterHeader.fontStyle = FontStyles.Bold;
            TMP_Text winterDescription = CreateText(winterPanel.transform, "Winter Description",
                "Earn 7 Winter Stars by completing daily trials.\nEach completed trial grants one star.",
                new Vector2(0f, 185f), new Vector2(650f, 76f), 18f,
                new Color32(245, 239, 255, 255), TextAlignmentOptions.Center, true);
            TMP_Text winterProgress = CreateText(winterPanel.transform, "Winter Progress", "WINTER STARS 0/7",
                new Vector2(0f, 104f), new Vector2(560f, 38f), 20f,
                new Color32(182, 231, 255, 255), TextAlignmentOptions.Center, false);
            winterProgress.fontStyle = FontStyles.Bold;

            var starIcons = new Image[7];
            for (int i = 0; i < starIcons.Length; i++)
            {
                float x = (i - 3) * 72f;
                Image slot = CreateImage(winterPanel.transform, "Winter Star " + (i + 1).ToString("00"),
                    new Vector2(54f, 54f), new Vector2(x, 36f), snowflakeSprite, false);
                slot.preserveAspect = true;
                slot.color = new Color(0.62f, 0.7f, 0.88f, 0.72f);
                var outline = slot.gameObject.AddComponent<Outline>();
                outline.effectColor = new Color32(141, 222, 255, 180);
                outline.effectDistance = new Vector2(2f, -2f);
                starIcons[i] = slot;
            }

            TMP_Text winterStatus = CreateText(winterPanel.transform, "Winter Status", "Chest unlocks at 7 Winter Stars.",
                new Vector2(0f, -36f), new Vector2(650f, 46f), 17f,
                new Color32(239, 231, 255, 255), TextAlignmentOptions.Center, true);

            Image chestRewardBack = CreateImage(winterPanel.transform, "Winter Chest Reward", new Vector2(510f, 85f),
                new Vector2(0f, -135f), frameSprite, false);
            chestRewardBack.color = new Color(0.72f, 0.84f, 1f, 0.76f);
            Image chestCoinIcon = CreateImage(chestRewardBack.transform, "Chest Coin Icon", new Vector2(34f, 34f),
                new Vector2(-150f, 0f), coinSprite, false);
            chestCoinIcon.preserveAspect = true;
            Image chestGemIcon = CreateImage(chestRewardBack.transform, "Chest Gem Icon", new Vector2(34f, 34f),
                new Vector2(105f, 0f), gemSprite, false);
            chestGemIcon.preserveAspect = true;
            TMP_Text chestRewardLabel = CreateText(chestRewardBack.transform, "Chest Reward Label",
                "+250 COIN   ·   +3 GEM", new Vector2(15f, 0f), new Vector2(380f, 40f), 19f,
                new Color32(255, 228, 158, 255), TextAlignmentOptions.Center, false);
            chestRewardLabel.fontStyle = FontStyles.Bold;

            Button claimWinterButton = CreateButton(winterPanel.transform, "Btn_ClaimWinterChest", new Vector2(390f, 78f),
                new Vector2(0f, -245f), goldButton, goldHover, goldPressed, goldDisabled);
            TMP_Text claimWinterLabel = CreateText(claimWinterButton.transform, "Label", "CLAIM WINTER CHEST",
                Vector2.zero, new Vector2(350f, 44f), 19f, new Color32(255, 249, 229, 255), TextAlignmentOptions.Center, false);
            claimWinterLabel.fontStyle = FontStyles.Bold;

            TMP_Text feedback = CreateText(mainFrame.transform, "Events Feedback", "", new Vector2(0f, -395f),
                new Vector2(1100f, 34f), 15f, new Color32(255, 225, 151, 255), TextAlignmentOptions.Center, false);

            EventSystem existingEventSystem = FindInScene<EventSystem>(lobby, "EventSystem");
            if (existingEventSystem != null)
            {
                GameObject eventSystemCopy = Object.Instantiate(existingEventSystem.gameObject);
                eventSystemCopy.name = "EventSystem";
                SceneManager.MoveGameObjectToScene(eventSystemCopy, eventsScene);
                Undo.RegisterCreatedObjectUndo(eventSystemCopy, "Copy Lobby EventSystem");
            }
            else
            {
                var eventSystemObject = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                Undo.RegisterCreatedObjectUndo(eventSystemObject, "Create Events EventSystem");
                SceneManager.MoveGameObjectToScene(eventSystemObject, eventsScene);
            }

            EventsSceneController controller = Undo.AddComponent<EventsSceneController>(canvasObject);
            StageData[] stageAssets = LoadChallengeStages();
            var serialized = new SerializedObject(controller);
            SetObjectArray(serialized, "challengeStages", stageAssets);
            SetObject(serialized, "pageTitleLabel", title);
            SetObject(serialized, "pageSubtitleLabel", subtitle);
            SetObject(serialized, "challengeHeader", challengeHeader);
            SetObject(serialized, "featuredStageLabel", featuredStage);
            SetObject(serialized, "challengeRulesLabel", challengeRules);
            SetObject(serialized, "challengeRewardLabel", challengeReward);
            SetObject(serialized, "challengeStatusLabel", challengeStatus);
            SetObject(serialized, "challengeCountdownLabel", challengeCountdown);
            SetObject(serialized, "startChallengeButton", startButton);
            SetObject(serialized, "startChallengeButtonLabel", startLabel);
            SetObject(serialized, "winterHeader", winterHeader);
            SetObject(serialized, "winterDescriptionLabel", winterDescription);
            SetObject(serialized, "winterProgressLabel", winterProgress);
            SetObject(serialized, "winterStatusLabel", winterStatus);
            SetObjectArray(serialized, "winterStarIcons", starIcons);
            SetObject(serialized, "winterStarLitSprite", snowflakeSprite);
            SetObject(serialized, "winterStarDimSprite", snowflakeSprite);
            SetObject(serialized, "claimWinterChestButton", claimWinterButton);
            SetObject(serialized, "claimWinterChestButtonLabel", claimWinterLabel);
            SetObject(serialized, "accountLabel", accountLabel);
            SetObject(serialized, "pageFeedbackLabel", feedback);
            SetObject(serialized, "backButton", backButton);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(controller);

            if (previousActive.IsValid() && previousActive.isLoaded)
                SceneManager.SetActiveScene(previousActive);
            return controller;
        }

        private static void WireExistingEventsUI(EventsSceneController controller, Scene scene)
        {
            var serialized = new SerializedObject(controller);
            StageData[] stageAssets = LoadChallengeStages();
            SetObjectArray(serialized, "challengeStages", stageAssets);
            TMP_Text rules = serialized.FindProperty("challengeRulesLabel")?.objectReferenceValue as TMP_Text;
            if (rules != null)
            {
                rules.text = "Win on Normal with all 3 stars.\nUse at most one healing effect.";
                EditorUtility.SetDirty(rules);
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(controller);
        }

        private static UIWinterBorderSnow ImproveExistingEventsUI(Scene scene)
        {
            RectTransform mainFrame = FindInScene<RectTransform>(scene, "Events Main Frame");
            if (!mainFrame)
            {
                Debug.LogError("[Events Hub] Could not find Events Main Frame in loaded Events scene.");
                return null;
            }

            Transform daily = mainFrame.Find("Daily Trial Panel");
            Transform winter = mainFrame.Find("Winter Festival Panel");
            Debug.Log($"[Events Hub] Retuning panels. Daily={daily != null}, Winter={winter != null}.");
            StyleEventPanel(mainFrame, "Daily Trial Panel", new Vector2(-410f, -5f));
            StyleEventPanel(mainFrame, "Winter Festival Panel", new Vector2(410f, -5f));

            Transform existingSnow = mainFrame.Find("Events Winter Snow Border");
            if (existingSnow) Undo.DestroyObjectImmediate(existingSnow.gameObject);

            Sprite snowflakeSprite = LoadSprite(SnowflakePath);
            var snowRootObject = new GameObject("Events Winter Snow Border", typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(snowRootObject, "Create Winter Border Snow");
            RectTransform snowRoot = snowRootObject.GetComponent<RectTransform>();
            snowRoot.SetParent(mainFrame, false);
            snowRoot.anchorMin = snowRoot.anchorMax = new Vector2(0.5f, 0.5f);
            snowRoot.pivot = new Vector2(0.5f, 0.5f);
            snowRoot.anchoredPosition = Vector2.zero;
            snowRoot.sizeDelta = mainFrame.sizeDelta;

            float[] phases =
            {
                0.023f, 0.053f, 0.083f, 0.247f, 0.277f, 0.307f,
                0.353f, 0.383f, 0.415f, 0.447f, 0.477f,
                0.523f, 0.553f, 0.583f, 0.747f, 0.777f, 0.807f,
                0.854f, 0.883f, 0.915f, 0.947f, 0.977f
            };
            var flakes = new Image[phases.Length];
            for (int i = 0; i < flakes.Length; i++)
            {
                float size = i % 5 == 0 ? 42f : i % 3 == 0 ? 32f : 25f;
                Image flake = CreateImage(snowRoot, "Border Snowflake " + (i + 1).ToString("00"),
                    new Vector2(size, size), Vector2.zero, snowflakeSprite, false);
                flake.preserveAspect = true;
                flake.color = new Color32(191, 237, 255, 235);
                float phase = phases[i];
                float halfWidth = mainFrame.rect.width * 0.5f - 30f;
                float halfTop = mainFrame.rect.height * 0.5f - 68f;
                float halfBottom = mainFrame.rect.height * 0.5f - 30f;
                flake.rectTransform.anchoredPosition = GetBorderPoint(phase, halfWidth, halfTop, halfBottom);
                flakes[i] = flake;
            }
            snowRoot.SetAsLastSibling();

            UIWinterBorderSnow snow = Undo.AddComponent<UIWinterBorderSnow>(snowRootObject);
            var snowSerialized = new SerializedObject(snow);
            SetObject(snowSerialized, "frameBounds", mainFrame);
            SetObjectArray(snowSerialized, "flakes", flakes);
            SerializedProperty phaseProperty = snowSerialized.FindProperty("perimeterPositions");
            phaseProperty.arraySize = phases.Length;
            for (int i = 0; i < phases.Length; i++)
                phaseProperty.GetArrayElementAtIndex(i).floatValue = phases[i];
            snowSerialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(snow);
            EditorSceneManager.MarkSceneDirty(scene);
            return snow;
        }

        private static Vector2 GetBorderPoint(float phase, float halfWidth, float halfTop, float halfBottom)
        {
            float width = halfWidth * 2f;
            float height = halfTop + halfBottom;
            float distance = Mathf.Repeat(phase, 1f) * (2f * (width + height));
            if (distance < width) return new Vector2(-halfWidth + distance, -halfBottom);
            distance -= width;
            if (distance < height) return new Vector2(halfWidth, -halfBottom + distance);
            distance -= height;
            if (distance < width) return new Vector2(halfWidth - distance, halfTop);
            distance -= width;
            return new Vector2(-halfWidth, halfTop - distance);
        }

        private static void StyleEventPanel(RectTransform mainFrame, string objectName, Vector2 position)
        {
            Transform panelTransform = mainFrame.Find(objectName);
            if (!panelTransform) return;
            RectTransform rect = panelTransform as RectTransform;
            if (!rect) return;

            Undo.RecordObject(rect, "Resize Events Panel");
            rect.sizeDelta = new Vector2(790f, 650f);
            rect.anchoredPosition = position;
            EditorUtility.SetDirty(rect);
            Image panel = panelTransform.GetComponent<Image>();
            if (panel)
            {
                Undo.RecordObject(panel, "Restyle Events Panel");
                panel.sprite = null;
                panel.type = Image.Type.Simple;
                panel.preserveAspect = false;
                panel.color = new Color32(18, 27, 55, 250);
                panel.raycastTarget = false;
                Outline outer = panel.GetComponent<Outline>();
                if (!outer) outer = Undo.AddComponent<Outline>(panel.gameObject);
                outer.effectColor = new Color32(230, 183, 81, 235);
                outer.effectDistance = new Vector2(3f, -3f);
                Shadow shadow = panel.GetComponent<Shadow>();
                if (!shadow) shadow = Undo.AddComponent<Shadow>(panel.gameObject);
                shadow.effectColor = new Color(0.02f, 0.01f, 0.09f, 0.72f);
                shadow.effectDistance = new Vector2(0f, -5f);
                EditorUtility.SetDirty(panel);
                EditorUtility.SetDirty(outer);
                EditorUtility.SetDirty(shadow);
            }

            Transform insetTransform = panelTransform.Find("Panel Inner Frost Line");
            if (insetTransform) Undo.DestroyObjectImmediate(insetTransform.gameObject);
            Image inset = CreateImage(panelTransform, "Panel Inner Frost Line", new Vector2(770f, 630f),
                Vector2.zero, null, false);
            inset.color = new Color(1f, 1f, 1f, 0.002f);
            Outline inner = inset.gameObject.AddComponent<Outline>();
            inner.effectColor = new Color32(117, 169, 240, 105);
            inner.effectDistance = new Vector2(1f, -1f);
            inset.transform.SetAsFirstSibling();

            Transform existingHeaderRule = panelTransform.Find("Panel Header Divider");
            if (existingHeaderRule) Undo.DestroyObjectImmediate(existingHeaderRule.gameObject);
            Image headerRule = CreateImage(panelTransform, "Panel Header Divider", new Vector2(235f, 2f),
                new Vector2(0f, 226f), null, false);
            headerRule.color = new Color32(224, 179, 85, 220);
            headerRule.transform.SetSiblingIndex(1);
        }

        private static StageData[] LoadChallengeStages()
        {
            var stages = new List<StageData>();
            for (int i = 1; i <= 6; i++)
            {
                string path = i <= 4
                    ? "Assets/ScriptableObjects/Stages/Stage_0" + i + ".asset"
                    : "Assets/ScriptableObjects/Stages/Stage_0" + i + ".asset";
                StageData stage = AssetDatabase.LoadAssetAtPath<StageData>(path);
                if (stage != null) stages.Add(stage);
            }
            return stages.ToArray();
        }

        private static void AddSceneToBuildSettings()
        {
            EditorBuildSettingsScene[] current = EditorBuildSettings.scenes;
            foreach (EditorBuildSettingsScene scene in current)
                if (scene.path == EventsPath)
                {
                    if (!scene.enabled) scene.enabled = true;
                    EditorBuildSettings.scenes = current;
                    return;
                }

            var updated = new EditorBuildSettingsScene[current.Length + 1];
            current.CopyTo(updated, 0);
            updated[current.Length] = new EditorBuildSettingsScene(EventsPath, true);
            EditorBuildSettings.scenes = updated;
        }

        private static void EnsureEventsCamera(Scene scene)
        {
            if (FindInScene<Camera>(scene, "Events Camera") != null) return;

            var cameraObject = new GameObject("Events Camera", typeof(Camera));
            Undo.RegisterCreatedObjectUndo(cameraObject, "Create Events Camera");
            SceneManager.MoveGameObjectToScene(cameraObject, scene);
            Camera sceneCamera = cameraObject.GetComponent<Camera>();
            sceneCamera.clearFlags = CameraClearFlags.SolidColor;
            sceneCamera.backgroundColor = new Color32(14, 8, 30, 255);
            sceneCamera.orthographic = true;
            sceneCamera.orthographicSize = 5f;
            sceneCamera.cullingMask = 0;
            sceneCamera.depth = -10f;
            cameraObject.tag = "MainCamera";
        }

        private static void SetObject(SerializedObject serialized, string name, Object value)
        {
            SerializedProperty property = serialized.FindProperty(name);
            if (property != null) property.objectReferenceValue = value;
        }

        private static void SetObjectArray(SerializedObject serialized, string name, Object[] values)
        {
            SerializedProperty property = serialized.FindProperty(name);
            if (property == null || !property.isArray) return;
            property.arraySize = values != null ? values.Length : 0;
            for (int i = 0; i < property.arraySize; i++)
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }

        private static void SetObjectArray<T>(SerializedObject serialized, string name, T[] values) where T : Object =>
            SetObjectArray(serialized, name, (Object[])values);

        private static TMP_Text CreateText(Transform parent, string name, string value, Vector2 position,
            Vector2 size, float fontSize, Color color, TextAlignmentOptions alignment, bool wrap)
        {
            RectTransform rect = CreateRect(parent, name, size, position);
            TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.text = value;
            text.font = TMP_Settings.defaultFontAsset;
            text.fontSize = fontSize;
            text.fontSizeMin = Mathf.Max(11f, fontSize - 3f);
            text.fontSizeMax = fontSize;
            text.enableAutoSizing = true;
            text.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;
            text.margin = new Vector4(4f, 2f, 4f, 2f);
            var shadow = rect.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.05f, 0.02f, 0.11f, 0.9f);
            shadow.effectDistance = new Vector2(1.3f, -1.3f);
            return text;
        }

        private static Image CreateImage(Transform parent, string name, Vector2 size, Vector2 position,
            Sprite sprite, bool raycast) => CreateImage(parent, name, size, position, size, sprite, raycast);

        private static Image CreateImage(Transform parent, string name, Vector2 anchoredSize, Vector2 position,
            Vector2 size, Sprite sprite, bool raycast)
        {
            RectTransform rect = CreateRect(parent, name, size, position);
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = sprite != null;
            image.raycastTarget = raycast;
            return image;
        }

        private static Button CreateButton(Transform parent, string name, Vector2 size, Vector2 position,
            Sprite normal, Sprite highlighted, Sprite pressed, Sprite disabled)
        {
            Image image = CreateImage(parent, name, size, position, normal, true);
            image.preserveAspect = true;
            Button button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.SpriteSwap;
            button.spriteState = new SpriteState
            {
                highlightedSprite = highlighted,
                pressedSprite = pressed,
                disabledSprite = disabled
            };
            return button;
        }

        private static RectTransform CreateRect(Transform parent, string name, Vector2 size, Vector2 position)
        {
            var child = new GameObject(name, typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(child, "Create " + name);
            RectTransform rect = child.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            return rect;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static Sprite LoadSprite(string path)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) Debug.LogError("[Events Hub] Could not load sprite: " + path);
            return sprite;
        }

        private static T FindInScene<T>(Scene scene, string objectName) where T : Component
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                T[] components = root.GetComponentsInChildren<T>(true);
                foreach (T component in components)
                    if (component.gameObject.name == objectName) return component;
            }
            return null;
        }
    }
}
