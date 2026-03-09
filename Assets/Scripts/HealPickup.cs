using UnityEngine;

public class HealPickup : MonoBehaviour
{
    [Range(0f, 1f)]
    public float healPercent = 0.5f;

    private void OnTriggerEnter(Collider other)
    {
        // Chỉ cho Player nhặt
        if (!other.CompareTag("Player")) return;

        // Lấy PlayerHealth trực tiếp
        PlayerHealth playerHP = other.GetComponentInParent<PlayerHealth>();

        if (playerHP == null)
        {
            Debug.LogWarning("❌ Player không có PlayerHealth");
            return;
        }

        float healAmount = playerHP.MaxHealth * healPercent;

        playerHP.AddHealth(healAmount);

        Debug.Log($"💊 Healed {healAmount} HP");

        Destroy(gameObject);
    }
}
