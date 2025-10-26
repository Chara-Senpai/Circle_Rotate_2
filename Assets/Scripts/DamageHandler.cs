using UnityEngine;

public class DamageHandler : MonoBehaviour
{
  // Reference to your Game Over UI panel
    public GameObject gameOverPanel;

    private bool isDead = false;

    // This method is called when the player enters a trigger collider (enemy collider must be trigger or vice versa)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDead) return; // Prevent multiple triggers

        // Check if the collider belongs to an enemy
        if (collision.gameObject.CompareTag("Enemy"))
        {
            isDead = true;
            GameOver();
        }
    }

    // Game Over logic
    private void GameOver()
    {
        // Show the Game Over panel
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        // Optionally pause the game
        Time.timeScale = 0f;

        // You can add other game over logic here
    }
}
