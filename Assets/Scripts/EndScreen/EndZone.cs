using System.Threading.Tasks;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EndZone : MonoBehaviour
{
    [Header("Trigger")]
    public Collider zone;

    [Header("End Screen")]
    public GameObject endPanel;
    public TMP_Text summaryText;
    public string emptyMessage = "Your inventory was empty.";
    public string mainMenuSceneName = "MainMenu";
    public bool pauseOnEnd = true;

    [Header("Debug")]
    public bool debugLogs = true;

    private bool ended;

    private void Awake()
    {
        if (zone == null)
            zone = GetComponent<Collider>();

        if (endPanel != null)
            endPanel.SetActive(false);

        if (zone == null)
            Debug.LogError("EndZone: No collider assigned!", this);
    }

    private void Update()
    {
        if (ended || zone == null)
            return;

        PlayerHealth player = PlayerHealth.Instance;

        if (player == null || player.IsDead)
            return;

        Collider[] playerColliders =
            player.GetComponentsInChildren<Collider>();

        bool playerInside = false;

        foreach (Collider playerCollider in playerColliders)
        {
            if (playerCollider == zone)
                continue;

            if (zone.bounds.Intersects(playerCollider.bounds))
            {
                playerInside = true;
                break;
            }
        }

        if (playerColliders.Length == 0)
        {
            playerInside = zone.bounds.Contains(
                player.transform.position
            );
        }

        if (playerInside)
        {
            if (debugLogs)
                Debug.Log("EndZone: Player reached the exit!");

            EndGame();
        }
    }

    private void EndGame()
    {
        if (ended) return;

        ended = true;

        // Display inventory summary immediately.
        if (summaryText != null)
            summaryText.text = BuildSummary();

        if (Inventory.Instance != null)
        {
            Inventory.Instance.SetInventoryOpen(false);
            Inventory.Instance.enabled = false;
        }

        if (PlayerMove.Instance != null)
        {
            PlayerMove.Instance.updatingRotation = false;
            PlayerMove.Instance.enabled = false;
        }

        if (Meele.Instance != null)
        {
            Meele.Instance.updatingRotation = false;
            Meele.Instance.enabled = false;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Show the end screen.
        if (endPanel != null)
            endPanel.SetActive(true);

        // Pause gameplay if requested.
        if (pauseOnEnd)
            Time.timeScale = 0f;

        if (debugLogs)
            Debug.Log("EndZone: Game completed!");

        // Start the five-second countdown.
        LoadNextLevelAfterDelay();
    }

    private string BuildSummary()
    {
        if (Inventory.Instance == null)
            return emptyMessage;

        var totals = Inventory.Instance.GetInventoryTotals();

        if (totals.Count == 0)
            return emptyMessage;

        StringBuilder sb = new StringBuilder();
        int total = 0;

        foreach (var pair in totals)
        {
            string itemName = string.IsNullOrEmpty(pair.Key.itemName)
                ? pair.Key.name
                : pair.Key.itemName;

            sb.AppendLine($"{itemName}: {pair.Value}");
            total += pair.Value;
        }

        sb.AppendLine();
        sb.Append($"Total items: {total}");

        return sb.ToString();
    }

    private async void LoadNextLevelAfterDelay()
    {
        await Task.Delay(5000);

        Time.timeScale = 1f;

        NextLevel();
    }

    private void NextLevel()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex + 1
        );
    }
}
