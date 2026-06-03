using UnityEngine;
using TMPro;

public class EnemyCounter : MonoBehaviour
{
    // Drag your TextMeshPro text here
    public TextMeshProUGUI enemyText;

    void Update()
    {
        // Count enemies with the "Enemy" tag
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        // Update text
        enemyText.text = "Enemies Left: " + enemies.Length;
    }
}