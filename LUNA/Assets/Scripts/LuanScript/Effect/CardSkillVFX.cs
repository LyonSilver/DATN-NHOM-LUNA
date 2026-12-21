
using System.Collections;
using UnityEngine;

public class CardSkillVFX : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private CardEffectManager cardEffectManager;

    private GameObject activeShieldVFX;
    private CardData activeShieldCard;
    private SpriteRenderer shieldTarget;

    private void Awake()
    {
        if (player != null)
            return;

        PlayerAnimationController playerAnimation = FindFirstObjectByType<PlayerAnimationController>();
        if (playerAnimation != null)
        {
            player = playerAnimation.transform;
            Debug.LogWarning("CardSkillVFX: Player reference was missing; resolved it from PlayerAnimationController.", this);
        }
        else
        {
            Debug.LogError("CardSkillVFX: Player reference is missing and no PlayerAnimationController exists in this battle scene.", this);
        }
    }

    // =====================================
    // UPDATE SHIELD VFX
    // =====================================

    private void LateUpdate()
    {
        if (activeShieldVFX == null)
            return;

        if (cardEffectManager == null ||
            player == null ||
            activeShieldCard == null)
        {
            RemoveShieldVFX();
            return;
        }

        // Hủy VFX khi hết Shield hoặc Player chết.
        if (cardEffectManager.GetPlayerShield() <= 0 ||
            cardEffectManager.IsPlayerDefeated)
        {
            RemoveShieldVFX();
            return;
        }

        // VFX di chuyển theo Player.
        activeShieldVFX.transform.position = ShieldPosition(activeShieldCard);

        // Không bị ảnh hưởng bởi Scale của Player.
        activeShieldVFX.transform.localScale =
            activeShieldCard.vfxScale;
    }

    // =====================================
    // PLAY CARD VFX
    // =====================================

    public void PlayCardVFX(CardData card, bool singleHit = false)
    {
        if (card == null || card.vfxPrefab == null)
            return;

        // Shield VFX tồn tại đến khi hết giáp.
        if (card.vfxDurationType ==
            CardData.VFXDurationType.UntilShieldBroken)
        {
            PlayShieldVFX(card);
            return;
        }

        Transform target = GetTarget(card.vfxTarget);

        if (target == null)
            return;

        if (singleHit)
        {
            SpawnAtTarget(card, target);
            return;
        }

        StartCoroutine(PlayEffectSequence(card, target));
    }

    // =====================================
    // SHIELD VFX
    // =====================================

    private void PlayShieldVFX(CardData card)
    {
        if (player == null || cardEffectManager == null)
            return;

        if (cardEffectManager.GetPlayerShield() <= 0)
            return;

        // Không tạo thêm VFX nếu Shield vẫn tồn tại.
        if (activeShieldVFX != null)
            return;

        activeShieldCard = card;

        // Không đặt Player làm Parent.
        // Tránh kế thừa Scale của Player.
        shieldTarget = ArenaEffects.ActorSprite(player);
        activeShieldVFX = Instantiate(
            card.vfxPrefab,
            ShieldPosition(card),
            card.vfxPrefab.transform.rotation
        );

        activeShieldVFX.name = "ShieldVFX_Runtime";

        // Áp dụng Scale từ CardData.
        activeShieldVFX.transform.localScale =
            card.vfxScale;
        PlaceAboveTarget(activeShieldVFX, shieldTarget);

        activeShieldVFX.SetActive(true);

        PlayParticles(activeShieldVFX, true);

        // Không Destroy theo thời gian.
        // LateUpdate sẽ kiểm tra chỉ số Shield.
    }

    // =====================================
    // REMOVE SHIELD VFX
    // =====================================

    public void RemoveShieldVFX()
    {
        if (activeShieldVFX != null)
        {
            activeShieldVFX.SetActive(false);

            Destroy(activeShieldVFX);
        }

        activeShieldVFX = null;
        activeShieldCard = null;
        shieldTarget = null;
    }

    private Vector3 ShieldPosition(CardData card)
    {
        Vector3 center = shieldTarget != null && shieldTarget.sprite != null
            ? shieldTarget.bounds.center
            : player.position;
        return center + card.vfxOffset;
    }

    // =====================================
    // GET TARGET
    // =====================================

    private Transform GetTarget(
        CardData.VFXTarget target)
    {
        if (target == CardData.VFXTarget.Player)
            return player;

        if (enemySpawner == null)
            return null;

        EnemyHealth enemy =
            enemySpawner.GetCurrentEnemyHealth();

        if (enemy == null || enemy.IsDead)
            return null;

        return enemy.transform;
    }

    // =====================================
    // PLAY NORMAL EFFECT
    // =====================================

    private IEnumerator PlayEffectSequence(
        CardData card, Transform target)
    {
        int count = Mathf.Max(
            1,
            card.vfxRepeatCount
        );

        for (int i = 0; i < count; i++)
        {
            if (target == null || !target.gameObject.activeInHierarchy) yield break;
            SpawnAtTarget(card, target);

            if (i < count - 1 &&
                card.vfxRepeatDelay > 0f)
            {
                yield return new WaitForSeconds(
                    card.vfxRepeatDelay
                );
            }
        }
    }

    // =====================================
    // SPAWN NORMAL VFX
    // =====================================

    private void SpawnAtTarget(CardData card, Transform target)
    {
        EnemyHealth enemy = card.vfxTarget == CardData.VFXTarget.Enemy ? target.GetComponent<EnemyHealth>() : null;
        SpriteRenderer renderer = enemy != null && enemy.ActiveTargetPoint != null
            ? enemy.ActiveTargetPoint.BodySprite : ArenaEffects.ActorSprite(target);
        Vector3 position = target.position + card.vfxOffset;
        if (enemy != null)
        {
            position = enemy.TargetPosition + card.vfxOffset;
        }
        else if (renderer != null && renderer.sprite != null)
        {
            Bounds bounds = renderer.bounds;
            position.x = bounds.center.x + card.vfxOffset.x;
            // Keep authored offsets in the visible body, including large or transformed bosses.
            position.y = Mathf.Clamp(position.y,
                bounds.center.y - bounds.extents.y * 0.5f,
                bounds.center.y + bounds.extents.y * 0.5f);
        }

        SpawnVFX(card, position, renderer);
    }
    private void SpawnVFX(
        CardData card,
        Vector3 spawnPosition,
        SpriteRenderer targetRenderer)
    {
        if (card == null || card.vfxPrefab == null)
            return;

        GameObject instance = Instantiate(
            card.vfxPrefab,
            spawnPosition,
            card.vfxPrefab.transform.rotation
        );

        instance.name =
            card.vfxPrefab.name + "_Runtime";

        // Áp dụng Scale riêng của từng Card.
        instance.transform.localScale =
            card.vfxScale;

        PlaceAboveTarget(instance, targetRenderer);

        instance.SetActive(true);

        PlayParticles(instance, false);

        Destroy(
            instance,
            Mathf.Max(0.1f, card.vfxLifetime)
        );
    }

    private static void PlaceAboveTarget(GameObject effect, SpriteRenderer target)
    {
        ArenaEffects.SortAboveActor(effect, target);
    }

    // =====================================
    // PLAY PARTICLE SYSTEM
    // =====================================

    private void PlayParticles(
        GameObject instance,
        bool loop)
    {
        ParticleSystem[] particles =
            instance.GetComponentsInChildren
                <ParticleSystem>(true);

        foreach (ParticleSystem particle in particles)
        {
            if (particle == null)
                continue;

            particle.gameObject.SetActive(true);

            if (loop)
            {
                var main = particle.main;

                main.loop = true;

                main.stopAction =
                    ParticleSystemStopAction.None;
            }

            particle.Play();
        }
    }

    // =====================================
    // CLEANUP
    // =====================================

    private void OnDisable()
    {
        StopAllCoroutines();

        RemoveShieldVFX();
    }
}
