using UnityEngine;
using System.Collections.Generic;

public class SlideController : MonoBehaviour
{
    public static SlideController Instance { get; private set; }

    [Header("References")]
    public GridManager gridManager;
    public InputHandler inputHandler;

    [Header("Settings")]
    public bool isSliding = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (gridManager == null)
            gridManager = GridManager.Instance;

        if (inputHandler == null)
            inputHandler = InputHandler.Instance;

        if (inputHandler != null)
        {
            inputHandler.OnSlideInput += OnSlideInput;
        }
    }

    void OnDestroy()
    {
        if (inputHandler != null)
        {
            inputHandler.OnSlideInput -= OnSlideInput;
        }
    }

    void OnSlideInput(SlideDirection direction)
    {
        if (isSliding) return;
        
        PerformSlide(direction);
    }

    /// <summary>
    /// Performs the global slide in the specified direction.
    /// Processing order is from destination to source to prevent logic bugs.
    /// </summary>
    public void PerformSlide(SlideDirection direction)
    {
        if (gridManager == null) return;

        isSliding = true;
        bool anyMoved = false;

        // Process in correct order: destination to source
        switch (direction)
        {
            case SlideDirection.Right:
                // Process columns from right to left (2 -> 1 -> 0)
                for (int x = gridManager.gridWidth - 2; x >= 0; x--)
                {
                    for (int y = 0; y < gridManager.gridHeight; y++)
                    {
                        if (ProcessCardSlide(new Vector2Int(x, y), direction))
                            anyMoved = true;
                    }
                }
                break;

            case SlideDirection.Left:
                // Process columns from left to right (0 -> 1 -> 2)
                for (int x = 1; x < gridManager.gridWidth; x++)
                {
                    for (int y = 0; y < gridManager.gridHeight; y++)
                    {
                        if (ProcessCardSlide(new Vector2Int(x, y), direction))
                            anyMoved = true;
                    }
                }
                break;

            case SlideDirection.Up:
                // Process rows from top to bottom (2 -> 1 -> 0)
                for (int y = gridManager.gridHeight - 2; y >= 0; y--)
                {
                    for (int x = 0; x < gridManager.gridWidth; x++)
                    {
                        if (ProcessCardSlide(new Vector2Int(x, y), direction))
                            anyMoved = true;
                    }
                }
                break;

            case SlideDirection.Down:
                // Process rows from bottom to top (0 -> 1 -> 2)
                for (int y = 1; y < gridManager.gridHeight; y++)
                {
                    for (int x = 0; x < gridManager.gridWidth; x++)
                    {
                        if (ProcessCardSlide(new Vector2Int(x, y), direction))
                            anyMoved = true;
                    }
                }
                break;
        }

        if (anyMoved)
        {
            Debug.Log($"[SlideController] Slide {direction} completed");
        }

        isSliding = false;
    }

    /// <summary>
    /// Process a single card's slide movement.
    /// Returns true if the card moved.
    /// </summary>
    private bool ProcessCardSlide(Vector2Int currentPos, SlideDirection direction)
    {
        Card card = gridManager.GetCard(currentPos);
        if (card == null) return false;

        Vector2Int dirVector = GetDirectionVector(direction);
        Vector2Int targetPos = currentPos + dirVector;

        // Check if target position is valid and empty
        if (!gridManager.IsValidPosition(targetPos))
            return false;

        Card targetCard = gridManager.GetCard(targetPos);

        if (targetCard == null)
        {
            // Empty space - move the card
            MoveCard(card, currentPos, targetPos);
            return true;
        }
        else
        {
            // Collision detected - handle interaction
            HandleCollision(card, targetCard);
            return false;
        }
    }

    private void MoveCard(Card card, Vector2Int from, Vector2Int to)
    {
        gridManager.RemoveCard(from);
        gridManager.SetCard(to, card);
        
        Vector3 worldPos = gridManager.GridToWorldPosition(to);
        card.SetGridPosition(to, worldPos);
    }

    /// <summary>
    /// Handle collision between two cards.
    /// This is where combat and item pickup logic will be implemented.
    /// </summary>
    private void HandleCollision(Card source, Card target)
    {
        // TODO: Implement collision logic based on card types
        // - Hero vs Enemy: Combat
        // - Hero vs Item: Pickup
        // - Enemy vs Item (usableByEnemy = true): Enemy consumes
        // - Enemy vs Item (usableByEnemy = false): Enemy becomes holder

        Debug.Log($"[SlideController] Collision: {source.cardType} at {source.gridPosition} -> {target.cardType} at {target.gridPosition}");
    }

    private Vector2Int GetDirectionVector(SlideDirection direction)
    {
        switch (direction)
        {
            case SlideDirection.Up:    return new Vector2Int(0, 1);
            case SlideDirection.Down:  return new Vector2Int(0, -1);
            case SlideDirection.Left:  return new Vector2Int(-1, 0);
            case SlideDirection.Right: return new Vector2Int(1, 0);
            default: return Vector2Int.zero;
        }
    }
}
