using UnityEngine;
using TMPro;

public class ExtractionPoint : MonoBehaviour
{
    [Header("Relic")]
    public RelicInteraction relic;

    [Header("Level Complete UI")]
    public GameObject completePanel;

    [Header("Final Score UI")]
    public TextMeshProUGUI finalScoreText;

    private bool levelComplete = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (levelComplete)
            return;

        if (relic == null)
        {
            Debug.LogWarning("Relic is not assigned!");
            return;
        }

        if (relic.IsCollected())
        {
            CompleteLevel();
        }
        else
        {
            Debug.Log("You need to collect the relic first!");
        }
    }

    private void CompleteLevel()
    {
        levelComplete = true;

        Debug.Log("LEVEL 1 COMPLETE! RELIC SECURED!");

        GameTimer gameTimer = FindFirstObjectByType<GameTimer>();

        if (gameTimer != null)
        {
            // Get final score BEFORE stopping timer
            int finalScore =
                Mathf.CeilToInt(gameTimer.GetRemainingTime());

            // Display final score
            if (finalScoreText != null)
            {
                finalScoreText.text = "SCORE: " + finalScore;
            }
            else
            {
                Debug.LogWarning("Final Score Text is not assigned!");
            }

            // Stop timer
            gameTimer.StopTimer();
        }
        else
        {
            Debug.LogError("GAME TIMER NOT FOUND!");
        }

        // Show complete panel
        if (completePanel != null)
        {
            completePanel.SetActive(true);
        }
        else
        {
            Debug.LogError("COMPLETE PANEL NOT ASSIGNED!");
        }
    }
}