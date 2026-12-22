using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ChaosCard.EditorTools
{
    /// <summary>
    /// One-time Edit Mode installer. It writes the complete, editable panel into
    /// ChaosCardLobbyScene.unity; no UI is generated from Awake/Start/Play mode.
    /// </summary>
    public static class DailyRewardsSceneInstaller
    {
        private const string ScenePath = "Assets/Scenes/ChaosCardLobbyScene.unity";
        private const string MainPanelArt = "Assets/AssetGame/ART/Panels/Main_Dark.png";
        private const string DayCardArt = "Assets/AssetGame/UI_N/Khung giao diện fantasy vàng xanh tinh xảo.png";
        private const string CoinArt = "Assets/AssetGame/Sprites/GUI Shop/GildedFantasyUIKit_Lite/Coins/coin_icon.png";
        private const string GemArt = "Assets/AssetGame/Sprites/GUI Shop/GildedFantasyUIKit_Lite/Icons/192/icon_gem.png";
        private const string GoldButtonArt = "Assets/AssetGame/Sprites/GUI Shop/GildedFantasyUIKit_Lite/Buttons/button_gold_normal.png";
        private const string GoldButtonHoverArt = "Assets/AssetGame/Sprites/GUI Shop/GildedFantasyUIKit_Lite/Buttons/button_gold_hover.png";
        private const string GoldButtonPressedArt = "Assets/AssetGame/Sprites/GUI Shop/GildedFantasyUIKit_Lite/Buttons/button_gold_pressed.png";
        private const string GoldButtonDisabledArt = "Assets/AssetGame/Sprites/GUI Shop/GildedFantasyUIKit_Lite/Buttons/button_gold_disabled.png";
        private const string WineButtonArt = "Assets/AssetGame/Sprites/GUI Shop/GildedFantasyUIKit_Lite/Buttons/button_wine_normal.png";
        private const string CloseButtonArt = "Assets/AssetGame/Sprites/GUI Shop/GildedFantasyUIKit_Lite/UI/button_close.png";

        [MenuItem("Chaos Card/Game Completion/Install Serialized Daily Rewards UI")]
        public static void Install()
        {
            Scene lobby = SceneManager.GetSceneByPath(ScenePath);
            if (!lobby.IsValid() || !lobby.isLoaded)
                lobby = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);

            Canvas canvas = FindInScene<Canvas>(lobby, "LobbyCanvas");
            if (canvas == null)
            {
                EditorUtility.DisplayDialog("Daily Rewards", "LobbyCanvas was not found in ChaosCardLobbyScene.", "OK");
                return;
            }

            Transform existing = canvas.transform.Find("DailyRewardsPanel");
            if (existing != null)
            {
                Sprite panelSprite = LoadSprite(MainPanelArt);
                Sprite badgeSprite = LoadSprite(WineButtonArt);
                Image transparentRootImage = existing.GetComponent<Image>();
                if (transparentRootImage != null && transparentRootImage.sprite == null)
                    Undo.DestroyObjectImmediate(transparentRootImage);
                CanvasRenderer emptyRootRenderer = existing.GetComponent<CanvasRenderer>();
                if (emptyRootRenderer != null)
                    Undo.DestroyObjectImmediate(emptyRootRenderer);

                Transform confirmationCard = existing.Find("RecoveryConfirmOverlay/RecoveryConfirmCard");
                Image confirmationImage = confirmationCard ? confirmationCard.GetComponent<Image>() : null;
                if (confirmationImage != null && confirmationImage.sprite == null)
                {
                    Undo.RecordObject(confirmationImage, "Set daily recovery dialog art");
                    confirmationImage.sprite = panelSprite;
                    confirmationImage.preserveAspect = false;
                    EditorUtility.SetDirty(confirmationImage);
                }

                Transform claimTransform = existing.Find("DailyRewards_Frame/Btn_ClaimDailyReward");
                if (claimTransform)
                    claimTransform.GetComponent<RectTransform>().sizeDelta = new Vector2(420f, 100f);

                Transform badgeTransform = canvas.transform.Find("Lobby Shortcuts/Btn_DailyRewards");
                if (badgeTransform) AddSevenDayBadge(badgeTransform, badgeSprite);

                EditorSceneManager.MarkSceneDirty(lobby);
                EditorSceneManager.SaveScene(lobby);
                Selection.activeGameObject = existing.gameObject;
                Debug.Log("[Daily Rewards] Serialized panel already exists. Removed empty root graphics and refreshed its visible button sizing.", existing);
                return;
            }

            Transform buttonTransform = canvas.transform.Find("Lobby Shortcuts/Btn_DailyRewards");
            Button openButton = buttonTransform ? buttonTransform.GetComponent<Button>() : null;
            if (openButton == null)
            {
                EditorUtility.DisplayDialog("Daily Rewards", "Btn_DailyRewards was not found under LobbyCanvas/Lobby Shortcuts.", "OK");
                return;
            }

            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Install serialized seven-day Daily Rewards UI");

            RectTransform panelRoot = CreateRect(canvas.transform, "DailyRewardsPanel", Vector2.zero, Vector2.zero);
            SetStretch(panelRoot);
            CanvasGroup panelGroup = panelRoot.gameObject.AddComponent<CanvasGroup>();
            panelGroup.alpha = 1f;
            panelGroup.interactable = true;
            panelGroup.blocksRaycasts = true;

            var backdrop = CreateImage(panelRoot, "Backdrop_Dim", Vector2.zero, Vector2.zero);
            SetStretch(backdrop.rectTransform);
            backdrop.color = new Color(0.015f, 0.008f, 0.055f, 0.8f);
            backdrop.raycastTarget = true;

            Sprite mainPanelSprite = LoadSprite(MainPanelArt);
            Sprite cardSprite = LoadSprite(DayCardArt);
            Sprite coinSprite = LoadSprite(CoinArt);
            Sprite gemSprite = LoadSprite(GemArt);
            Sprite goldButton = LoadSprite(GoldButtonArt);
            Sprite goldHover = LoadSprite(GoldButtonHoverArt);
            Sprite goldPressed = LoadSprite(GoldButtonPressedArt);
            Sprite goldDisabled = LoadSprite(GoldButtonDisabledArt);
            Sprite wineButton = LoadSprite(WineButtonArt);
            Sprite closeSprite = LoadSprite(CloseButtonArt);

            var frame = CreateImage(panelRoot, "DailyRewards_Frame", new Vector2(1500f, 820f), Vector2.zero);
            frame.sprite = mainPanelSprite;
            frame.preserveAspect = false;
            frame.raycastTarget = false;

            TMP_Text title = CreateText(frame.transform, "Title_DailyRewards", "7-DAY DAILY REWARDS",
                new Vector2(0f, 338f), new Vector2(630f, 54f), 34f, new Color32(255, 223, 153, 255), TextAlignmentOptions.Center);
            title.fontStyle = FontStyles.Bold;
            TMP_Text subtitle = CreateText(frame.transform, "Subtitle_DailyRewards", "Log in each day to keep your streak and claim Fantasy rewards",
                new Vector2(0f, 293f), new Vector2(850f, 34f), 17f, new Color32(244, 230, 209, 255), TextAlignmentOptions.Center);

            TMP_Text progress = CreateText(frame.transform, "StreakProgress", "STREAK  0/7",
                new Vector2(-480f, 250f), new Vector2(260f, 32f), 18f, new Color32(255, 217, 124, 255), TextAlignmentOptions.Left);
            TMP_Text gems = CreateText(frame.transform, "GemBalance", "GEMS  0",
                new Vector2(470f, 250f), new Vector2(240f, 32f), 18f, new Color32(157, 228, 255, 255), TextAlignmentOptions.Right);
            Image gemBalanceIcon = CreateImage(frame.transform, "GemBalanceIcon", new Vector2(32f, 32f), new Vector2(338f, 250f));
            gemBalanceIcon.sprite = gemSprite;
            gemBalanceIcon.preserveAspect = true;
            gemBalanceIcon.raycastTarget = false;

            RectTransform daysRow = CreateRect(frame.transform, "SevenDayCards", new Vector2(1180f, 280f), new Vector2(0f, 20f));
            var cards = new List<DailyRewardCardVisual>(7);
            for (int i = 0; i < 7; i++)
            {
                int day = i + 1;
                float x = (i - 3) * 166f;
                Image cardBackground = CreateImage(daysRow, "DayCard_" + day.ToString("00"),
                    new Vector2(146f, 232f), new Vector2(x, 0f));
                cardBackground.sprite = cardSprite;
                cardBackground.preserveAspect = false;
                cardBackground.raycastTarget = false;

                TMP_Text dayLabel = CreateText(cardBackground.transform, "DayLabel", "DAY " + day,
                    new Vector2(0f, 86f), new Vector2(118f, 32f), 17f, new Color32(255, 228, 157, 255), TextAlignmentOptions.Center);
                dayLabel.fontStyle = FontStyles.Bold;

                Image coinIcon = CreateImage(cardBackground.transform, "CoinIcon", new Vector2(46f, 46f), new Vector2(0f, 30f));
                coinIcon.sprite = coinSprite;
                coinIcon.preserveAspect = true;
                coinIcon.raycastTarget = false;

                Image gemIcon = CreateImage(cardBackground.transform, "GemIcon", new Vector2(42f, 42f), new Vector2(22f, 30f));
                gemIcon.sprite = gemSprite;
                gemIcon.preserveAspect = true;
                gemIcon.raycastTarget = false;

                TMP_Text amount = CreateText(cardBackground.transform, "RewardAmount", "+100 Coin",
                    new Vector2(0f, -26f), new Vector2(128f, 58f), 17f, new Color32(255, 239, 197, 255), TextAlignmentOptions.Center);
                amount.textWrappingMode = TextWrappingModes.Normal;
                amount.fontStyle = FontStyles.Bold;

                TMP_Text status = CreateText(cardBackground.transform, "DayStatus", "LOCKED",
                    new Vector2(0f, -83f), new Vector2(124f, 30f), 13f, new Color32(185, 192, 208, 255), TextAlignmentOptions.Center);
                status.fontStyle = FontStyles.Bold;

                cards.Add(new DailyRewardCardVisual
                {
                    dayLabel = dayLabel,
                    amountLabel = amount,
                    stateLabel = status,
                    cardBackground = cardBackground,
                    coinIcon = coinIcon,
                    gemIcon = gemIcon
                });
            }

            TMP_Text statusLabel = CreateText(frame.transform, "DailyStatus", "Sign in to claim account-bound rewards.",
                new Vector2(0f, -167f), new Vector2(1000f, 40f), 17f, new Color32(255, 232, 198, 255), TextAlignmentOptions.Center);
            statusLabel.textWrappingMode = TextWrappingModes.Normal;
            TMP_Text timer = CreateText(frame.transform, "DailyResetCountdown", "NEXT RESET  00:00:00  ·  00:00 UTC",
                new Vector2(0f, -210f), new Vector2(920f, 30f), 14f, new Color32(201, 194, 226, 255), TextAlignmentOptions.Center);

            Button claimButton = CreateButton(frame.transform, "Btn_ClaimDailyReward", new Vector2(420f, 100f),
                new Vector2(0f, -300f), goldButton, goldHover, goldPressed, goldDisabled);
            TMP_Text claimText = CreateText(claimButton.transform, "Label", "CLAIM DAY 1",
                Vector2.zero, new Vector2(350f, 50f), 22f, new Color32(255, 249, 231, 255), TextAlignmentOptions.Center);
            claimText.fontStyle = FontStyles.Bold;

            Button closeButton = CreateButton(frame.transform, "Btn_CloseDailyRewards", new Vector2(54f, 54f),
                new Vector2(708f, 353f), closeSprite, closeSprite, closeSprite, closeSprite);

            RectTransform confirmation = CreateRect(panelRoot, "RecoveryConfirmOverlay", Vector2.zero, Vector2.zero);
            SetStretch(confirmation);
            Image confirmationDim = confirmation.gameObject.AddComponent<Image>();
            confirmationDim.color = new Color(0.01f, 0.005f, 0.03f, 0.76f);
            confirmationDim.raycastTarget = true;

            RectTransform confirmCard = CreateRect(confirmation, "RecoveryConfirmCard", new Vector2(620f, 330f), Vector2.zero);
            Image confirmCardImage = confirmCard.gameObject.AddComponent<Image>();
            confirmCardImage.sprite = mainPanelSprite;
            confirmCardImage.color = new Color(0.12f, 0.055f, 0.22f, 1f);
            confirmCardImage.raycastTarget = false;
            var cardOutline = confirmCard.gameObject.AddComponent<Outline>();
            cardOutline.effectColor = new Color32(255, 199, 91, 255);
            cardOutline.effectDistance = new Vector2(3f, -3f);

            TMP_Text confirmTitle = CreateText(confirmCard, "ConfirmTitle", "RESTORE YOUR STREAK?",
                new Vector2(0f, 100f), new Vector2(540f, 52f), 26f, new Color32(255, 224, 151, 255), TextAlignmentOptions.Center);
            confirmTitle.fontStyle = FontStyles.Bold;
            TMP_Text confirmMessage = CreateText(confirmCard, "ConfirmMessage", "Spend 10 Gems to keep your streak.",
                new Vector2(0f, 25f), new Vector2(540f, 100f), 18f, new Color32(248, 240, 255, 255), TextAlignmentOptions.Center);
            confirmMessage.textWrappingMode = TextWrappingModes.Normal;

            Button confirmButton = CreateButton(confirmCard, "Btn_ConfirmRecovery", new Vector2(250f, 62f),
                new Vector2(-145f, -105f), goldButton, goldHover, goldPressed, goldDisabled);
            TMP_Text confirmButtonText = CreateText(confirmButton.transform, "Label", "SPEND 10 GEMS",
                Vector2.zero, new Vector2(225f, 42f), 16f, new Color32(255, 249, 231, 255), TextAlignmentOptions.Center);
            confirmButtonText.fontStyle = FontStyles.Bold;

            Button cancelButton = CreateButton(confirmCard, "Btn_CancelRecovery", new Vector2(250f, 62f),
                new Vector2(145f, -105f), wineButton, wineButton, wineButton, wineButton);
            TMP_Text cancelButtonText = CreateText(cancelButton.transform, "Label", "CANCEL",
                Vector2.zero, new Vector2(225f, 42f), 17f, new Color32(255, 249, 231, 255), TextAlignmentOptions.Center);
            cancelButtonText.fontStyle = FontStyles.Bold;
            confirmation.gameObject.SetActive(false);

            DailyRewardsPanelController controller = canvas.GetComponent<DailyRewardsPanelController>();
            if (controller == null) controller = Undo.AddComponent<DailyRewardsPanelController>(canvas.gameObject);
            controller.openButton = openButton;
            controller.panelRoot = panelRoot.gameObject;
            controller.closeButton = closeButton;
            controller.claimButton = claimButton;
            controller.titleLabel = title;
            controller.subtitleLabel = subtitle;
            controller.progressLabel = progress;
            controller.gemBalanceLabel = gems;
            controller.statusLabel = statusLabel;
            controller.timerLabel = timer;
            controller.claimButtonLabel = claimText;
            controller.dayCards = cards.ToArray();
            controller.recoveryConfirmRoot = confirmation.gameObject;
            controller.recoveryConfirmTitle = confirmTitle;
            controller.recoveryConfirmMessage = confirmMessage;
            controller.recoveryConfirmButtonLabel = confirmButtonText;
            controller.recoveryConfirmButton = confirmButton;
            controller.recoveryCancelButton = cancelButton;
            EditorUtility.SetDirty(controller);

            AddSevenDayBadge(buttonTransform, wineButton);
            panelRoot.gameObject.SetActive(false);
            panelRoot.SetAsLastSibling();
            Undo.CollapseUndoOperations(undoGroup);
            EditorSceneManager.MarkSceneDirty(lobby);
            EditorSceneManager.SaveScene(lobby);
            Selection.activeGameObject = panelRoot.gameObject;

            Debug.Log("[Daily Rewards] Saved seven-day UI into ChaosCardLobbyScene. All panel and card objects are serialized under LobbyCanvas/DailyRewardsPanel.", panelRoot);
        }

        private static void AddSevenDayBadge(Transform button, Sprite badgeSprite)
        {
            Transform badge = button.Find("DailyBadge_7Days");
            RectTransform rect = badge as RectTransform;
            if (rect == null)
                rect = CreateRect(button, "DailyBadge_7Days", new Vector2(72f, 28f), new Vector2(0f, -44f));
            Image image = rect.GetComponent<Image>();
            if (image == null) image = Undo.AddComponent<Image>(rect.gameObject);
            Undo.RecordObject(image, "Set seven-day badge art");
            image.sprite = badgeSprite;
            image.color = new Color(0.12f, 0.04f, 0.24f, 0.94f);
            image.raycastTarget = false;
            Outline outline = rect.GetComponent<Outline>();
            if (outline == null) outline = Undo.AddComponent<Outline>(rect.gameObject);
            outline.effectColor = new Color32(255, 197, 83, 255);
            outline.effectDistance = new Vector2(1f, -1f);
            Transform labelTransform = rect.Find("Label");
            TMP_Text label = labelTransform ? labelTransform.GetComponent<TMP_Text>() : null;
            if (label == null)
                label = CreateText(rect, "Label", "7 DAY", Vector2.zero, new Vector2(68f, 25f),
                    12f, new Color32(255, 232, 170, 255), TextAlignmentOptions.Center);
            label.fontStyle = FontStyles.Bold;
            EditorUtility.SetDirty(image);
            EditorUtility.SetDirty(outline);
            EditorUtility.SetDirty(label);
        }

        private static Button CreateButton(Transform parent, string name, Vector2 size, Vector2 position,
            Sprite normal, Sprite highlighted, Sprite pressed, Sprite disabled)
        {
            RectTransform rect = CreateRect(parent, name, size, position);
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = normal;
            image.preserveAspect = true;
            image.raycastTarget = true;
            Button button = rect.gameObject.AddComponent<Button>();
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

        private static TMP_Text CreateText(Transform parent, string name, string value, Vector2 position,
            Vector2 size, float fontSize, Color color, TextAlignmentOptions alignment)
        {
            RectTransform rect = CreateRect(parent, name, size, position);
            TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.text = value;
            text.font = TMP_Settings.defaultFontAsset;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.enableAutoSizing = true;
            text.fontSizeMin = Mathf.Max(10f, fontSize - 3f);
            text.fontSizeMax = fontSize;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.raycastTarget = false;
            text.margin = new Vector4(3f, 1f, 3f, 1f);
            var shadow = rect.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.04f, 0.015f, 0.07f, 0.9f);
            shadow.effectDistance = new Vector2(1.2f, -1.2f);
            return text;
        }

        private static Image CreateImage(Transform parent, string name, Vector2 size, Vector2 position)
        {
            RectTransform rect = CreateRect(parent, name, size, position);
            Image image = rect.gameObject.AddComponent<Image>();
            image.raycastTarget = false;
            return image;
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

        private static void SetStretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.pivot = new Vector2(0.5f, 0.5f);
        }

        private static Sprite LoadSprite(string path)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null)
                Debug.LogError("[Daily Rewards] Could not load UI sprite: " + path);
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
