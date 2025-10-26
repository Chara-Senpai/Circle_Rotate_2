using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{

    public int initialScore = 0;
    public TextMeshProUGUI scoreText;

    private void Awake()
    {
        UpdateUI(); // Ensure UI is correct at start
    }
    public void Addscore(int amount)
    {
        initialScore += amount;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + initialScore;
    }
}
