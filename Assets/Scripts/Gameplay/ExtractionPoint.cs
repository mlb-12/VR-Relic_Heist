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

    [Header("Next Level")]
    public string nextLevelName = "Level2";

    [Header("Main Menu")]
    public string mainMenuSceneName = "MainMenu";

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
            int finalScore = Mathf.CeilToInt(
                gameTimer.GetRemainingTime()
            );

            if (finalScoreText != null)
            {
                finalScoreText.text = "SCORE: " + finalScore;
            }
            else
            {
                Debug.LogWarning("Final Score Text is not assigned!");
            }

            gameTimer.StopTimer();
        }
        else
        {
            Debug.LogError("GAME TIMER NOT FOUND!");
        }

        if (completePanel != null)
        {
            completePanel.SetActive(true);
        }
        else
        {
            Debug.LogError("COMPLETE PANEL NOT ASSIGNED!");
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

