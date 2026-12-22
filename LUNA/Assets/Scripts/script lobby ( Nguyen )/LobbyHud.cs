using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class LobbyHud : MonoBehaviour
{
    [SerializeField] private Button portal;

    [SerializeField] private TMP_Text coins, gems, play;
    [SerializeField] private Button coinButton, gemButton, playButton;

    private void Awake()
    {
        coinButton.onClick.AddListener(() => WalletSceneController.Open(false));
        gemButton.onClick.AddListener(() => WalletSceneController.Open(true));
        playButton.onClick.AddListener(Play);
    }

    private void Play()
    {
        if (portal && portal.isActiveAndEnabled && portal.IsInteractable())
            portal.onClick.Invoke();
        else if (!portal)
            UnityEngine.SceneManagement.SceneManager.LoadScene("CutsceneStory");
    }

    private void OnEnable()
    {
        _SaveSystem.ProfileChanged += RefreshWallet;
        LunaLocalization.LanguageChanged += RefreshLanguage;
        RefreshWallet();
        RefreshLanguage();
    }

    private void OnDisable()
    {
        _SaveSystem.ProfileChanged -= RefreshWallet;
        LunaLocalization.LanguageChanged -= RefreshLanguage;
    }

    private void RefreshWallet()
    {
        var save = _SaveSystem.Load();
        CurrencyManager.InitializeWallet(save);
        coins.text = save.coin.ToString("N0");
        gems.text = save.gem.ToString("N0");
    }

    private void RefreshLanguage() => play.text = LunaLocalization.Translate("PLAY");
}
