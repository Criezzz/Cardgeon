using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameUI : MonoBehaviour
{
    [Header("Panel References")]
    public RectTransform leftPanel;
    public RectTransform centerPanel;
    public RectTransform rightPanel;

    [Header("Left Panel - Player Stats")]
    public Slider hpBar;
    public TextMeshProUGUI hpText;
    public Transform inventoryContainer;

    [Header("Right Panel - Combat Log")]
    public TextMeshProUGUI combatLogText;
    public Transform passiveItemContainer;

    [Header("Settings")]
    public int maxLogLines = 10;

    private System.Collections.Generic.List<string> logMessages = new System.Collections.Generic.List<string>();

    void Start()
    {
        ClearCombatLog();
        UpdateHP(10, 10); // Default values
    }

    public void UpdateHP(int current, int max)
    {
        if (hpBar != null)
        {
            hpBar.maxValue = max;
            hpBar.value = current;
        }

        if (hpText != null)
        {
            hpText.text = $"HP: {current}/{max}";
        }
    }

    public void AddCombatLog(string message)
    {
        logMessages.Add(message);
        
        // Keep only the last maxLogLines
        while (logMessages.Count > maxLogLines)
        {
            logMessages.RemoveAt(0);
        }

        UpdateCombatLogDisplay();
    }

    public void ClearCombatLog()
    {
        logMessages.Clear();
        UpdateCombatLogDisplay();
    }

    private void UpdateCombatLogDisplay()
    {
        if (combatLogText != null)
        {
            combatLogText.text = string.Join("\n", logMessages);
        }
    }
}
