using UnityEngine;

public class SpellHitTest : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("SPELL HIT: " + other.name);

        // Neu va cham voi bat ky Cube nao
        if (other.gameObject.GetComponent<BoxCollider>() != null)
        {
            Renderer r = other.GetComponent<Renderer>();
            if (r != null)
            {
                r.material.color = Color.red;
            }

            Debug.Log(">>> HIT A CUBE <<<");
        }
    }
}
