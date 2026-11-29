
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class IslandCameraController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Camera cam;
    [SerializeField] IslandStageManager manager;
    [SerializeField] IslandSelector selector;

    [Header("Map Bounds")]
    [SerializeField] SpriteRenderer backgroundRenderer;

    [SerializeField] float mapLeft = 0f;
    [SerializeField] float mapRight = 30f;

    [Header("Camera Settings")]
    [SerializeField] float smoothTime = 0.25f;
    [SerializeField] float dragThresholdPixels = 10f;
    [SerializeField] float wheelStep = 1.5f;

    [Header("Island Focus")]
    [SerializeField] float focusOffsetX = 0f;
    [SerializeField] bool focusOnStart = true;
    [SerializeField] bool focusOnSelect = true;

    private float targetX;
    private float velocity;

    private bool pressed;
    private bool dragging;

    private Vector2 pressScreen;
    private float pressTargetX;

    public bool IsDragging => dragging;

    private void Awake()
    {
        if (cam == null)
            cam = Camera.main;

        if (backgroundRenderer != null)
        {
            mapLeft = backgroundRenderer.bounds.min.x;
            mapRight = backgroundRenderer.bounds.max.x;
        }

        targetX = ClampX(transform.position.x);

        SetX(targetX);
    }

    private void OnEnable()
    {
        if (manager != null)
            manager.Refreshed += FocusCurrentIsland;

        if (selector != null)
            selector.StageChosen += OnIslandSelected;
    }

    private void OnDisable()
    {
        if (manager != null)
            manager.Refreshed -= FocusCurrentIsland;

        if (selector != null)
            selector.StageChosen -= OnIslandSelected;

        pressed = false;
        dragging = false;
    }

    // =====================================
    // UPDATE CAMERA
    // =====================================

    private void Update()
    {
        if (cam == null)
            return;

        bool inputLocked =
            selector != null && selector.InputLocked;

        if (inputLocked)
        {
            pressed = false;
            dragging = false;
        }
        else
        {
            HandleMouse();
        }

        targetX = ClampX(targetX);

        if (dragging)
        {
            SetX(targetX);
            velocity = 0f;
        }
        else
        {
            float x = Mathf.SmoothDamp(
                transform.position.x,
                targetX,
                ref velocity,
                smoothTime
            );

            SetX(ClampX(x));
        }
    }

    // =====================================
    // MOUSE INPUT
    // =====================================

    private void HandleMouse()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null)
            return;

        if (mouse.leftButton.wasPressedThisFrame &&
            !PointerOverUI())
        {
            pressed = true;
            dragging = false;

            pressScreen =
                mouse.position.ReadValue();

            pressTargetX = transform.position.x;

            targetX = pressTargetX;
            velocity = 0f;
        }

        if (pressed && mouse.leftButton.isPressed)
        {
            Vector2 delta =
                mouse.position.ReadValue() - pressScreen;

            if (!dragging &&
                delta.magnitude > dragThresholdPixels)
            {
                dragging = true;
            }

            if (dragging)
            {
                targetX = ClampX(
                    pressTargetX -
                    delta.x * WorldPerPixel()
                );
            }
        }

        if (mouse.leftButton.wasReleasedThisFrame)
        {
            pressed = false;
            dragging = false;
        }

        if (!PointerOverUI() && !pressed)
        {
            float scroll = mouse.scroll.ReadValue().y;

            if (Mathf.Abs(scroll) > 0.01f)
            {
                targetX = ClampX(
                    targetX -
                    Mathf.Sign(scroll) * wheelStep
                );
            }
        }
    }

    // =====================================
    // CAMERA BOUNDS
    // =====================================

    private float ClampX(float x)
    {
        if (cam == null)
            return x;

        float halfWidth =
            cam.orthographicSize * cam.aspect;

        float min = mapLeft + halfWidth;
        float max = mapRight - halfWidth;

        if (min > max)
            return (mapLeft + mapRight) * 0.5f;

        return Mathf.Clamp(x, min, max);
    }

    private float WorldPerPixel()
    {
        return cam.orthographicSize *
               2f * cam.aspect /
               Mathf.Max(1f, cam.pixelWidth);
    }

    private void SetX(float x)
    {
        Vector3 position = transform.position;

        position.x = x;

        transform.position = position;
    }

    // =====================================
    // FOCUS CAMERA
    // =====================================

    public void FocusOn(float x, bool instant = false)
    {
        targetX = ClampX(x);

        pressed = false;
        dragging = false;

        if (instant)
        {
            SetX(targetX);
            velocity = 0f;
        }
    }

    public void FocusOnIsland(
        IslandStage island,
        bool instant = false)
    {
        if (island == null)
            return;

        float x = island.ClickCollider != null
            ? island.ClickCollider.bounds.center.x
            : island.transform.position.x;

        FocusOn(x + focusOffsetX, instant);
    }

    private void FocusCurrentIsland()
    {
        if (!focusOnStart || manager == null)
            return;

        FocusOnIsland(manager.CurrentIsland, true);
    }

    private void OnIslandSelected(StageData data)
    {
        if (!focusOnSelect || selector == null)
            return;

        FocusOnIsland(selector.Selected);
    }

    private bool PointerOverUI()
    {
        return EventSystem.current != null &&
               EventSystem.current.IsPointerOverGameObject();
    }
}