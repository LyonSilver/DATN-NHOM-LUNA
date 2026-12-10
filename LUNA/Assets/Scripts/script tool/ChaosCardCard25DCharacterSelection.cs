using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public class ChaosHeroData
{
    public string heroName = "Aether";
    public string title = "Keeper of the Astral Gate";
    [TextArea(2, 5)] public string description = "A mysterious guardian who bends the power of ancient stars.";
    public Sprite portrait;
    public Sprite fullArtwork;
    public string rarity = "LEGENDARY";
    public int level = 1;
    [Range(0,100)] public int attack = 78;
    [Range(0,100)] public int defense = 62;
    [Range(0,100)] public int magic = 95;
    public string skillName = "Astral Nova";
    [TextArea] public string skillDescription = "Unleashes a burst of astral energy.";
}

public class ChaosCard25DCharacterSelection : MonoBehaviour
{
    [Header("Hero data")]
    public List<ChaosHeroData> heroes = new List<ChaosHeroData>();
    public int selectedIndex;
    [Header("Main artwork")]
    public Image heroArtwork;
    public Image heroPortrait;
    [Header("Text")]
    public TMP_Text heroNameText, heroTitleText, heroDescriptionText, rarityText, levelText;
    public TMP_Text attackText, defenseText, magicText, skillNameText, skillDescriptionText, statusText;
    [Header("Hero list")]
    public Transform heroListRoot;
    public Button heroButtonPrefab;
    public Button confirmButton, backButton, previousButton, nextButton;
    [Header("Navigation")]
    public string confirmSceneName = "ChaosCardLobbyScene";
    public string backSceneName = "ChaosCardLobbyScene";
    public bool loadSceneOnConfirm = true;
    [Header("Selection feedback")]
    public Color selectedButtonColor = new Color(0.30f, 0.16f, 0.58f, 1f);
    public Color normalButtonColor = new Color(0.055f, 0.075f, 0.16f, 0.96f);
    public UnityEvent<int, string> onHeroConfirmed;
    readonly List<Button> spawnedButtons = new List<Button>();
    Vector3 artworkBaseScale = Vector3.one;
    Coroutine introRoutine;
    void Start()
    {
        if (heroArtwork) artworkBaseScale = heroArtwork.rectTransform.localScale;
        LockToMainCharacter();
        if (heroes != null && heroes.Count > 0) SelectHero(0);
        if (confirmButton) confirmButton.onClick.AddListener(ConfirmHero);
        if (backButton) backButton.onClick.AddListener(GoBack);
        if (heroArtwork) introRoutine = StartCoroutine(ArtworkBreath());
    }

    private void LockToMainCharacter()
    {
        if (heroes == null) heroes = new List<ChaosHeroData>();
        if (heroes.Count == 0) heroes.Add(new ChaosHeroData());
        if (heroes.Count > 1) heroes.RemoveRange(1, heroes.Count - 1);
        ChaosHeroData main = heroes[0];
        main.heroName = "MainCharacter";
        main.title = "LUNA'S CHAMPION";
        main.description = "Your one hero fights with you across all six islands. Build your strength through cards and strategy.";
        main.rarity = "MAIN HERO";
        main.skillName = "Card Arts";
        main.skillDescription = "Use your deck, Mana and timing to overcome every encounter.";
        selectedIndex = 0;
        if (heroListRoot) heroListRoot.gameObject.SetActive(false);
        if (previousButton) previousButton.gameObject.SetActive(false);
        if (nextButton) nextButton.gameObject.SetActive(false);
        if (confirmButton)
        {
            TMP_Text label = confirmButton.GetComponentInChildren<TMP_Text>(true);
            if (label) label.text = "CONTINUE";
        }
        foreach (TMP_Text label in GetComponentsInChildren<TMP_Text>(true))
        {
            if (label.text.IndexOf("CHOOSE YOUR CHAMPION", StringComparison.OrdinalIgnoreCase) >= 0)
                label.text = "YOUR MAIN CHARACTER";
        }
    }

    void OnDestroy()
    {
        if (confirmButton) confirmButton.onClick.RemoveListener(ConfirmHero);
        if (backButton) backButton.onClick.RemoveListener(GoBack);
    }

