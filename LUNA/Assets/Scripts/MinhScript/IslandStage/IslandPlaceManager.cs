using UnityEngine;
using UnityEngine.UI;

public class IslandPlaceManager : MonoBehaviour
{
    [Header("Places")]
    [SerializeField] private GameObject place1;
    [SerializeField] private GameObject place2;

    [Header("Stage Data")]
    [SerializeField] private StageData[] place1Stages;

    [Header("Navigation Buttons")]
    [SerializeField] private Button nextPlaceButton;
    [SerializeField] private Button previousPlaceButton;

    private int currentPlace = 1;

    public int CurrentPlace => currentPlace;

    private void Start()
    {
        if (nextPlaceButton != null)
            nextPlaceButton.onClick.AddListener(NextPlace);

        if (previousPlaceButton != null)
            previousPlaceButton.onClick.AddListener(PreviousPlace);

        StageData lastBattle = GameSession.CurrentStage;
        bool returningToIce = lastBattle != null && place1Stages != null &&
            lastBattle.order > place1Stages.Length && IsPlace1Completed();
        ShowPlace(returningToIce ? 2 : 1);
    }

    // =====================================
    // CHECK PLACE 1 COMPLETED
    // =====================================

    public bool IsPlace1Completed()
    {
        if (place1Stages == null ||
            place1Stages.Length == 0)
            return false;

        _SaveData save = _SaveSystem.Load();

        foreach (StageData stage in place1Stages)
        {
            if (stage == null)
                return false;

            StageProgress progress =
                save.Get(stage.stageId);

            if (!progress.cleared)
                return false;
        }

        return true;
    }

    // =====================================
    // NEXT PLACE
    // =====================================

    public void NextPlace()
    {
        if (currentPlace != 1)
            return;

        if (!IsPlace1Completed())
        {
            Debug.Log("Chua hoan thanh Place 1!");
            return;
        }

        ShowPlace(2);
    }

    // =====================================
    // PREVIOUS PLACE
    // =====================================

    public void PreviousPlace()
    {
        ShowPlace(1);
    }

    // =====================================
    // SHOW PLACE
    // =====================================

    private void ShowPlace(int index)
    {
        currentPlace = index;

        if (place1 != null)
            place1.SetActive(index == 1);

        if (place2 != null)
            place2.SetActive(index == 2);

        RefreshButtons();

        Debug.Log("Current Place: " + currentPlace);
    }

    // =====================================
    // UPDATE BUTTONS
    // =====================================

    public void RefreshButtons()
    {
        if (nextPlaceButton != null)
        {
            nextPlaceButton.gameObject.SetActive(
                currentPlace == 1 &&
                IsPlace1Completed()
            );
        }

        if (previousPlaceButton != null)
        {
            previousPlaceButton.gameObject.SetActive(
                currentPlace == 2
            );
        }
    }

    private void OnDestroy()
    {
        if (nextPlaceButton != null)
            nextPlaceButton.onClick.RemoveListener(NextPlace);

        if (previousPlaceButton != null)
            previousPlaceButton.onClick.RemoveListener(PreviousPlace);
    }
}
