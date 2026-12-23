using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Drives the authored music notice and choice panel in the lobby.
/// The scene contains the complete UI hierarchy; this component only updates
/// its text, opens it on hover and applies the player's selection.
/// </summary>
public sealed class LobbyMusicPicker : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private const float CloseDelay = 0.3f;

    private readonly (string id, string english, string vietnamese)[] tracks =
    {
        ("market", "Woodland Market", "Chợ Rừng"),
        ("enchanted", "Enchanted Grove", "Rừng Huyền Ảo"),
        ("frostbound", "Frostbound", "Băng Tuyết"),
        ("christmas", "Christmas Festival", "Lễ Hội Giáng Sinh")
    };

    private GameObject optionsPanel;
    private TMP_Text noticeTitle;
    private TMP_Text currentTrackLabel;
    private TMP_Text panelTitle;
    private TMP_Text panelHint;
    private Button noticeButton;
    private readonly List<(Button button, TMP_Text label, string id)> choiceButtons = new();
    private float closeAt = -1f;

    private void Awake()
    {
        optionsPanel = transform.Find("Music Options")?.gameObject;
        noticeTitle = FindText("Music Notice/Notice Title");
        currentTrackLabel = FindText("Music Notice/Current Track");
        panelTitle = FindText("Music Options/Panel Title");
        panelHint = FindText("Music Options/Panel Hint");
        noticeButton = transform.Find("Music Notice")?.GetComponent<Button>();

        if (optionsPanel == null || noticeButton == null || currentTrackLabel == null)
        {
            Debug.LogWarning("[LobbyMusicPicker] The authored lobby music UI is missing a required child.", this);
            enabled = false;
            return;
        }

        optionsPanel.SetActive(false);
        BindNotice();
        foreach (var track in tracks)
            BindChoice(track.id);
    }

    private void OnEnable()
    {
        LunaLocalization.LanguageChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        LunaLocalization.LanguageChanged -= Refresh;
    }

    private void Update()
    {
        if (closeAt < 0f || Time.unscaledTime < closeAt) return;
        closeAt = -1f;
        if (optionsPanel != null) optionsPanel.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        closeAt = -1f;
        if (optionsPanel != null) optionsPanel.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        closeAt = Time.unscaledTime + CloseDelay;
    }

    private void BindNotice()
    {
        noticeButton.onClick.AddListener(OpenOptions);
    }

    private void BindChoice(string id)
    {
        Transform row = transform.Find("Music Options/Track_" + id);
        Button button = row != null ? row.GetComponent<Button>() : null;
        TMP_Text label = row != null ? row.GetComponentInChildren<TMP_Text>(true) : null;
        if (button == null || label == null) return;

        UnityEngine.Events.UnityAction action = () => SelectTrack(id);
        button.onClick.AddListener(action);
        choiceButtons.Add((button, label, id));
    }

    private TMP_Text FindText(string path)
    {
        Transform child = transform.Find(path);
        return child != null ? child.GetComponent<TMP_Text>() : null;
    }

    private void OpenOptions()
    {
        if (optionsPanel == null) return;
        optionsPanel.SetActive(true);
        closeAt = -1f;
    }

    private void SelectTrack(string id)
    {
        if (!FantasyAudioChannelSource.TrySelectLobbyMusic(id)) return;
        Refresh();
        closeAt = -1f;
        if (optionsPanel != null) optionsPanel.SetActive(true);
    }

    private void Refresh()
    {
        bool vi = LunaLocalization.IsVietnamese;
        string selectedId = FantasyAudioChannelSource.SelectedLobbyMusicId;
        var selected = Array.Find(tracks, track => track.id == selectedId);
        string currentName = selected.id == null
            ? (vi ? "Chợ Rừng" : "Woodland Market")
            : (vi ? selected.vietnamese : selected.english);

        if (noticeTitle != null) noticeTitle.text = vi ? "NHẠC SẢNH - DI CHUỘT" : "LOBBY MUSIC - HOVER";
        if (currentTrackLabel != null) currentTrackLabel.text = currentName;
        if (panelTitle != null) panelTitle.text = vi ? "CHỌN NHẠC SẢNH" : "CHOOSE LOBBY MUSIC";
        if (panelHint != null)
            panelHint.text = vi ? "Bấm một bài để đổi · Tự lưu lựa chọn" : "Select a track to play · Choice saves automatically";

        foreach (var choice in choiceButtons)
        {
            var track = Array.Find(tracks, item => item.id == choice.id);
            if (choice.label != null)
            {
                string name = vi ? track.vietnamese : track.english;
                // Keep the marker in the basic ASCII set so every bundled
                // TMP font can render it without producing a fallback box.
                choice.label.text = (choice.id == selectedId ? "[X]  " : "      ") + name;
            }
            if (choice.button != null)
                choice.button.interactable = true;
        }
    }
}
