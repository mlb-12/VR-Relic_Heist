using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ExtractionPoint : MonoBehaviour
{
    [Header("Relic")]
    public RelicInteraction relic;

    [Header("Level Complete UI")]
    public GameObject completePanel;

    [Header("Final Score UI")]
    public TextMeshProUGUI finalScoreText;

    [Header("Extraction Effects")]
    public ExtractionEffects extractionEffects;

    [Header("Next Level")]
    public string nextLevelName = "Level2";

    [Header("Main Menu")]
    public string mainMenuSceneName = "MainMenu";

    private bool levelComplete = false;

    private void Start()
    {
        // Keep the completion panel hidden when the level starts.
        if (completePanel != null)
        {
            completePanel.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        TryCompleteLevel(other);
    }

    private void OnTriggerStay(Collider other)
    {
        // Also check while the player remains on the platform.
        // This helps if the player lands before collecting the relic.
        TryCompleteLevel(other);
    }

    private void TryCompleteLevel(Collider other)
    {
        if (levelComplete)
            return;

        // Detect the Player tag on the collider or its root.
        bool isPlayer =
            other.CompareTag("Player") ||
            other.transform.root.CompareTag("Player");

        if (!isPlayer)
            return;

        if (relic == null)
        {
            Debug.LogWarning("Relic is not assigned!");
            return;
        }

        if (!relic.IsCollected())
            return;

        CompleteLevel();
    }

    private void CompleteLevel()
    {
        if (levelComplete)
            return;

        levelComplete = true;

        Debug.Log("LEVEL 1 COMPLETE! RELIC SECURED!");

        // Activate the extraction effect.
        if (extractionEffects != null)
        {
            extractionEffects.ActivateExtraction();
        }
        else
        {
            Debug.LogWarning(
                "ExtractionEffects is not assigned!");
        }

        // Stop the security alarm and emergency effects.
        LightFlickers lightFlickers =
            FindFirstObjectByType<LightFlickers>();

        if (lightFlickers != null)
        {
            lightFlickers.StopSecurityAlarm();
        }

        // Finalize the score and update the saved high score.
        GameTimer gameTimer =
            FindFirstObjectByType<GameTimer>();

        if (gameTimer != null)
        {
            gameTimer.CompleteLevel();

            if (finalScoreText != null)
            {
                int highScore = PlayerPrefs.GetInt(
                    "VRRelicHeist_Level1_HighScore", 0);

                finalScoreText.text =
                    "FINAL SCORE: " + gameTimer.FinalScore +
                    "\nHIGH SCORE: " + highScore;
            }
            else
            {
                Debug.LogWarning(
                    "Final Score Text is not assigned!");
            }
        }
        else
        {
            Debug.LogError("GAME TIMER NOT FOUND!");
        }

        // Display the completion panel.
        if (completePanel != null)
        {
            completePanel.SetActive(true);
        }
        else
        {
            Debug.LogError(
                "COMPLETE PANEL NOT ASSIGNED!");
        }
    }

    public void LoadNextLevel()
    {
        if (string.IsNullOrEmpty(nextLevelName))
        {
            Debug.LogError("Next level name is empty!");
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(nextLevelName);
    }

    public void ReturnToMainMenu()
    {
        if (string.IsNullOrEmpty(mainMenuSceneName))
        {
            Debug.LogError("Main Menu scene name is empty!");
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
