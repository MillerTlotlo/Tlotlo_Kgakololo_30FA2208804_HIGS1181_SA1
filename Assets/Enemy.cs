using UnityEngine;

/// <summary>
/// Enemy AI for a turn-based game.
/// Enemy moves toward the player one tile at a time.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("Time between enemy moves.")]
    public float moveTime = 1f;

    private Rigidbody2D rb2D;
    private float moveTimer;

    private Transform player;

    private void Awake()
    {
        // Cache the Rigidbody2D component
        rb2D = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        // Find the player using the Player tag
        GameObject playerObj = GameObject.FindWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        else
        {
            Debug.LogError("Player not found! Make sure the Player object has the 'Player' tag.");
        }
    }

    private void Update()
    {
        // Stop if player is missing
        if (player == null)
            return;

        // Countdown timer
        moveTimer -= Time.deltaTime;

        // Move enemy after delay
        if (moveTimer <= 0f)
        {
            TakeTurn();
            moveTimer = moveTime;
        }
    }

    /// <summary>
    /// Enemy moves one tile toward the player.
    /// </summary>
    public void TakeTurn()
    {
        Vector2 currentPos = rb2D.position;
        Vector2 playerPos = player.position;

        Vector2 moveDirection = Vector2.zero;

        // Calculate distance to player
        float xDiff = playerPos.x - currentPos.x;
        float yDiff = playerPos.y - currentPos.y;

        // Move horizontally OR vertically
        if (Mathf.Abs(xDiff) > Mathf.Abs(yDiff))
        {
            moveDirection = new Vector2(Mathf.Sign(xDiff), 0);
        }
        else
        {
            moveDirection = new Vector2(0, Mathf.Sign(yDiff));
        }

        // Move one tile
        Vector2 targetPosition = currentPos + moveDirection;

        rb2D.MovePosition(targetPosition);

        Debug.Log("Enemy moved toward player.");
    }
}