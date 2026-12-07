using UnityEngine;

public class ElsaTransformation : MonoBehaviour
{
    [Header("Boss Forms")]
    [SerializeField] private GameObject baseForm;
    [SerializeField] private GameObject awakenedForm;

    [Header("Animators")]
    [SerializeField] private Animator baseAnimator;
    [SerializeField] private Animator awakenedAnimator;

    [Header("Runtime")]
    [SerializeField] private bool isAwakened;

    public bool IsAwakened => isAwakened;

    public Animator CurrentAnimator =>
        isAwakened ? awakenedAnimator : baseAnimator;

    private void Awake()
    {
        ReturnToBase();
    }

    [ContextMenu("Transform To Awakened")]
    public void TransformToAwakened()
    {
        if (isAwakened)
            return;

        isAwakened = true;

        baseForm.SetActive(false);
        awakenedForm.SetActive(true);

        Debug.Log("[Elsa] Phase 2 - Awakened");
    }

    [ContextMenu("Return To Base")]
    public void ReturnToBase()
    {
        isAwakened = false;

        awakenedForm.SetActive(false);
        baseForm.SetActive(true);

        Debug.Log("[Elsa] Phase 1 - Base");
    }
}