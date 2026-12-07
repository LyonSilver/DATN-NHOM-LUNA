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
    GameObject skinPanel;
    TMP_Text skinDetails;
    Image skinPreview;
    Button skinAction;
    TMP_Text skinActionLabel;
    int skinIndex;
    private bool standaloneWardrobe;
    private Sprite wardrobeBackground;
    private Sprite wardrobeCharacter;
    private Sprite pyromancerPreview;
    private Sprite warriorPreview;

    public void ShowStandaloneWardrobe(Sprite background, Sprite character, Sprite pyromancer, Sprite warrior)
    {
        standaloneWardrobe = true;
        wardrobeBackground = background;
        wardrobeCharacter = character;
        pyromancerPreview = pyromancer;
        warriorPreview = warrior;
        backSceneName = "ChaosCardLobbyScene";
    }

    void Start()
    {
        if (standaloneWardrobe)
        {
            CreateSkinPanel(CreateWardrobeCanvas());
            OpenSkinPanel();
            return;
        }
        if (heroArtwork) artworkBaseScale = heroArtwork.rectTransform.localScale;
        BuildHeroList();
        if (heroes != null && heroes.Count > 0)
        {
            _SaveData save = _SaveSystem.Load();
            int savedIndex = string.IsNullOrEmpty(save.selectedHeroName)
                ? LocalPlayerAccount.ActiveId == null
                    ? PlayerPrefs.GetInt("ChaosCard.SelectedHeroIndex", selectedIndex)
                    : selectedIndex
                : heroes.FindIndex(hero => hero != null &&
                    string.Equals(hero.heroName, save.selectedHeroName, StringComparison.Ordinal));
            if (savedIndex < 0) savedIndex = save.selectedHeroIndex >= 0 ? save.selectedHeroIndex : selectedIndex;
            SelectHero(Mathf.Clamp(savedIndex, 0, heroes.Count - 1));
        }
        if (confirmButton) confirmButton.onClick.AddListener(ConfirmHero);
        if (backButton) backButton.onClick.AddListener(GoBack);
        if (previousButton) previousButton.onClick.AddListener(SelectPrevious);
        if (nextButton) nextButton.onClick.AddListener(SelectNext);
        if (heroArtwork) introRoutine = StartCoroutine(ArtworkBreath());
    }

    private Canvas CreateWardrobeCanvas()
    {
        var root = new GameObject("Wardrobe Canvas", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.transform.SetParent(transform, false);
        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        RectTransform background = SkinRect(root.transform, "Wardrobe Background", Vector2.zero, Vector2.zero, Vector2.zero);
        background.anchorMax = Vector2.one;
        background.offsetMin = background.offsetMax = Vector2.zero;
        Image art = background.gameObject.AddComponent<Image>();
        art.sprite = wardrobeBackground;
        art.color = wardrobeBackground != null ? Color.white : new Color32(17, 12, 32, 255);
        art.raycastTarget = false;
        var fitter = background.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = wardrobeBackground != null && wardrobeBackground.rect.height > 0
            ? wardrobeBackground.rect.width / wardrobeBackground.rect.height
            : 16f / 9f;
        if (UnityEngine.EventSystems.EventSystem.current == null)
        {
            var events = new GameObject("Wardrobe EventSystem");
            events.transform.SetParent(transform, false);
            events.AddComponent<UnityEngine.EventSystems.EventSystem>();
            events.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>().AssignDefaultActions();
        }
        return canvas;
    }

    private void CreateSkinPanel(Canvas canvas)
    {
        RectTransform overlay = SkinRect(canvas.transform, "Wardrobe Overlay", Vector2.zero, Vector2.zero, Vector2.zero);
        overlay.anchorMax = Vector2.one;
        overlay.offsetMin = overlay.offsetMax = Vector2.zero;
        overlay.gameObject.AddComponent<Image>().color = new Color32(8, 6, 19, 210);
        skinPanel = overlay.gameObject;
        RectTransform frame = SkinRect(overlay, "Wardrobe Frame", SkinCenter, Vector2.zero, new Vector2(810, 670));
        frame.gameObject.AddComponent<Image>().color = new Color32(30, 19, 50, 255);
        var border = frame.gameObject.AddComponent<Outline>();
        border.effectColor = new Color32(234, 176, 71, 255);
        border.effectDistance = new Vector2(3, -3);
        SkinText(frame, "HERO WARDROBE", new Vector2(0, 276), new Vector2(730, 64), 38);
        RectTransform portrait = SkinRect(frame, "Skin Preview", SkinCenter, new Vector2(0, 63), new Vector2(240, 300));
        skinPreview = portrait.gameObject.AddComponent<Image>();
        skinPreview.preserveAspect = true;
        skinPreview.raycastTarget = false;
        skinDetails = SkinText(frame, "", new Vector2(0, -149), new Vector2(750, 104), 27);
        SkinButton(SkinRect(frame, "Previous Skin", SkinCenter, new Vector2(-282, 72), new Vector2(120, 64)), "<", () => ChangeSkin(-1));
        SkinButton(SkinRect(frame, "Next Skin", SkinCenter, new Vector2(282, 72), new Vector2(120, 64)), ">", () => ChangeSkin(1));
        skinAction = SkinButton(SkinRect(frame, "Equip Skin", SkinCenter, new Vector2(-133, -252), new Vector2(238, 65)), "", EquipPreviewedSkin);
        skinActionLabel = skinAction.GetComponentInChildren<TMP_Text>();
        SkinButton(SkinRect(frame, "Back to Lobby", SkinCenter, new Vector2(133, -252), new Vector2(238, 65)), "BACK TO LOBBY", GoBack);
        skinPanel.SetActive(false);
    }

    private static Vector2 SkinCenter => new Vector2(0.5f, 0.5f);

    private void OpenSkinPanel()
    {
        if (skinPanel == null) return;
        string equipped = PlayerSkinCatalog.Get(_SaveSystem.Load().equippedSkinId).Id;
        skinIndex = 0;
        for (int i = 0; i < PlayerSkinCatalog.Skins.Count; i++)
        {
            if (PlayerSkinCatalog.Skins[i].Id != equipped) continue;
            skinIndex = i;
            break;
        }
        skinPanel.transform.SetAsLastSibling();
        skinPanel.SetActive(true);
        RefreshSkin();
    }

    private void ChangeSkin(int direction)
    {
        int count = PlayerSkinCatalog.Skins.Count;
        skinIndex = (skinIndex + direction + count) % count;
        RefreshSkin();
    }

    private void RefreshSkin(string feedback = null)
    {
        PlayerSkinOption skin = PlayerSkinCatalog.Skins[skinIndex];
        _SaveData save = _SaveSystem.Load();
        bool owned = PlayerSkinCatalog.Owns(save, skin);
        bool equipped = PlayerSkinCatalog.Get(save.equippedSkinId).Id == skin.Id;
        ChaosHeroData baseHero = heroes != null && heroes.Count > 0 ? heroes[0] : null;
        skinPreview.sprite = wardrobeCharacter != null ? wardrobeCharacter :
            baseHero != null ? (baseHero.fullArtwork != null ? baseHero.fullArtwork : baseHero.portrait) : null;
        if (skin.Id == "pyromancer" && pyromancerPreview != null)
            skinPreview.sprite = pyromancerPreview;
        if (skin.Id == "warrior" && warriorPreview != null)
            skinPreview.sprite = warriorPreview;
        skinPreview.enabled = skinPreview.sprite != null;
        skinPreview.color = skin.Tint;
        string state = equipped ? "Equipped" : owned ? "Owned" : $"Level {skin.MinimumLevel}   •   {skin.Price:N0} Coin";
        skinDetails.text = $"{skin.Name}  ·  {state}\nBalance: {save.coin:N0} Coin";
        if (!string.IsNullOrEmpty(feedback)) skinDetails.text += "\n" + feedback;
        skinActionLabel.text = equipped ? "EQUIPPED" : owned ? "EQUIP" : "BUY & EQUIP";
        skinAction.interactable = !equipped && (owned || (save.playerLevel >= skin.MinimumLevel && save.coin >= skin.Price));
    }

    private void EquipPreviewedSkin()
    {
        PlayerSkinCatalog.TryPurchaseOrEquip(PlayerSkinCatalog.Skins[skinIndex], out string feedback);
        RefreshSkin(feedback);
    }

    private static RectTransform SkinRect(Transform parent, string itemName, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var rect = (RectTransform)new GameObject(itemName, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private static TMP_Text SkinText(Transform parent, string label, Vector2 position, Vector2 size, float fontSize)
    {
        var text = SkinRect(parent, "Label", SkinCenter, position, size).gameObject.AddComponent<TextMeshProUGUI>();
        text.text = label;
        text.fontSize = fontSize;
        text.enableAutoSizing = true;
        text.fontSizeMin = 17f;
        text.fontSizeMax = fontSize;
        text.color = new Color32(255, 224, 157, 255);
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        return text;
    }

    private static Button SkinButton(RectTransform rect, string caption, UnityAction action)
    {
        var image = rect.gameObject.AddComponent<Image>();
        image.color = new Color32(105, 52, 126, 255);
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);
        SkinText(rect, caption, Vector2.zero, rect.sizeDelta, 24);
        return button;
    }

    void OnDestroy()
    {
        if (confirmButton) confirmButton.onClick.RemoveListener(ConfirmHero);
        if (backButton) backButton.onClick.RemoveListener(GoBack);
        if (previousButton) previousButton.onClick.RemoveListener(SelectPrevious);
        if (nextButton) nextButton.onClick.RemoveListener(SelectNext);
    }

    public void BuildHeroList()
    {
        if (!heroListRoot || !heroButtonPrefab || heroes == null) return;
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
        if (heroes == null || heroes.Count == 0 || index < 0 || index >= heroes.Count) return;
        selectedIndex = index;
        ChaosHeroData h = heroes[index];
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
        if (heroes != null && heroes.Count > 0)
            SelectHero((selectedIndex - 1 + heroes.Count) % heroes.Count);
    }

    public void SelectNext()
    {
        if (heroes != null && heroes.Count > 0)
            SelectHero((selectedIndex + 1) % heroes.Count);
    }

    public void ConfirmHero()
    {
        if (heroes == null || heroes.Count == 0)
        {
            SetText(statusText, "NO HERO DATA");
            return;
        }
        var hero = heroes[Mathf.Clamp(selectedIndex, 0, heroes.Count - 1)];
        if (LocalPlayerAccount.ActiveId == null)
        {
            PlayerPrefs.SetInt("ChaosCard.SelectedHeroIndex", selectedIndex);
            PlayerPrefs.SetString("ChaosCard.SelectedHeroName", hero.heroName);
            PlayerPrefs.Save();
        }
        _SaveData save = _SaveSystem.Load();
        save.selectedHeroIndex = selectedIndex;
        save.selectedHeroName = hero.heroName;
        _SaveSystem.Save();
        SetText(statusText, $"SELECTED  •  {hero.heroName.ToUpperInvariant()}");
        onHeroConfirmed?.Invoke(selectedIndex, hero.heroName);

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

public class ChaosCard25DParallax : MonoBehaviour
{
    public float strength = 12f;
    public float smooth = 4f;
    RectTransform rect;
    Vector2 startPos;
    void Awake() { rect = GetComponent<RectTransform>(); if (rect) startPos = rect.anchoredPosition; }
    void Update()
    {
        if (!rect) return;
        Vector2 mouse = new Vector2(Input.mousePosition.x / Mathf.Max(1, Screen.width), Input.mousePosition.y / Mathf.Max(1, Screen.height));
        Vector2 target = startPos + new Vector2((mouse.x - 0.5f) * strength, (mouse.y - 0.5f) * strength);
        rect.anchoredPosition = Vector2.Lerp(rect.anchoredPosition, target, Time.unscaledDeltaTime * smooth);
    }
}

public class ChaosCard25DParticleField : MonoBehaviour
{
    public int particleCount = 34;
    public Color tint = new Color(0.58f, 0.72f, 1f, 0.65f);
    public float driftSpeed = 18f;
    readonly List<RectTransform> particles = new List<RectTransform>();
    readonly List<Vector2> speeds = new List<Vector2>();
    RectTransform root;

    void Start()
    {
        root = transform as RectTransform;
        if (!root) return;
        for (int i = 0; i < particleCount; i++)
        {
            var go = new GameObject("ArcaneDust", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);
            var rt = go.GetComponent<RectTransform>();
            float size = UnityEngine.Random.Range(2.5f, 7f);
            rt.sizeDelta = new Vector2(size, size);
            rt.anchorMin = rt.anchorMax = new Vector2(UnityEngine.Random.value, UnityEngine.Random.value);
            rt.anchoredPosition = Vector2.zero;
            var image = go.GetComponent<Image>();
            image.color = new Color(tint.r, tint.g, tint.b, UnityEngine.Random.Range(0.15f, 0.7f));
            image.raycastTarget = false;
            particles.Add(rt);
            speeds.Add(new Vector2(UnityEngine.Random.Range(-0.15f,0.15f), UnityEngine.Random.Range(0.15f,0.7f)));
        }
    }
    void Update()
    {
        if (!root) return;
        for (int i=0;i<particles.Count;i++)
        {
            var p=particles[i];
            p.anchorMin += speeds[i] * (driftSpeed * Time.unscaledDeltaTime / 1000f);
            if (p.anchorMin.y > 1.05f) p.anchorMin = new Vector2(UnityEngine.Random.value, -0.04f);
            if (p.anchorMin.x < -0.05f) p.anchorMin = new Vector2(1.04f,p.anchorMin.y);
            if (p.anchorMin.x > 1.05f) p.anchorMin = new Vector2(-0.04f,p.anchorMin.y);
            p.anchorMax = p.anchorMin;
        }
    }
}
