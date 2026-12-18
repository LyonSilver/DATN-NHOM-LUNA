using UnityEngine;

[RequireComponent(typeof(CardEffectManager))]
public class PlayerStatusController : MonoBehaviour
{
    public enum FatalProtection { None, Immortality, Revive }

    private CardEffectManager cardEffectManager;

    [Header("Visual")]
    [SerializeField] private PlayerStatusVisual statusVisual;

    [Header("Poison")]
    [SerializeField] private int poisonDamage;
    [SerializeField] private int poisonTurns;

    [Header("Burn")]
    [SerializeField] private int burnDamage;
    [SerializeField] private int burnTurns;

    [Header("Stun")]
    [SerializeField] private int stunTurns;
    private bool stunCleanseGracePending;

    [Header("Freeze")]
    [SerializeField] private int freezeTurns;

    private bool showingSkippedStun;
    private bool showingSkippedFreeze;
    private int immunityTurns, regenerationTurns, immortalityTurns, physicalBlocks;
    private float regenerationPercent, revivePercent;
    public int ImmunityTurns => immunityTurns;
    public int RegenerationTurns => regenerationTurns;
    public int ImmortalityTurns => immortalityTurns;
    public int PhysicalBlocks => physicalBlocks;
    public bool HasRevive => revivePercent > 0f;

    public void ApplyImmunity(int turns) => immunityTurns = Mathf.Max(immunityTurns, turns);
    public void ApplyImmortality(int turns) => immortalityTurns = Mathf.Max(immortalityTurns, turns);
    public void ApplyPhysicalBlock(int count) => physicalBlocks = Mathf.Max(physicalBlocks, count);
    public void ApplyRevive(float percent) => revivePercent = Mathf.Max(revivePercent, percent);

    public void ApplyRegeneration(float percent, int turns)
    {
        regenerationPercent = Mathf.Max(regenerationPercent, percent);
        regenerationTurns = Mathf.Max(regenerationTurns, turns);
    }

    public bool TryBlockPhysicalHit()
    {
        if (physicalBlocks <= 0) return false;
        physicalBlocks--;
        return true;
    }

    public bool TryPreventFatalDamage(out int hp, out FatalProtection protection)
    {
        hp = 1;
        protection = FatalProtection.None;
        if (immortalityTurns > 0)
        {
            protection = FatalProtection.Immortality;
            return true;
        }
        if (revivePercent <= 0f) return false;
        hp = Mathf.Max(1, Mathf.CeilToInt(cardEffectManager.GetMaxPlayerHP() * revivePercent));
        protection = FatalProtection.Revive;
        revivePercent = 0f;
        return true;
    }

    public void FinishEnemyAction()
    {
        if (immunityTurns > 0) immunityTurns--;
        if (immortalityTurns > 0) immortalityTurns--;
        if (regenerationTurns > 0 && !IsPlayerDefeated)
        {
            cardEffectManager.HealPlayerPercent(regenerationPercent);
            if (--regenerationTurns == 0) regenerationPercent = 0f;
        }
    }

    // =========================================
    // PROPERTIES
    // =========================================

    public bool IsPlayerDefeated =>
        cardEffectManager != null &&
        cardEffectManager.IsPlayerDefeated;

    public bool HasPoison => poisonTurns > 0;

    public bool HasBurn => burnTurns > 0;

    public bool HasStun => stunTurns > 0;

    public bool HasFreeze => freezeTurns > 0;

    public int PoisonTurns => poisonTurns;

    public int BurnTurns => burnTurns;

    public int StunTurns => stunTurns;
    public bool HasPendingStunCleanseGrace => stunTurns > 0 && stunCleanseGracePending;

    public int FreezeTurns => freezeTurns;

    // =========================================
    // INITIALIZATION
    // =========================================

    private void Awake()
    {
        cardEffectManager =
            GetComponent<CardEffectManager>();
    }

    private void Start()
    {
        UpdateStatusVisual();
    }

    private void LateUpdate()
    {
        if (IsPlayerDefeated)
        {
            ClearAllStatuses();
        }
    }

    // =========================================
    // POISON
    // =========================================

    public void ApplyPoison(int damage, int duration)
    {
        if (immunityTurns > 0) return;
        if (damage <= 0 ||
            duration <= 0 ||
            IsPlayerDefeated)
            return;

        poisonDamage =
            Mathf.Max(poisonDamage, damage);

        poisonTurns =
            Mathf.Max(poisonTurns, duration);

        BattlePauseView.PlayGameplayCue("Audio/Gameplay/StatusAppliedCue", 0.52f);

        UpdateStatusVisual();

        Debug.Log(
            $"[POISON] {poisonDamage} Damage " +
            $"trong {poisonTurns} lượt."
        );
    }

    // =========================================
    // BURN
    // =========================================

    public void ApplyBurn(int damage, int duration)
    {
        if (immunityTurns > 0) return;
        if (damage <= 0 ||
            duration <= 0 ||
            IsPlayerDefeated)
            return;

        burnDamage =
            Mathf.Max(burnDamage, damage);

        burnTurns =
            Mathf.Max(burnTurns, duration);

        BattlePauseView.PlayGameplayCue("Audio/Gameplay/StatusAppliedCue", 0.52f);

        UpdateStatusVisual();

        Debug.Log(
            $"[BURN] {burnDamage} Damage " +
            $"trong {burnTurns} lượt."
        );
    }

    // =========================================
    // STUN
    // =========================================

