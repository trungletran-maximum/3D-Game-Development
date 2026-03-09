using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public int score = 5;
    private TextMeshProUGUI scoreText;

    void Start()
    {
        scoreText = GetComponent<TextMeshProUGUI>();
        UpdateUI();
    }

    public void ChangeScore(int amount)
    {
        score += amount;
        score = Mathf.Clamp(score, 0, 20);
        UpdateUI();
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + score;
    }

    public int currentScore
    {
        get { return score; }
    }
}
