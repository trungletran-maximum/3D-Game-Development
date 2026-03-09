using UnityEngine;

public class EnemyCounter : MonoBehaviour
{
    public static EnemyCounter Instance;

    [Header("Win Condition")]
    public int killToWin = 10;   // So enemy can giet (chinh trong Inspector)
    public bool hasCompleted = false;

    [Header("Runtime Info")]
    public int killCount = 0;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    public void AddKill()
    {
        if (hasCompleted) return; // da win roi thi khong dem nua

        killCount++;

        Debug.Log("Enemy killed: " + killCount + " / " + killToWin);

        if (killCount >= killToWin)
        {
            hasCompleted = true;
            OnStageCompleted();
        }
    }

    void OnStageCompleted()
    {
        Debug.Log("🎉 STAGE COMPLETED! All enemies defeated!");
    }
}
