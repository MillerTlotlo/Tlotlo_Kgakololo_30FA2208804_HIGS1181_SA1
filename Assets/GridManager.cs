using UnityEngine;
using UnityEngine.Tilemaps;

public class GridManager : MonoBehaviour
{
    // Singleton instance
    public static GridManager Instance;

    [Header("Grid Size")]
    public int width = 10;
    public int height = 10;

    [Header("Tile Settings")]
    public GameObject tilePrefab;

    [Header("Obstacle Settings")]
    public LayerMask obstacleLayer;

    private void Awake()
    {
        // Set singleton instance
        Instance = this;
    }

    private void Start()
    {
        GenerateGrid();
    }

    void GenerateGrid()
    {
        // Create grid tiles
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 spawnPosition =
                    new Vector3(x, y, 0);

                GameObject tile = Instantiate(
                    tilePrefab,
                    spawnPosition,
                    Quaternion.identity
                );

                // Rename tiles for organization
                tile.name = "Tile " + x + ", " + y;

              
            }
        }
    }

    // Check if a position can be walked on
    public bool IsWalkable(Vector2Int position)
    {
        // Prevent movement outside grid
        if (position.x < 0 || position.x >= width ||
            position.y < 0 || position.y >= height)
        {
            return false;
        }

        // Check for obstacles
        Collider2D hit = Physics2D.OverlapPoint(
            new Vector2(position.x, position.y),
            obstacleLayer
        );

        // Walkable if no obstacle found
        return hit == null;
    }
}