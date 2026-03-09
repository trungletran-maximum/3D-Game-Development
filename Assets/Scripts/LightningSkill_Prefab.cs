using System.Collections;
using UnityEngine;

public class LightningSkill_Prefab : MonoBehaviour
{
    [Header("FX")]
    public GameObject lightningPrefab;

    [Header("Strike Settings")]
    public float strikeHeight = 12f;
    public float damageRadius = 3f;
    public float damage = 50f;
    public float delayBeforeStrike = 0.15f;

    [Header("Input")]
    public KeyCode castKey = KeyCode.E;

    void Update()
    {
        if (Input.GetKeyDown(castKey))
        {
            Vector3 targetPos = GetTargetPosition();
            StartCoroutine(Strike(targetPos));
        }
    }

    IEnumerator Strike(Vector3 targetPos)
    {
        yield return new WaitForSeconds(delayBeforeStrike);

        Vector3 spawnPos = targetPos + Vector3.up * strikeHeight;
        GameObject lightning = Instantiate(lightningPrefab, spawnPos, Quaternion.identity);

        DealDamage(targetPos);

        Destroy(lightning, 2f);
    }

    Vector3 GetTargetPosition()
    {
        // đánh trước mặt player
        return transform.position + transform.forward * 4f;
    }

    void DealDamage(Vector3 center)
    {
        Collider[] hits = Physics.OverlapSphere(center, damageRadius);
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                hit.GetComponent<EnemyHealth>()?.ApplyDamage(damage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + transform.forward * 4f, damageRadius);
    }
}
