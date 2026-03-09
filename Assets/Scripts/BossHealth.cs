using UnityEngine;

public class BossHealth : EnemyHealth
{
    [Header("Boss Settings")]
    [SerializeField] private float victoryDelay = 2.5f;
    [SerializeField] private string victorySceneName = "VictoryScene";

    protected override void Die()
    {
        if (IsDead) return;

        base.Die(); // vẫn chạy toàn bộ logic EnemyHealth (animation, disable, counter...)

        // --- CHỈ RIÊNG BOSS ---
        Debug.Log("👑 Boss defeated! Loading Victory...");

        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadScene(victorySceneName, victoryDelay);
        }
    }
}
