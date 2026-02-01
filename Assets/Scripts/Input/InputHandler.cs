using UnityEngine;
using System;

public enum SlideDirection
{
    Up,
    Down,
    Left,
    Right
}

public class InputHandler : MonoBehaviour
{
    public static InputHandler Instance { get; private set; }

    public event Action<SlideDirection> OnSlideInput;

    [Header("Settings")]
    public bool inputEnabled = true;
    public float inputCooldown = 0.15f;

    private float lastInputTime = 0f;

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

    void Update()
    {
        if (!inputEnabled) return;
        if (Time.time - lastInputTime < inputCooldown) return;

        SlideDirection? direction = null;

        // Check WASD and Arrow Keys
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            direction = SlideDirection.Up;
        }
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            direction = SlideDirection.Down;
        }
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            direction = SlideDirection.Left;
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            direction = SlideDirection.Right;
        }

        if (direction.HasValue)
        {
            lastInputTime = Time.time;
            OnSlideInput?.Invoke(direction.Value);
            Debug.Log($"[InputHandler] Slide input: {direction.Value}");
        }
    }
}