    public void BuildHeroList()
    {
        if (!heroListRoot || !heroButtonPrefab || heroes == null || heroes.Count <= 1) return;
        for (int i = heroListRoot.childCount - 1; i >= 0; i--)
            Destroy(heroListRoot.GetChild(i).gameObject);
        spawnedButtons.Clear();

        for (int i = 0; i < heroes.Count; i++)
        {
            int index = i;
            Button button = Instantiate(heroButtonPrefab, heroListRoot);
            button.gameObject.SetActive(true);
            button.name = $"HeroButton_{i + 1:00}_{heroes[i].heroName}";
            var texts = button.GetComponentsInChildren<TMP_Text>(true);
            if (texts.Length > 0) texts[0].text = heroes[i].heroName.ToUpperInvariant();
            if (texts.Length > 1) texts[1].text = heroes[i].rarity;
            var portrait = button.transform.Find("Portrait")?.GetComponent<Image>();
            if (portrait)
            {
                portrait.sprite = heroes[i].portrait;
                portrait.enabled = heroes[i].portrait != null;
            }
            button.onClick.AddListener(() => SelectHero(index));
            spawnedButtons.Add(button);
        }
        RefreshButtonStates();
    }

    public void SelectHero(int index)
    {
        if (heroes == null || heroes.Count == 0 || index != 0) return;
        selectedIndex = 0;
        ChaosHeroData h = heroes[0];
        SetImage(heroArtwork, h.fullArtwork ? h.fullArtwork : h.portrait);
        SetImage(heroPortrait, h.portrait);
        SetText(heroNameText, h.heroName.ToUpperInvariant());
        SetText(heroTitleText, h.title);
        SetText(heroDescriptionText, h.description);
        SetText(rarityText, h.rarity);
        SetText(levelText, $"LEVEL {h.level:00}");
        SetText(attackText, h.attack.ToString("00"));
        SetText(defenseText, h.defense.ToString("00"));
        SetText(magicText, h.magic.ToString("00"));
        SetText(skillNameText, h.skillName);
        SetText(skillDescriptionText, h.skillDescription);
        SetText(statusText, "HERO READY FOR SELECTION");
        RefreshButtonStates();
    }

    public void SelectPrevious()
    {
        SelectHero(0);
    }

    public void SelectNext()
    {
        SelectHero(0);
    }

    public void ConfirmHero()
    {
        if (heroes == null || heroes.Count == 0)
        {
            SetText(statusText, "NO HERO DATA");
            return;
        }
        var hero = heroes[0];
        _SaveData save = _SaveSystem.Load();
        save.selectedHeroIndex = 0;
        save.selectedHeroName = "MainCharacter";
        _SaveSystem.Save();
        SetText(statusText, "MAIN CHARACTER READY");
        onHeroConfirmed?.Invoke(0, "MainCharacter");

        if (loadSceneOnConfirm && !string.IsNullOrWhiteSpace(confirmSceneName))
        {
            if (Application.CanStreamedLevelBeLoaded(confirmSceneName))
                SceneManager.LoadScene(confirmSceneName);
            else
                SetText(statusText, $"SAVED: {hero.heroName}  •  SCENE NOT IN BUILD SETTINGS");
        }
    }

    public void GoBack()
    {
        if (!string.IsNullOrWhiteSpace(backSceneName) && Application.CanStreamedLevelBeLoaded(backSceneName))
            SceneManager.LoadScene(backSceneName);
        else SetText(statusText, "BACK SCENE NOT IN BUILD SETTINGS");
    }

    void RefreshButtonStates()
    {
        for (int i = 0; i < spawnedButtons.Count; i++)
        {
            var colors = spawnedButtons[i].colors;
            colors.normalColor = i == selectedIndex ? selectedButtonColor : normalButtonColor;
            colors.highlightedColor = Color.Lerp(colors.normalColor, new Color(0.65f,0.50f,1f), 0.25f);
            colors.pressedColor = Color.Lerp(colors.normalColor, Color.black, 0.25f);
            spawnedButtons[i].colors = colors;
            var marker = spawnedButtons[i].transform.Find("SelectedMarker");
            if (marker) marker.gameObject.SetActive(i == selectedIndex);
        }
    }

    IEnumerator ArtworkBreath()
    {
        while (true)
        {
            if (heroArtwork)
            {
                float t = (Mathf.Sin(Time.unscaledTime * 1.25f) + 1f) * 0.5f;
                heroArtwork.rectTransform.localScale = artworkBaseScale * Mathf.Lerp(0.985f, 1.015f, t);
            }
            yield return null;
        }
    }

    static void SetText(TMP_Text t, string value) { if (t) t.text = value; }
    static void SetImage(Image i, Sprite s)
    {
        if (!i) return;
        i.sprite = s;
        i.enabled = s != null;
        i.preserveAspect = true;
    }
}