    public void ApplyStun(int duration)
    {
        if (immunityTurns > 0) return;
        if (duration <= 0 || IsPlayerDefeated)
            return;

        // A newly applied Stun grants one player-turn window to use the
        // dedicated Cleanse card. Reapplying an active Stun must not refresh
        // this grace indefinitely.
        if (stunTurns <= 0)
            stunCleanseGracePending = true;

        stunTurns =
            Mathf.Max(stunTurns, duration);

        BattlePauseView.PlayGameplayCue("Audio/Gameplay/StatusAppliedCue", 0.52f);

        UpdateStatusVisual();

        Debug.Log(
            $"[STUN] Player bị choáng {stunTurns} lượt."
        );
    }

    // =========================================
    // FREEZE
    // =========================================

    public void ApplyFreeze(int duration)
    {
        if (immunityTurns > 0) return;
        if (duration <= 0 || IsPlayerDefeated)
            return;

        freezeTurns =
            Mathf.Max(freezeTurns, duration);

        BattlePauseView.PlayGameplayCue("Audio/Gameplay/StatusAppliedCue", 0.52f);

        UpdateStatusVisual();

        Debug.Log(
            $"[FREEZE] Player bị đóng băng " +
            $"{freezeTurns} lượt."
        );
    }

    // =========================================
    // PROCESS TURN END DOT
    // =========================================

    public void ProcessTurnEndEffects()
    {
        if (cardEffectManager == null ||
            IsPlayerDefeated)
            return;

        // Kết thúc hiển thị trạng thái mất lượt.
        showingSkippedStun = false;
        showingSkippedFreeze = false;

        ProcessPoison();

        if (IsPlayerDefeated)
        {
            ClearAllStatuses();
            return;
        }

        ProcessBurn();

        if (IsPlayerDefeated)
        {
            ClearAllStatuses();
            return;
        }

        UpdateStatusVisual();
    }

    // =========================================
    // PROCESS POISON DAMAGE
    // =========================================

    private void ProcessPoison()
    {
        if (poisonTurns <= 0)
            return;

        cardEffectManager.TakeStatusDamage(
            poisonDamage
        );

        poisonTurns--;

        Debug.Log(
            $"[POISON DAMAGE] {poisonDamage} HP | " +
            $"Còn {poisonTurns} lượt."
        );

        if (poisonTurns <= 0)
        {
            poisonTurns = 0;
            poisonDamage = 0;
        }
    }

    // =========================================
    // PROCESS BURN DAMAGE
    // =========================================

    private void ProcessBurn()
    {
        if (burnTurns <= 0)
            return;

        cardEffectManager.TakeStatusDamage(
            burnDamage
        );

        burnTurns--;

        Debug.Log(
            $"[BURN DAMAGE] {burnDamage} HP | " +
            $"Còn {burnTurns} lượt."
        );

        if (burnTurns <= 0)
        {
            burnTurns = 0;
            burnDamage = 0;
        }
    }

    // =========================================
    // CHECK SKIPPED TURN
    // =========================================

    public bool ConsumeSkippedTurn()
    {
        if (IsPlayerDefeated)
            return false;

        bool hasStun = stunTurns > 0;
        bool hasFreeze = freezeTurns > 0;

        bool skipTurn = hasStun || hasFreeze;

        // Giữ màu trong khoảng Player bị mất lượt.
        showingSkippedStun = hasStun;
        showingSkippedFreeze = hasFreeze;

        if (hasStun)
        {
            stunTurns--;
            stunCleanseGracePending = false;
        }

        if (hasFreeze)
            freezeTurns--;

        if (skipTurn)
        {
            Debug.Log(
                "[STATUS] Player bị mất lượt!"
            );
        }

        UpdateStatusVisual();

        return skipTurn;
    }

    public bool ConsumeStunCleanseGrace()
    {
        if (stunTurns <= 0 || !stunCleanseGracePending)
            return false;

        stunCleanseGracePending = false;
        return true;
    }

    // =========================================
    // UPDATE STATUS VISUAL
    // =========================================

    public void UpdateStatusVisual()
    {
        if (statusVisual == null)
            return;

        statusVisual.SetStatuses(
            HasPoison,
            HasBurn,
            HasStun || showingSkippedStun,
            HasFreeze || showingSkippedFreeze
        );
    }

    // =========================================
    // REMOVE POISON
    // =========================================

    public void RemovePoison()
    {
        poisonDamage = 0;
        poisonTurns = 0;

        UpdateStatusVisual();
    }

    // =========================================
    // REMOVE BURN
    // =========================================

    public void RemoveBurn()
    {
        burnDamage = 0;
        burnTurns = 0;

        UpdateStatusVisual();
    }

    // =========================================
    // REMOVE STUN
    // =========================================

    public void RemoveStun()
    {
        stunTurns = 0;
        stunCleanseGracePending = false;
        showingSkippedStun = false;

        UpdateStatusVisual();
    }

    // =========================================
    // REMOVE FREEZE
    // =========================================

    public void RemoveFreeze()
    {
        freezeTurns = 0;
        showingSkippedFreeze = false;

        UpdateStatusVisual();
    }

    // =========================================
    // CLEAR ALL STATUSES
    // =========================================

    public void ClearAllStatuses()
    {
        poisonDamage = 0;
        poisonTurns = 0;

        burnDamage = 0;
        burnTurns = 0;

        stunTurns = 0;
        stunCleanseGracePending = false;
        freezeTurns = 0;

        showingSkippedStun = false;
        showingSkippedFreeze = false;

        UpdateStatusVisual();
    }
}
