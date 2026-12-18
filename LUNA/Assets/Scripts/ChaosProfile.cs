using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosMiniProfile
{
    public class ChaosProfile : MonoBehaviour
    {
        private const int MaxPlayerNameLength = 16;
        public Image avatar, frame, popupAvatar, popupFrame, expBar;
        public TMP_Text playerName, levelText, expText, details;
        public TMP_InputField nameInput;
        public GameObject popup, infoPage, avatarPage, framePage;
        public Sprite[] avatars, frames;
        public bool rotateFrame = true;
        public string uid = "Local", title = "New Player";
        public int level = 1, exp, maxExp = 50, matches, wins;
        public string saveKey = "Chaos.Profile.Local";
        private GameObject accountPage;
        private Button accountActionButton;
        private TMP_Text accountActionLabel;
        private TMP_InputField accountNameInput;
        private TMP_InputField accountPasswordInput;
        private TMP_Text accountStatus;

        private void Awake()
        {
            _SaveData save = _SaveSystem.Load();
            if (string.IsNullOrWhiteSpace(save.playerName))
            {
                if (LocalPlayerAccount.ActiveId == null)
                {
                    save.playerName = PlayerPrefs.GetString(saveKey + ".name", "Player");
                    save.avatarIndex = PlayerPrefs.GetInt(saveKey + ".avatar", 0);
                    save.avatarFrameIndex = PlayerPrefs.GetInt(saveKey + ".frame", 0);
                }
                else
                    save.playerName = LocalPlayerAccount.ActiveName ?? "Player";
                _SaveSystem.Save();
            }
            ConfigureNameInput();
            BuildAccountControls();
            Close();
            Refresh();
        }

        private void OnEnable()
        {
            _SaveSystem.ProfileChanged += OnProfileChanged;
            LunaLocalization.LanguageChanged += OnLanguageChanged;
            Refresh();
            UpdateAccountLabels();
        }

        private void OnDisable()
        {
            _SaveSystem.ProfileChanged -= OnProfileChanged;
            LunaLocalization.LanguageChanged -= OnLanguageChanged;
        }

        private void OnProfileChanged()
        {
            Refresh();
            UpdateAccountLabels();
        }

        private void OnLanguageChanged()
        {
            Refresh();
            UpdateAccountLabels();
        }

        private void BuildAccountControls()
        {
            if (popup == null || infoPage == null) return;

            Transform existingAction = infoPage.transform.Find("Menu Account Action");
            if (existingAction != null)
            {
                accountActionButton = existingAction.GetComponent<Button>();
                accountActionLabel = existingAction.GetComponentInChildren<TMP_Text>(true);
            }
            else
            {
                RectTransform detailsRect = details != null ? details.rectTransform : null;
                accountActionButton = CreateAccountButton(infoPage.transform, "Menu Account Action",
                    new Vector2(0f, 204f), new Vector2(396f, 34f), HandleAccountAction);
                accountActionLabel = accountActionButton.GetComponentInChildren<TMP_Text>(true);
                if (detailsRect != null) detailsRect.sizeDelta = new Vector2(detailsRect.sizeDelta.x, 100f);
            }

            accountPage = popup.transform.Find("Menu Account Page")?.gameObject;
            if (accountPage == null)
                BuildAccountPage();
            else
                accountPage.SetActive(false);

            UpdateAccountLabels();
        }

        private void BuildAccountPage()
        {
            RectTransform pageRect = CreateRect("Menu Account Page", popup.transform,
                new Vector2(12f, 92f), new Vector2(396f, 250f));
            accountPage = pageRect.gameObject;
            CreateLabel(accountPage.transform, "Account Intro", new Vector2(8f, 4f),
                new Vector2(380f, 32f), "LOCAL PROFILE", 18f, new Color32(255, 220, 153, 255));
            CreateLabel(accountPage.transform, "Account Storage Note", new Vector2(8f, 32f),
                new Vector2(380f, 25f), "Local account keeps its own progress on this device.",
                13f, new Color32(208, 198, 224, 255));

            CreateLabel(accountPage.transform, "Username Label", new Vector2(8f, 64f),
                new Vector2(120f, 28f), "Username", 15f, new Color32(255, 225, 168, 255));
            accountNameInput = CreateAccountInput(accountPage.transform, "Account Username",
                new Vector2(130f, 62f), new Vector2(258f, 32f), TMP_InputField.ContentType.Standard, 24);

            CreateLabel(accountPage.transform, "Password Label", new Vector2(8f, 105f),
                new Vector2(120f, 28f), "Password", 15f, new Color32(255, 225, 168, 255));
            accountPasswordInput = CreateAccountInput(accountPage.transform, "Account Password",
                new Vector2(130f, 103f), new Vector2(258f, 32f), TMP_InputField.ContentType.Password, 128);

            accountStatus = CreateLabel(accountPage.transform, "Account Status", new Vector2(8f, 141f),
                new Vector2(380f, 28f), "", 13f, new Color32(255, 186, 120, 255));
            CreateAccountButton(accountPage.transform, "Account Sign In",
                new Vector2(8f, 174f), new Vector2(184f, 34f), () => SubmitAccount(false));
            CreateAccountButton(accountPage.transform, "Account Register",
                new Vector2(204f, 174f), new Vector2(184f, 34f), () => SubmitAccount(true));
            CreateAccountButton(accountPage.transform, "Account Back",
                new Vector2(8f, 212f), new Vector2(380f, 30f), ShowInfo);
            accountPage.SetActive(false);
        }

        private Button CreateAccountButton(Transform parent, string objectName, Vector2 topLeft,
            Vector2 size, UnityEngine.Events.UnityAction action)
        {
            GameObject buttonObject = new GameObject(objectName,
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(topLeft.x, -topLeft.y);
            rect.sizeDelta = size;

            Image background = buttonObject.GetComponent<Image>();
            Image existing = popup.GetComponentInChildren<Button>(true)?.targetGraphic as Image;
            if (existing != null)
            {
                background.sprite = existing.sprite;
                background.type = existing.type;
            }
            background.color = new Color32(48, 24, 72, 245);
            background.raycastTarget = true;
            var outline = buttonObject.AddComponent<Outline>();
            outline.effectColor = new Color32(232, 164, 61, 235);
            outline.effectDistance = new Vector2(1.5f, -1.5f);
            outline.useGraphicAlpha = false;

            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = background;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color32(255, 228, 174, 255);
            colors.pressedColor = new Color32(220, 174, 112, 255);
            colors.disabledColor = new Color32(116, 105, 124, 170);
            button.colors = colors;
            button.onClick.AddListener(action);

            TMP_Text label = CreateLabel(buttonObject.transform, "Label", Vector2.zero, size,
                objectName == "Menu Account Action" ? "ACCOUNT" : GetAccountButtonText(objectName),
                15f, new Color32(255, 226, 163, 255));
            label.alignment = TextAlignmentOptions.Center;
            label.enableAutoSizing = true;
            label.fontSizeMin = 11f;
            label.fontSizeMax = 15f;
            label.margin = new Vector4(6f, 2f, 6f, 2f);
            if (objectName == "Menu Account Action") accountActionLabel = label;
            return button;
        }

        private static string GetAccountButtonText(string objectName)
        {
            switch (objectName)
            {
                case "Account Sign In": return "SIGN IN";
                case "Account Register": return "REGISTER";
                case "Account Back": return "BACK TO PROFILE";
                default: return objectName;
            }
        }

        private TMP_InputField CreateAccountInput(Transform parent, string objectName,
            Vector2 topLeft, Vector2 size, TMP_InputField.ContentType contentType, int maxLength)
        {
            RectTransform rect = CreateRect(objectName, parent, topLeft, size);
            Image background = rect.gameObject.AddComponent<Image>();
            background.color = new Color32(27, 17, 43, 245);
            background.raycastTarget = true;
            var outline = rect.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color32(139, 97, 174, 220);
            outline.effectDistance = new Vector2(1f, -1f);

            RectTransform textRect = CreateRect("Text", rect, new Vector2(8f, 3f),
                new Vector2(size.x - 16f, size.y - 6f));
            var text = textRect.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = FindPopupFont();
            text.fontSize = 15f;
            text.color = new Color32(255, 245, 225, 255);
            text.raycastTarget = false;
            text.textWrappingMode = TextWrappingModes.NoWrap;

            var input = rect.gameObject.AddComponent<TMP_InputField>();
            input.targetGraphic = background;
            input.textViewport = textRect;
            input.textComponent = text;
            input.contentType = contentType;
            input.characterLimit = maxLength;
            input.lineType = TMP_InputField.LineType.SingleLine;
            input.selectionColor = new Color32(139, 97, 174, 150);
            return input;
        }

        private TMP_Text CreateLabel(Transform parent, string objectName, Vector2 topLeft,
            Vector2 size, string value, float fontSize, Color color)
        {
            RectTransform rect = CreateRect(objectName, parent, topLeft, size);
            var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            label.font = FindPopupFont();
            label.fontSize = fontSize;
            label.color = color;
            label.text = LunaLocalization.Translate(value);
            label.raycastTarget = false;
            label.textWrappingMode = TextWrappingModes.Normal;
            label.enableAutoSizing = true;
            label.fontSizeMin = Mathf.Max(10f, fontSize - 3f);
            label.fontSizeMax = fontSize;
            return label;
        }

        private static RectTransform CreateRect(string objectName, Transform parent,
            Vector2 topLeft, Vector2 size)
        {
            var rect = new GameObject(objectName, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(topLeft.x, -topLeft.y);
            rect.sizeDelta = size;
            return rect;
        }

        private TMP_FontAsset FindPopupFont()
        {
            TMP_Text reference = popup != null ? popup.GetComponentInChildren<TMP_Text>(true) : null;
            return reference != null ? reference.font : TMP_Settings.defaultFontAsset;
        }

        private void ShowAccountPage()
        {
            if (accountPage == null) return;
            ShowPage(accountPage);
            if (accountStatus != null) accountStatus.text = "";
        }

        private void HandleAccountAction()
        {
            if (string.IsNullOrEmpty(LocalPlayerAccount.ActiveId)) ShowAccountPage();
            else SignOutFromMenu();
        }

        private void SubmitAccount(bool register)
        {
            string username = accountNameInput != null ? accountNameInput.text : "";
            string password = accountPasswordInput != null ? accountPasswordInput.text : "";
            bool success = LocalPlayerAccount.Enter(username, password, register, out string message);
            if (!success)
            {
                if (accountStatus != null) accountStatus.text = LunaLocalization.Translate(message);
                return;
            }

            if (accountStatus != null) accountStatus.text = LunaLocalization.Translate("Signed in successfully.");
            if (accountPasswordInput != null) accountPasswordInput.SetTextWithoutNotify("");
            ShowInfo();
        }

        private void SignOutFromMenu()
        {
            if (string.IsNullOrEmpty(LocalPlayerAccount.ActiveId)) return;
            _SaveSystem.Save();
            LocalPlayerAccount.SignOut();
            Time.timeScale = 1f;
            if (accountPasswordInput != null) accountPasswordInput.SetTextWithoutNotify("");
            ShowInfo();
            UpdateAccountLabels();
        }

        private void UpdateAccountLabels()
        {
            if (accountActionLabel != null)
                accountActionLabel.text = LunaLocalization.Translate(
                    string.IsNullOrEmpty(LocalPlayerAccount.ActiveId) ? "ACCOUNT" : "SIGN OUT");
            if (accountActionButton != null)
                accountActionButton.gameObject.SetActive(infoPage != null && infoPage.activeSelf);

            if (accountPage != null)
            {
                TMP_Text intro = accountPage.transform.Find("Account Intro")?.GetComponent<TMP_Text>();
                TMP_Text storage = accountPage.transform.Find("Account Storage Note")?.GetComponent<TMP_Text>();
                TMP_Text userLabel = accountPage.transform.Find("Username Label")?.GetComponent<TMP_Text>();
                TMP_Text passLabel = accountPage.transform.Find("Password Label")?.GetComponent<TMP_Text>();
                if (intro != null) intro.text = LunaLocalization.Translate("LOCAL PROFILE");
                if (storage != null) storage.text = LunaLocalization.Translate(
                    "Local account keeps its own progress on this device.");
                if (userLabel != null) userLabel.text = LunaLocalization.Translate("Username");
                if (passLabel != null) passLabel.text = LunaLocalization.Translate("Password");
                SetButtonText("Account Sign In", "SIGN IN");
                SetButtonText("Account Register", "REGISTER");
                SetButtonText("Account Back", "BACK TO PROFILE");
            }
        }

        private void SetButtonText(string buttonName, string key)
        {
            TMP_Text label = accountPage != null
                ? accountPage.transform.Find(buttonName + "/Label")?.GetComponent<TMP_Text>()
                : null;
            if (label != null) label.text = LunaLocalization.Translate(key);
        }

        private void Update()
        {
            if (!rotateFrame) return;
            float angle = 18f * Time.unscaledDeltaTime;
            if (frame != null) frame.rectTransform.Rotate(0f, 0f, angle);
            if (popupFrame != null && popupFrame.gameObject.activeInHierarchy)
                popupFrame.rectTransform.Rotate(0f, 0f, angle);
        }

        public void Toggle()
        {
            if (popup == null) return;
            popup.SetActive(!popup.activeSelf);
            if (popup.activeSelf) ShowInfo();
        }

        public void Close()
        {
            if (popup != null) popup.SetActive(false);
        }

        public void ShowInfo()
        {
            ShowPage(infoPage);
            Refresh();
            ConfigureNameInput();
            if (nameInput != null)
            {
                string savedName = _SaveSystem.Load().playerName;
                nameInput.SetTextWithoutNotify(string.IsNullOrWhiteSpace(savedName) ? "Player" : savedName);
                if (nameInput.textComponent != null)
                {
                    nameInput.textComponent.color = new Color32(255, 238, 200, 255);
                    nameInput.textComponent.enableAutoSizing = true;
                    nameInput.textComponent.fontSizeMin = 13f;
                    nameInput.textComponent.fontSizeMax = 16f;
                    nameInput.textComponent.textWrappingMode = TextWrappingModes.NoWrap;
                }
                nameInput.ForceLabelUpdate();
            }
        }

        private void ConfigureNameInput()
        {
            if (nameInput == null) return;
            nameInput.characterLimit = MaxPlayerNameLength;
            nameInput.onValidateInput = ValidateNameCharacter;
        }

        private static char ValidateNameCharacter(string current, int index, char added)
        {
            if (char.IsLetterOrDigit(added) || added == ' ' || added == '_' || added == '-')
                return added;
            return '\0';
        }

        public void ShowAvatars() => ShowPage(avatarPage);
        public void ShowFrames() => ShowPage(framePage);

        private void ShowPage(GameObject page)
        {
            if (infoPage != null) infoPage.SetActive(page == infoPage);
            if (avatarPage != null) avatarPage.SetActive(page == avatarPage);
            if (framePage != null) framePage.SetActive(page == framePage);
            if (accountPage != null) accountPage.SetActive(page == accountPage);
            if (accountActionButton != null) accountActionButton.gameObject.SetActive(page == infoPage);
        }

        public void Rename()
        {
            string name = nameInput != null ? nameInput.text.Trim() : "";
            while (name.Contains("  ")) name = name.Replace("  ", " ");
            if (name.Length == 0 || name.Length > MaxPlayerNameLength) return;
            _SaveSystem.Load().playerName = name;
            SaveProfile();
        }

        public void SelectAvatar(int index)
        {
            if (avatars == null || index < 0 || index >= avatars.Length || avatars[index] == null) return;
            _SaveSystem.Load().avatarIndex = index;
            SaveProfile();
        }

        public void SelectFrame(int index)
        {
            if (frames == null || index < 0 || index >= frames.Length || frames[index] == null) return;
            _SaveSystem.Load().avatarFrameIndex = index;
            SaveProfile();
        }

        private void SaveProfile()
        {
            _SaveSystem.Save();
            Refresh();
        }

        public void ApplyStats(string id, int lv, int xp, int cap, int played, int won, string rank)
        {
            uid = id;
            title = rank;
            Refresh();
        }

        public void Refresh()
        {
            _SaveData save = _SaveSystem.Load();
            level = Mathf.Max(1, save.playerLevel);
            maxExp = (int)System.Math.Min(int.MaxValue, 50L * level);
            exp = Mathf.Clamp(save.exp, 0, maxExp);
            matches = Mathf.Max(0, save.battlesPlayed);
            wins = Mathf.Clamp(save.battlesWon, 0, matches);
            if (playerName != null)
            {
                playerName.richText = false;
                playerName.textWrappingMode = TextWrappingModes.NoWrap;
                playerName.enableAutoSizing = true;
                playerName.fontSizeMin = 14f;
                playerName.fontSizeMax = playerName.fontSize;
                string visibleName = save.playerName ?? "Player";
                LunaLocalization.SetPersonalText(playerName, visibleName.Length <= MaxPlayerNameLength
                    ? visibleName
                    : visibleName.Substring(0, MaxPlayerNameLength));
            }
            if (levelText != null) levelText.text = $"Lv. {level}";
            if (expText != null) expText.text = $"{exp:N0} / {maxExp:N0} EXP";
            if (expBar != null) expBar.fillAmount = (float)exp / maxExp;
            if (details != null)
            {
                int cleared = save.stages != null ? save.stages.FindAll(stage => stage != null && stage.cleared).Count : 0;
                details.text = $"{LunaLocalization.Translate("Matches")}: {matches:N0}   |   " +
                    $"{LunaLocalization.Translate("Wins")}: {wins:N0}\n" +
                    $"{LunaLocalization.Translate("Stages cleared")}: {cleared:N0}\n" +
                    $"{LunaLocalization.Translate("Coin")}: {save.coin:N0}   |   " +
                    $"{LunaLocalization.Translate("Gem")}: {save.gem:N0}";
                details.gameObject.SetActive(true);
                details.color = new Color32(255, 226, 163, 255);
                details.enableAutoSizing = true;
                details.fontSizeMin = 13f;
                details.fontSizeMax = 16f;
                details.textWrappingMode = TextWrappingModes.Normal;
                details.alignment = TextAlignmentOptions.TopLeft;
                details.margin = new Vector4(8f, 4f, 8f, 4f);
            }
            ApplySprite(avatar, popupAvatar, avatars, save.avatarIndex);
            ApplySprite(frame, popupFrame, frames, save.avatarFrameIndex);
        }

        private static void ApplySprite(Image first, Image second, Sprite[] list, int index)
        {
            if (list == null || list.Length == 0) return;
            Sprite sprite = list[Mathf.Clamp(index, 0, list.Length - 1)];
            if (first != null) first.sprite = sprite;
            if (second != null) second.sprite = sprite;
        }
    }
}
