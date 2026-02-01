using UnityEngine;

/// <summary>
/// Main game manager that coordinates all game systems.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    public GridManager gridManager;
    public SlideController slideController;
    public InputHandler inputHandler;
    public GameUI gameUI;

    [Header("Game State")]
    public int currentTurn = 0;
    public bool isGameOver = false;

    [Header("Hero Stats")]
    public int heroMaxHP = 10;
    public int heroCurrentHP = 10;
    public int heroAttack = 1;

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
    }

    void Start()
    {
        InitializeGame();
    }

    void InitializeGame()
    {
        currentTurn = 0;
        isGameOver = false;
        heroCurrentHP = heroMaxHP;

        if (gameUI != null)
        {
            gameUI.UpdateHP(heroCurrentHP, heroMaxHP);
        }

        if (inputHandler != null)
        {
            inputHandler.OnSlideInput += OnPlayerMove;
        }

        Debug.Log("[GameManager] Game initialized!");
    }

    void OnDestroy()
    {
        if (inputHandler != null)
        {
            inputHandler.OnSlideInput -= OnPlayerMove;
        }
    }

    void OnPlayerMove(SlideDirection direction)
    {
        if (isGameOver) return;

        currentTurn++;
        Debug.Log($"[GameManager] Turn {currentTurn}");

        // The slide is handled by SlideController
        // Here we can add post-move logic like:
        // - Spawning new cards from the bucket
        // - Checking for boss spawn
        // - End turn processing
    }

    public void DamageHero(int damage)
    {
        heroCurrentHP -= damage;
        
        if (gameUI != null)
        {
            gameUI.UpdateHP(heroCurrentHP, heroMaxHP);
            gameUI.AddCombatLog($"Hero took {damage} damage!");
        }

        if (heroCurrentHP <= 0)
        {
            GameOver();
        }
    }

    public void HealHero(int amount)
    {
        heroCurrentHP = Mathf.Min(heroCurrentHP + amount, heroMaxHP);
        
        if (gameUI != null)
        {
            gameUI.UpdateHP(heroCurrentHP, heroMaxHP);
            gameUI.AddCombatLog($"Hero healed for {amount}!");
        }
    }

    void GameOver()
    {
        isGameOver = true;
        
        if (inputHandler != null)
        {
            inputHandler.inputEnabled = false;
        }

        if (gameUI != null)
        {
            gameUI.AddCombatLog("GAME OVER!");
        }

        Debug.Log($"[GameManager] Game Over! Survived {currentTurn} turns.");
    }
}
