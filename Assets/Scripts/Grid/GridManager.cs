using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    [Header("Grid Settings")]
    public int gridWidth = 3;
    public int gridHeight = 3;
    public float cellSize = 1f; // 64px / 64 PPU = 1 Unity unit

    [Header("Prefabs")]
    public GameObject cardPrefab;

    [Header("Visual Debug")]
    public bool showGridGizmos = true;
    public Color gridColor = new Color(1f, 1f, 1f, 0.3f);

    private Card[,] grid;
    private Vector3 gridOrigin;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        InitializeGrid();
    }

    void InitializeGrid()
    {
        grid = new Card[gridWidth, gridHeight];
        
        // Center the grid on this object's position
        // Grid origin is bottom-left corner
        gridOrigin = transform.position - new Vector3(
            (gridWidth - 1) * cellSize * 0.5f,
            (gridHeight - 1) * cellSize * 0.5f,
            0
        );
    }

    public Vector3 GridToWorldPosition(Vector2Int gridPos)
    {
        return gridOrigin + new Vector3(gridPos.x * cellSize, gridPos.y * cellSize, 0);
    }

    public Vector2Int WorldToGridPosition(Vector3 worldPos)
    {
        Vector3 localPos = worldPos - gridOrigin;
        int x = Mathf.RoundToInt(localPos.x / cellSize);
        int y = Mathf.RoundToInt(localPos.y / cellSize);
        return new Vector2Int(x, y);
    }

    public bool IsValidPosition(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < gridWidth && pos.y >= 0 && pos.y < gridHeight;
    }

    public bool IsEmpty(Vector2Int pos)
    {
        if (!IsValidPosition(pos)) return false;
        return grid[pos.x, pos.y] == null;
    }

    public Card GetCard(Vector2Int pos)
    {
        if (!IsValidPosition(pos)) return null;
        return grid[pos.x, pos.y];
    }

    public void SetCard(Vector2Int pos, Card card)
    {
        if (!IsValidPosition(pos)) return;
        grid[pos.x, pos.y] = card;
    }

    public void RemoveCard(Vector2Int pos)
    {
        if (!IsValidPosition(pos)) return;
        grid[pos.x, pos.y] = null;
    }

    public List<Vector2Int> GetEmptyPositions()
    {
        List<Vector2Int> emptyPositions = new List<Vector2Int>();
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                if (grid[x, y] == null)
                {
                    emptyPositions.Add(new Vector2Int(x, y));
                }
            }
        }
        return emptyPositions;
    }

    public Card SpawnCard(Vector2Int pos, CardType type)
    {
        if (!IsValidPosition(pos) || !IsEmpty(pos)) return null;
        if (cardPrefab == null)
        {
            Debug.LogError("Card prefab is not assigned!");
            return null;
        }

        Vector3 worldPos = GridToWorldPosition(pos);
        GameObject cardObj = Instantiate(cardPrefab, worldPos, Quaternion.identity, transform);
        Card card = cardObj.GetComponent<Card>();
        
        if (card != null)
        {
            card.cardType = type;
            card.SetGridPositionImmediate(pos, worldPos);
            grid[pos.x, pos.y] = card;

            // Set color based on type for placeholder visuals
            switch (type)
            {
                case CardType.Hero:
                    card.SetColor(Color.green);
                    break;
                case CardType.Enemy:
                    card.SetColor(Color.red);
                    break;
                case CardType.Item:
                    card.SetColor(Color.yellow);
                    break;
            }
        }

        return card;
    }

    public void DestroyCard(Vector2Int pos)
    {
        Card card = GetCard(pos);
        if (card != null)
        {
            RemoveCard(pos);
            Destroy(card.gameObject);
        }
    }

    public int GetCardCount()
    {
        int count = 0;
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                if (grid[x, y] != null) count++;
            }
        }
        return count;
    }

    void OnDrawGizmos()
    {
        if (!showGridGizmos) return;

        Vector3 origin = Application.isPlaying ? gridOrigin : 
            transform.position - new Vector3(
                (gridWidth - 1) * cellSize * 0.5f,
                (gridHeight - 1) * cellSize * 0.5f,
                0
            );

        Gizmos.color = gridColor;

        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                Vector3 cellCenter = origin + new Vector3(x * cellSize, y * cellSize, 0);
                Gizmos.DrawWireCube(cellCenter, new Vector3(cellSize * 0.95f, cellSize * 0.95f, 0));
            }
        }
    }
}
