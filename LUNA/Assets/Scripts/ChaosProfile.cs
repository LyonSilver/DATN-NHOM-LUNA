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
            Close();
            Refresh();
        }

        private void OnEnable() => Refresh();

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
            if (nameInput != null) nameInput.SetTextWithoutNotify(_SaveSystem.Load().playerName ?? "Player");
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
                details.text = $"Trận đấu: {matches:N0}   |   Thắng: {wins:N0}\n" +
                    $"Màn đã qua: {cleared:N0}\nCoin: {save.coin:N0}   |   Gem: {save.gem:N0}";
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
