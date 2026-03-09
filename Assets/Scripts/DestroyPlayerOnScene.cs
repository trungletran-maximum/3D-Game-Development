using UnityEngine;
using UnityEngine.SceneManagement;

public class DestroyPlayerOnScene : MonoBehaviour
{
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "GameOver" || scene.name == "VictoryScene")
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
                Destroy(player);

            if (Camera.main != null)
                Destroy(Camera.main.gameObject);
        }
    }
}
