using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Connects the existing serialized Lobby Btn_Events to the Events scene.</summary>
public sealed class LobbyEventsButtonController : MonoBehaviour
{
    [SerializeField] private Button eventsButton;

    private void OnEnable()
    {
        if (eventsButton) eventsButton.onClick.AddListener(OpenEvents);
    }

    private void OnDisable()
    {
        if (eventsButton) eventsButton.onClick.RemoveListener(OpenEvents);
    }

    private void OpenEvents()
    {
        if (Application.CanStreamedLevelBeLoaded("Events"))
            SceneManager.LoadScene("Events");
        else
            Debug.LogError("Btn_Events: Events scene is missing from Build Settings.", this);
    }
}
