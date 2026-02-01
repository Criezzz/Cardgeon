using UnityEngine;

public enum CardType
{
    Hero,
    Enemy,
    Item
}

public class Card : MonoBehaviour
{
    [Header("Card Properties")]
    public CardType cardType = CardType.Enemy;
    public Vector2Int gridPosition;
    
    [Header("Item Settings")]
    [Tooltip("If TRUE: Enemies can consume this item. If FALSE: Enemies become Holders.")]
    public bool usableByEnemy = false;
    
    [Header("Stats")]
    public int hp = 1;
    public int attack = 1;
    
    [Header("Visual")]
    public SpriteRenderer spriteRenderer;
    public Color cardColor = Color.white;
    
    private Vector3 targetWorldPosition;
    private bool isSliding = false;
    private float slideSpeed = 10f;

    void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        UpdateVisual();
    }

    void Update()
    {
        if (isSliding)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetWorldPosition, slideSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, targetWorldPosition) < 0.01f)
            {
                transform.position = targetWorldPosition;
                isSliding = false;
            }
        }
    }

    public void SetGridPosition(Vector2Int newPosition, Vector3 worldPosition)
    {
        gridPosition = newPosition;
        targetWorldPosition = worldPosition;
        isSliding = true;
    }

    public void SetGridPositionImmediate(Vector2Int newPosition, Vector3 worldPosition)
    {
        gridPosition = newPosition;
        transform.position = worldPosition;
        targetWorldPosition = worldPosition;
        isSliding = false;
    }

    public bool IsSliding()
    {
        return isSliding;
    }

    private void UpdateVisual()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = cardColor;
        }
    }

    public void SetColor(Color color)
    {
        cardColor = color;
        UpdateVisual();
    }
}
