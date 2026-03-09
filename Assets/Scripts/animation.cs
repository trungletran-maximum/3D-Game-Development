using UnityEngine;
using UnityEngine.SceneManagement; 

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float playSpeed = 15f;
    public float horizonSpeed = 10f;

    public float leftLimit = -44f;
    public float rightLimit = 3.5f;
    public float forwardLimit = 400f;

    private Rigidbody rb;
    private Vector3 moveInput;

    public ScoreManager scoreUI; 

    // Question 3: Game Over Scene
    public string gameOverSceneName = "GameOverScene";

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        float moveX = 0f;
        float moveZ = 0f;

        // MOVE
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            moveX = -horizonSpeed;

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            moveX = horizonSpeed;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            moveZ = playSpeed;

        // SCORE 
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            scoreUI.ChangeScore(-1);
            CheckGameOver();
        }

        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            scoreUI.ChangeScore(-2);
            CheckGameOver();
        }

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            scoreUI.ChangeScore(3);
            CheckGameOver();
        }

        moveInput = new Vector3(moveX, 0f, moveZ);
    }

    void FixedUpdate()
    {
        if (moveInput == Vector3.zero) return;

        Vector3 newPosition = rb.position + moveInput * Time.fixedDeltaTime;

        float clampedX = Mathf.Clamp(newPosition.x, leftLimit, rightLimit);
        float clampedZ = Mathf.Clamp(newPosition.z, rb.position.z, forwardLimit);

        rb.MovePosition(new Vector3(
            clampedX,
            rb.position.y,
            clampedZ
        ));
    }

    // Question 3: Game oover check
    void CheckGameOver()
    {
        if (scoreUI.currentScore <= 0 || scoreUI.currentScore >= 20)
        {
            SceneManager.LoadScene(gameOverSceneName);
        }
    }
}
