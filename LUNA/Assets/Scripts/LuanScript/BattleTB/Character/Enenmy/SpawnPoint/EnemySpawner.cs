
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    [SerializeField] private GameObject[] enemyPrefabs;

    [Header("Spawn Point")]
    [SerializeField] private Transform spawnPoint;

    [Header("Managers")]
    [SerializeField] private CardEffectManager cardEffectManager;

    [Header("Spawn Settings")]
    [SerializeField] private bool spawnOnStart = true;

    private GameObject currentEnemy;

    private void Start()
    {
        if (!spawnOnStart)
            return;

        // RoundManager selects the stage, round and difficulty in its own Start.
        // A default spawn here could run afterward and silently replace that encounter
        // with enemy 0 at Normal difficulty, depending on Unity's Start ordering.
        if (FindFirstObjectByType<RoundManager>() != null)
            return;

        SpawnEnemy(0, GameSession.CurrentDifficulty);
    }

    // =====================================
    // SPAWN ENEMY
    // =====================================

    public void SpawnEnemy(int enemyIndex, Difficulty difficulty = Difficulty.Normal)
    {
        if (enemyPrefabs == null ||
            enemyIndex < 0 ||
            enemyIndex >= enemyPrefabs.Length)
        {
            Debug.LogError(
                "Enemy Index không hợp lệ!"
            );

            return;
        }

        if (spawnPoint == null ||
            enemyPrefabs[enemyIndex] == null ||
            cardEffectManager == null)
        {
            Debug.LogError(
                "Thiếu tham chiếu EnemySpawner!"
            );

            return;
        }

        // Xóa Enemy cũ.
        if (currentEnemy != null)
        {
            DespawnCurrentEnemy();
        }

        // Spawn Enemy mới.
        currentEnemy = Instantiate(
            enemyPrefabs[enemyIndex],
            spawnPoint.position,
            spawnPoint.rotation
        );

        // Căn chỉnh vị trí Enemy.
        AlignEnemySpawnPoint();

        // Ưu tiên EnemyHealth trên GameObject cha.
        EnemyHealth health =
            GetCurrentEnemyHealth();

        if (health == null)
        {
            Debug.LogError(
                "Enemy Prefab chưa có EnemyHealth!"
            );

            Destroy(currentEnemy);
            currentEnemy = null;

            cardEffectManager.SetCurrentEnemy(null);

            return;
        }

        health.ConfigureEncounter(difficulty);

        // Lấy EnemyAttack.
        EnemyAttack attack =
            GetCurrentEnemyAttack();

        if (attack != null)
        {
            attack.SetCardEffectManager(
                cardEffectManager
            );
        }
        else
        {
            Debug.LogWarning(
                "Enemy mới chưa có EnemyAttack!"
            );
        }

        // Kết nối Enemy với CardEffectManager.
        cardEffectManager.SetCurrentEnemy(health);

        // Kiểm tra có phải Boss Elsa không.
        ElsaBossHealth elsaBoss =
            currentEnemy.GetComponent<ElsaBossHealth>();

        if (elsaBoss != null)
        {
            Debug.Log(
                $"[EnemySpawner] Spawn Elsa Boss" +
                $" | Phase: {elsaBoss.CurrentPhase}" +
                $" | HP: {health.CurrentHP}/{health.MaxHP}"
            );
        }
        else
        {
            Debug.Log(
                $"Spawn {currentEnemy.name} | " +
                $"HP: {health.CurrentHP}/{health.MaxHP}"
            );
        }
    }

    // =====================================
    // ALIGN ENEMY SPAWN POINT
    // =====================================

    private void AlignEnemySpawnPoint()
    {
        if (currentEnemy == null ||
            spawnPoint == null)
        {
            return;
        }

        Transform enemyPointSpawn =
            FindEnemySpawnPoint();

        // Không có PointSpawn thì giữ vị trí cũ.
        if (enemyPointSpawn == null)
            return;

        // Tính khoảng cách cần bù.
        Vector3 offset =
            spawnPoint.position -
            enemyPointSpawn.position;

        // Căn chỉnh Enemy.
        currentEnemy.transform.position += offset;

        Debug.Log(
            $"{currentEnemy.name}: " +
            $"Đã căn chỉnh PointSpawn!"
        );
    }

    // =====================================
    // FIND ENEMY SPAWN POINT
    // =====================================

    private Transform FindEnemySpawnPoint()
    {
        if (currentEnemy == null)
            return null;

        ElsaBossHealth elsaBoss =
            currentEnemy.GetComponent<ElsaBossHealth>();

        // =================================
        // ELSA BOSS
        // =================================

        if (elsaBoss != null)
        {
            // Ưu tiên PointSpawn chung
            // nằm trực tiếp dưới Elsa_Boss.
            Transform rootPoint =
                currentEnemy.transform.Find("PointSpawn");

            if (rootPoint != null)
            {
                return rootPoint;
            }

            // Nếu chưa có PointSpawn chung,
            // tìm trong dạng đang Active.
            Transform[] activeChildren =
                currentEnemy.GetComponentsInChildren
                    <Transform>(false);

            foreach (Transform child in activeChildren)
            {
                if (child.name == "PointSpawn")
                {
                    return child;
                }
            }

            Debug.LogWarning(
                "[EnemySpawner] Elsa chưa có PointSpawn!"
            );

            return null;
        }

        // =================================
        // NORMAL ENEMY
        // =================================

        // Giữ cách tìm PointSpawn cũ.
        Transform[] children =
            currentEnemy.GetComponentsInChildren
                <Transform>(true);

        foreach (Transform child in children)
        {
            if (child.name == "PointSpawn")
            {
                return child;
            }
        }

        return null;
    }

    // =====================================
    // DESPAWN ENEMY
    // =====================================

    public void DespawnCurrentEnemy()
    {
        // Ngắt liên kết với Enemy cũ.
        if (cardEffectManager != null)
        {
            cardEffectManager.SetCurrentEnemy(null);
        }

        // Xóa Enemy cũ.
        if (currentEnemy != null)
        {
            Destroy(currentEnemy);
            currentEnemy = null;
        }

        Debug.Log(
            "EnemySpawner: Đã xóa Enemy cũ!"
        );
    }

    // =====================================
    // GET CURRENT ENEMY ATTACK
    // =====================================

    public EnemyAttack GetCurrentEnemyAttack()
    {
        if (currentEnemy == null)
            return null;

        // Ưu tiên Component trên GameObject cha.
        EnemyAttack attack =
            currentEnemy.GetComponent<EnemyAttack>();

        if (attack != null)
        {
            return attack;
        }

        // Hỗ trợ cấu trúc Enemy cũ.
        return currentEnemy.GetComponentInChildren
            <EnemyAttack>(true);
    }

    // =====================================
    // GET CURRENT ENEMY HEALTH
    // =====================================

    public EnemyHealth GetCurrentEnemyHealth()
    {
        if (currentEnemy == null)
            return null;

        // Ưu tiên Component trên GameObject cha.
        EnemyHealth health =
            currentEnemy.GetComponent<EnemyHealth>();

        if (health != null)
        {
            return health;
        }

        // Hỗ trợ cấu trúc Enemy cũ.
        return currentEnemy.GetComponentInChildren
            <EnemyHealth>(true);
    }
}
