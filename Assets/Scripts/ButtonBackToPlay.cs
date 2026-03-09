using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonBackToPlay : MonoBehaviour
{
    public string playSceneName = "SampleScene";

    void Start()
    {
        // Lấy component Button gắn trên cùng GameObject
        Button btn = GetComponent<Button>();
        if(btn != null)
        {
            btn.onClick.AddListener(OnClickBackToPlay);
        }
    }

    void OnClickBackToPlay()
    {
        SceneManager.LoadScene(playSceneName);
    }
}
