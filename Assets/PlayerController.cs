using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Vector2Int gridPosition;

    private void Start()
    {
        // Set starting grid position
        gridPosition = new Vector2Int(
            Mathf.RoundToInt(transform.position.x),
            Mathf.RoundToInt(transform.position.y)
        );
    }

    void Update()
    {
        Vector2Int moveDirection = Vector2Int.zero;

        // WASD Input
        if (Input.GetKeyDown(KeyCode.W))
        {
            moveDirection = Vector2Int.up;
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            moveDirection = Vector2Int.down;
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            moveDirection = Vector2Int.left;
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            moveDirection = Vector2Int.right;
        }

        // Move if a key was pressed
        if (moveDirection != Vector2Int.zero)
        {
            Move(moveDirection);
        }
    }

    void Move(Vector2Int direction)
    {
        Vector2Int targetPosition =
            gridPosition + direction;

        // Check if walkable
        if (GridManager.Instance.IsWalkable(targetPosition))
        {
            gridPosition = targetPosition;

            transform.position =
                new Vector3(
                    gridPosition.x,
                    gridPosition.y,
                    0
                );
        }
    }
}