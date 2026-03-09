using UnityEngine;

public class FloatUpDown : MonoBehaviour
{
    public float height = 0.5f;
    public float speed = 2f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float y = Mathf.Sin(Time.time * speed) * height;
        transform.position = startPos + Vector3.up * y;
        transform.Rotate(Vector3.up * 50f * Time.deltaTime);
    }
}
