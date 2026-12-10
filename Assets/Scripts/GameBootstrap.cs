using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    public GameObject enemyPrefab;
    public int enemyCount = 5;

    static readonly Vector3[] SpawnOffsets =
    {
        new Vector3(10f, 0f, 8f),
        new Vector3(-12f, 0f, 6f),
        new Vector3(14f, 0f, -9f),
        new Vector3(-8f, 0f, -11f),
        new Vector3(4f, 0f, 16f)
    };

    void Awake()
    {
        if (FindFirstObjectByType<AmmoHUD>() == null)
        {
            var hud = new GameObject("AmmoHUD");
            hud.AddComponent<AmmoHUD>();
        }
    }

    void Start()
    {
        SpawnEnemies();
    }

    void SpawnEnemies()
    {
        if (enemyPrefab == null)
            return;

        RuntimeAnimatorController controller = null;
        var playerAnim = GetComponentInChildren<Animator>();
        if (playerAnim != null)
            controller = playerAnim.runtimeAnimatorController;

        int count = Mathf.Min(enemyCount, SpawnOffsets.Length);
        for (int i = 0; i < count; i++)
        {
            Vector3 pos = transform.position + SpawnOffsets[i];
            pos.y = transform.position.y;
            var enemy = Instantiate(enemyPrefab, pos, Quaternion.identity);
            enemy.name = "Enemy_" + (i + 1);
            PrepareEnemy(enemy, controller);
        }
    }

    static void PrepareEnemy(GameObject enemy, RuntimeAnimatorController controller)
    {
        enemy.tag = "Enemy";
        SetLayerRecursively(enemy.transform, LayerMask.NameToLayer("Enemy"));

            foreach (var cam in enemy.GetComponentsInChildren<Camera>(true))
                Destroy(cam);

        foreach (var mb in enemy.GetComponents<MonoBehaviour>())
        {
            if (mb is PlayerController || mb is PlayerCombat || mb is GameBootstrap)
                Destroy(mb);
        }

        var cc = enemy.GetComponent<CharacterController>();
        if (cc == null)
            cc = enemy.AddComponent<CharacterController>();
        cc.height = 2f;
        cc.radius = 0.45f;
        cc.center = new Vector3(0f, 1f, 0f);

        if (enemy.GetComponent<Health>() == null)
            enemy.AddComponent<Health>();

        if (enemy.GetComponent<EnemyAI>() == null)
            enemy.AddComponent<EnemyAI>();

        var anim = enemy.GetComponentInChildren<Animator>();
        if (anim != null && controller != null)
        {
            anim.runtimeAnimatorController = controller;
            anim.applyRootMotion = false;
        }
    }

    static void SetLayerRecursively(Transform root, int layer)
    {
        if (layer < 0)
            return;

        root.gameObject.layer = layer;
        for (int i = 0; i < root.childCount; i++)
            SetLayerRecursively(root.GetChild(i), layer);
    }
}
