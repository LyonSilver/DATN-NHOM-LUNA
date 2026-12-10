using UnityEngine;

[DisallowMultipleComponent]
public sealed class WardrobeSceneController : MonoBehaviour
{
    [SerializeField] private Sprite background;
    [SerializeField] private Sprite character;
    [SerializeField] private Sprite pyromancer;
    [SerializeField] private Sprite warrior;
    [SerializeField] private Sprite dragon;

    private void Awake()
    {
        var wardrobe = gameObject.AddComponent<ChaosCard25DCharacterSelection>();
        wardrobe.ShowStandaloneWardrobe(background, character, pyromancer, warrior, dragon);
    }
}
