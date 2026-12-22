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
        [SerializeField] private GameObject accountPage;
        [SerializeField] private Button accountActionButton;
        [SerializeField] private TMP_Text accountActionLabel;
        [SerializeField] private TMP_InputField accountNameInput;
        [SerializeField] private TMP_InputField accountPasswordInput;
        [SerializeField] private TMP_Text accountStatus;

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
            BindAccountControls();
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

        [SerializeField] private Button accountSignIn, accountRegister, accountBack;

        private void BindAccountControls()
        {
            if (popup == null || infoPage == null) return;

            if (accountActionButton && accountPage)
            {
                accountActionButton.onClick.AddListener(HandleAccountAction);
                accountSignIn.onClick.AddListener(() => SubmitAccount(false));
                accountRegister.onClick.AddListener(() => SubmitAccount(true));
                accountBack.onClick.AddListener(ShowInfo);
                accountPage.SetActive(false);
                UpdateAccountLabels();
            }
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

        private bool submittingAccount;

        private async void SubmitAccount(bool register)
        {
            if (submittingAccount) return;
            SetAccountBusy(true);
            accountStatus.text = LunaLocalization.Translate(register ? "Creating account..." : "Signing in...");
            try
            {
                var result = await LocalPlayerAccount.EnterAsync(accountNameInput.text,
                    accountPasswordInput.text, register, destroyCancellationToken);
                if (!this) return;
                accountStatus.text = LunaLocalization.Translate(result.message);
                if (!result.success) return;
                accountPasswordInput.SetTextWithoutNotify("");
                ShowInfo();
            }
            finally
            {
                if (this) SetAccountBusy(false);
            }
        }

        private void SetAccountBusy(bool busy)
        {
            submittingAccount = busy;
            accountNameInput.interactable = accountPasswordInput.interactable = !busy;
            accountSignIn.interactable = accountRegister.interactable = accountBack.interactable = !busy;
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
            if (submittingAccount) return;
            if (popup == null) return;
            popup.SetActive(!popup.activeSelf);
            if (popup.activeSelf) ShowInfo();
        }

        public void Close()
        {
            if (submittingAccount) return;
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
