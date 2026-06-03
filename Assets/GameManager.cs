using UnityEngine;

public class WinManager : MonoBehaviour
{
    // Drag your win text here
    public GameObject winScreen;

    void Update()
    {
        // Find all enemies with the tag "Enemy"
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        // If no enemies remain
        if (enemies.Length == 0)
        {
            WinGame();
        }
    }

    void WinGame()
    {
        // Show win screen
        winScreen.SetActive(true);

        // Pause the game
        Time.timeScale = 0f;

        // Disable this script so it only happens once
        enabled = false;
    }
}