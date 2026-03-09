using UnityEngine;

public class CursorManager : MonoBehaviour
{
    private void Awake()
    {
        UnlockCursor();
    }

    private void Update()
    {
        if(Cursor.lockState != CursorLockMode.None || !Cursor.visible)
            UnlockCursor();
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
