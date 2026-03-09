using UnityEngine;

public class SpellColliderTester : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("SPELL HIT: " + other.name);

        // Nếu va vào Cube test thì đổi màu
        if (other.CompareTag("TestCube"))
        {
            Renderer r = other.GetComponent<Renderer>();
            if (r != null)
            {
                r.material.color = Color.red;
            }
        }
    }
}
