using UnityEngine;

[DisallowMultipleComponent]
public class AutoAddSpellCollider : MonoBehaviour
{
    [Header("Auto Collider Settings")]
    public bool isTrigger = true;
    public float radiusMultiplier = 0.5f; // chỉnh to / nhỏ collider

    void Awake()
    {
        // Neu da co collider thi bo qua
        if (GetComponent<Collider>() != null)
            return;

        SphereCollider col = gameObject.AddComponent<SphereCollider>();
        col.isTrigger = isTrigger;

        // Tu tinh radius theo renderer
        Renderer rend = GetComponentInChildren<Renderer>();
        if (rend != null)
        {
            float maxSize = Mathf.Max(
                rend.bounds.size.x,
                rend.bounds.size.y,
                rend.bounds.size.z
            );
            col.radius = maxSize * radiusMultiplier;
        }
        else
        {
            col.radius = 1f; // fallback
        }
    }
}
