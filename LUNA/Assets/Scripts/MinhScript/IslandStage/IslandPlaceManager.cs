using UnityEngine;
using UnityEngine.UI;

public class IslandPlaceManager : MonoBehaviour
{
    [Header("Places")]
    [SerializeField] private GameObject place1;
    [SerializeField] private GameObject place2;
    [SerializeField] private GameObject place3;

    [Header("Place 1 Stages")]
    [SerializeField] private StageData[] place1Stages;

    [Header("Place 2 Stages")]
    [SerializeField] private StageData[] place2Stages;

    [Header("Place 3 Stages")]
    [SerializeField] private StageData[] place3Stages;

    [Header("Navigation Buttons")]
    [SerializeField] private Button nextPlaceButton;
    [SerializeField] private Button previousPlaceButton;

    private int currentPlace = 1;

    public int CurrentPlace => currentPlace;

    // =====================================
    // START
    // =====================================

    private void Start()
    {
        if (nextPlaceButton != null)
            nextPlaceButton.onClick.AddListener(NextPlace);

        if (previousPlaceButton != null)
            previousPlaceButton.onClick.AddListener(PreviousPlace);

        StageData lastStage = GameSession.CurrentStage;
        if (IsStageInRegion(lastStage, place3Stages) && IsPlaceUnlocked(3))
            ShowPlace(3);
        else if (IsStageInRegion(lastStage, place2Stages) && IsPlaceUnlocked(2))
            ShowPlace(2);
        else
            ShowPlace(1);
    }

    private static bool IsStageInRegion(StageData stage, StageData[] region)
    {
        return stage != null && region != null && System.Array.IndexOf(region, stage) >= 0;
    }

    // =====================================
    // CHECK STAGE PROGRESS
    // =====================================

    private bool IsPlaceCompleted(StageData[] stages)
    {
        if (stages == null || stages.Length == 0)
            return false;

        _SaveData save = _SaveSystem.Load();

        if (save == null)
            return false;

        foreach (StageData stage in stages)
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

    public bool IsPlace1Completed()
    {
        return IsPlaceCompleted(place1Stages);
    }

    public bool IsPlace2Completed()
    {
        return IsPlaceCompleted(place2Stages);
    }

    public bool IsPlace3Completed()
    {
        return IsPlaceCompleted(place3Stages);
    }

    // =====================================
    // CHECK PLACE UNLOCK
    // =====================================

    public bool IsPlaceUnlocked(int placeIndex)
    {
        switch (placeIndex)
        {
            case 1:
                return true;

            case 2:
                return place2 != null && IsPlace1Completed();

            case 3:
                return place3 != null && IsPlace1Completed() &&
                       IsPlace2Completed();

            default:
                return false;
        }
    }

    // =====================================
    // NEXT PLACE
    // =====================================

    public void NextPlace()
    {
        if (currentPlace >= 3)
            return;

        int nextPlace = currentPlace + 1;

        if (!IsPlaceUnlocked(nextPlace))
        {
            Debug.LogWarning(
                "Chua hoan thanh khu vuc " + currentPlace
            );

            return;
        }
ShowPlace(nextPlace);
    }

    // =====================================
    // PREVIOUS PLACE
    // =====================================

    public void PreviousPlace()
    {
        if (currentPlace <= 1)
            return;

        ShowPlace(currentPlace - 1);
    }

    // =====================================
    // SHOW PLACE
    // =====================================

    public void ShowPlace(int index)
    {
        if (index < 1 || index > 3)
            return;

        if (!IsPlaceUnlocked(index))
            return;

        GameObject targetPlace = null;

        switch (index)
        {
            case 1:
                targetPlace = place1;
                break;

            case 2:
                targetPlace = place2;
                break;

            case 3:
                targetPlace = place3;
                break;
        }

        if (targetPlace == null)
        {
            Debug.LogWarning(
                "Place " + index + " chua duoc gan!"
            );

            return;
        }

        currentPlace = index;

        if (place1 != null)
            place1.SetActive(index == 1);

        if (place2 != null)
            place2.SetActive(index == 2);

        if (place3 != null)
            place3.SetActive(index == 3);

        RefreshButtons();

        Debug.Log(
            "[IslandPlaceManager] Current Place: "
            + currentPlace
        );
    }

    // =====================================
    // REFRESH BUTTONS
    // =====================================

    public void RefreshButtons()
    {
        bool canGoNext =
            currentPlace < 3 &&
            IsPlaceUnlocked(currentPlace + 1);

        bool canGoPrevious = currentPlace > 1;

        if (nextPlaceButton != null)
        {
            nextPlaceButton.gameObject.SetActive(canGoNext);
            nextPlaceButton.interactable = canGoNext;
        }

        if (previousPlaceButton != null)
        {
            previousPlaceButton.gameObject.SetActive(
                canGoPrevious
            );

            previousPlaceButton.interactable =
                canGoPrevious;
        }
    }

    // =====================================
    // DEBUG
    // =====================================

    [ContextMenu("Check Place Progress")]
    public void DebugPlaceProgress()
    {
        Debug.Log("Place 1 Completed: " + IsPlace1Completed());
        Debug.Log("Place 2 Completed: " + IsPlace2Completed());
        Debug.Log("Place 3 Completed: " + IsPlace3Completed());

        Debug.Log("Place 2 Unlocked: " + IsPlaceUnlocked(2));
        Debug.Log("Place 3 Unlocked: " + IsPlaceUnlocked(3));
    }

    // =====================================
    // CLEANUP
    // =====================================

    private void OnDestroy()
    {
        if (nextPlaceButton != null)
            nextPlaceButton.onClick.RemoveListener(NextPlace);

        if (previousPlaceButton != null)
previousPlaceButton.onClick.RemoveListener(PreviousPlace);
    }
}
