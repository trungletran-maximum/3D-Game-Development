using UnityEngine;
using Ilumisoft.HealthSystem;

public class SpellAoE : MonoBehaviour
{
    [HideInInspector] public float damage = 25f;
    [HideInInspector] public LayerMask enemyLayer;
    [HideInInspector] public float aoeRadius = 2f;
    [HideInInspector] public bool destroyOnHit = false;

    private void OnTriggerEnter(Collider other)
    {
        if ((enemyLayer.value & (1 << other.gameObject.layer)) == 0)
            return;

        Collider[] hits = Physics.OverlapSphere(other.transform.position, aoeRadius, enemyLayer);
        foreach (Collider hit in hits)
        {
            HealthComponent hp = hit.GetComponentInParent<HealthComponent>();
            if (hp != null)
            {
                hp.ApplyDamage(damage);
                Debug.Log("🔥 Enemy HP after AoE spell: " + hp.CurrentHealth);
            }
        }

        if (destroyOnHit)
        {
            Destroy(gameObject);
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, aoeRadius);
    }
#endif
}
