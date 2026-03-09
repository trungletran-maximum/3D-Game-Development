using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;        
    public float distance = 40f;     
    public float height = 4f;       
    public float rotationSpeed = 200f;

    float currentX = 0f;
    float currentY = 10f;   // Mac dinh nang camera len 1 ti

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (!target) return;

        currentX += Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;
        currentY -= Input.GetAxis("Mouse Y") * rotationSpeed * Time.deltaTime;

        currentY = Mathf.Clamp(currentY, -10f, 60f);

        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        Vector3 direction = new Vector3(0, 0, -distance);

        // Tang diem nhin len vai nhan vat
        Vector3 pivot = target.position + Vector3.up * 1.5f;

        // Vi tri camera
        Vector3 position = pivot + Vector3.up * height + rotation * direction;

        transform.position = position;

        // Nhin vao vai/ lung tren nhan vat, khong nhin xuong chan
        transform.LookAt(pivot);
    }
}
