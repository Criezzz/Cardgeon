using UnityEngine;

/// <summary>
/// Simple test spawner to verify grid and slide mechanics work correctly.
/// Attach to a GameObject in the scene for testing.
/// </summary>
public class TestSpawner : MonoBehaviour
{
    [Header("References")]
    public GridManager gridManager;

    [Header("Spawn Settings")]
    public bool spawnOnStart = true;

    void Start()
    {
        if (gridManager == null)
            gridManager = GridManager.Instance;

        if (spawnOnStart)
        {
            SpawnTestCards();
        }
    }

    [ContextMenu("Spawn Test Cards")]
    public void SpawnTestCards()
    {
        if (gridManager == null)
        {
            Debug.LogError("GridManager not assigned!");
            return;
        }

        // Spawn Hero at center
        gridManager.SpawnCard(new Vector2Int(1, 1), CardType.Hero);

        // Spawn some enemies
        gridManager.SpawnCard(new Vector2Int(0, 0), CardType.Enemy);
        gridManager.SpawnCard(new Vector2Int(2, 2), CardType.Enemy);

        // Spawn an item
        gridManager.SpawnCard(new Vector2Int(0, 2), CardType.Item);

        Debug.Log("[TestSpawner] Test cards spawned!");
    }

    [ContextMenu("Clear All Cards")]
    public void ClearAllCards()
    {
        if (gridManager == null) return;

        for (int x = 0; x < gridManager.gridWidth; x++)
        {
            for (int y = 0; y < gridManager.gridHeight; y++)
            {
                gridManager.DestroyCard(new Vector2Int(x, y));
            }
        }

        Debug.Log("[TestSpawner] All cards cleared!");
    }

    [ContextMenu("Spawn Random Card")]
    public void SpawnRandomCard()
    {
        if (gridManager == null) return;

        var emptyPositions = gridManager.GetEmptyPositions();
        if (emptyPositions.Count == 0)
        {
            Debug.Log("[TestSpawner] No empty positions!");
            return;
        }

        Vector2Int randomPos = emptyPositions[Random.Range(0, emptyPositions.Count)];
        CardType randomType = (CardType)Random.Range(0, 3);
        
        gridManager.SpawnCard(randomPos, randomType);
        Debug.Log($"[TestSpawner] Spawned {randomType} at {randomPos}");
    }
}
