using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    [Header("Core Systems")]
    public GridManager gridManager;
    public ComponentBench bench;
    public CardHand cardHand;
    public EnemyController enemy;
    public GameObject componentTokenPrefab;


    [Header("UI")]
    public UnityEngine.UI.Text enemyHpText;
    public GameObject victoryPanel;
    public GameObject defeatPanel;

    void Start()
    {
        StartEncounter();
    }

    public void StartEncounter()
    {
        // Initialize systems and wire references
        if (gridManager != null)
        {
            gridManager.InitializeGrid(gridManager.rows, gridManager.cols);
        }

        if (bench != null)
        {
            bench.cardHand = cardHand;
            bench.componentTokenPrefab = componentTokenPrefab; // ensure prefab assigned
        }

        if (enemy != null)
        {
            enemy.gameState = this;
            enemy.ResetEnemy();
            UpdateEnemyUI();
        }

        // Hide end panels
        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (defeatPanel != null) defeatPanel.SetActive(false);
    }

    public void EndEncounter(bool victory)
    {
        // Stop input and show result UI
        if (gridManager != null) gridManager.enabled = false;
        if (victory)
        {
            if (victoryPanel != null) victoryPanel.SetActive(true);
        }
        else
        {
            if (defeatPanel != null) defeatPanel.SetActive(true);
        }
        Debug.Log("Encounter ended. Victory: " + victory);
    }

    void Update()
    {
        // Update UI elements each frame (lightweight)
        UpdateEnemyUI();
    }

    private void UpdateEnemyUI()
    {
        if (enemyHpText != null && enemy != null)
        {
            enemyHpText.text = $"Enemy HP: {enemy.HP}/{enemy.maxHP}";
        }
    }
}


