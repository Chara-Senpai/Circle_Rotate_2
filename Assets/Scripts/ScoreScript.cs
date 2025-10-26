using UnityEngine;

public class ScoreScript : MonoBehaviour
{

    public int scoreValue = 1;
    public ScoreManager scoreManager;

    private void Awake()
    {
        // Find the ScoreManager in the scene automatically
        scoreManager = Object.FindFirstObjectByType<ScoreManager>();

        if (scoreManager == null)
        {
            Debug.LogError("ScoreManager not found in the scene!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (scoreManager != null)
            {
                scoreManager.Addscore(scoreValue);
            }
            Destroy(gameObject); // Destroy the collectible
        }
    }
}

