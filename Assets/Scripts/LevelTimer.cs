
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    public float startingTime = 180f;

    [Header("Scoring")]
    public int completionBonus = 500;
    public int relicBonus = 500;
    public int pointsPerSecondRemaining = 10;
    public int laserHitPenalty = 100;

    [Header("UI")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public GameObject failedPanel;

    [Header("Player")]
    public MonoBehaviour playerController;

    private float currentTime;
    private bool timerRunning;
    private bool levelEnded;
    private bool relicRetrieved;
    private int laserHits;
    private int finalScore;

    private const string HighScoreKey = "VRRelicHeist_Level1_HighScore";

    public int FinalScore => finalScore;
    public int LaserHits => laserHits;
    public bool IsTimerRunning => timerRunning;

    void Start()
    {
        Time.timeScale = 1f;

        currentTime = startingTime;
        timerRunning = true;
        levelEnded = false;
        relicRetrieved = false;
        laserHits = 0;
        finalScore = 0;

        if (failedPanel != null)
            failedPanel.SetActive(false);

        if (playerController != null)
            playerController.enabled = true;

        UpdateTimerUI();
        UpdateHighScoreUI();

        Debug.Log("LEVEL STARTED: " + startingTime);
    }

    void Update()
    {
        if (!timerRunning || levelEnded)
            return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            UpdateTimerUI();
            TimerFinished();
            return;
        }

        UpdateTimerUI();
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
            timerText.text = "TIME: " +
                Mathf.CeilToInt(currentTime);

        if (scoreText != null)
        {
            int score = levelEnded
                ? finalScore
                : CalculateCurrentScore();

            scoreText.text = "SCORE: " + score;
        }
    }

    int CalculateCurrentScore()
    {
        int timeBonus =
            Mathf.CeilToInt(currentTime) *
            pointsPerSecondRemaining;

        int score = timeBonus;

        if (relicRetrieved)
            score += relicBonus;

        score -= laserHits * laserHitPenalty;

        return Mathf.Max(0, score);
    }

    public void RegisterRelicRetrieved()
    {
        if (levelEnded || relicRetrieved)
            return;

        relicRetrieved = true;

        Debug.Log("RELIC RETRIEVED: +" + relicBonus);
        UpdateTimerUI();
    }

    public void RegisterLaserHit()
    {
        if (levelEnded || !timerRunning)
            return;

        laserHits++;

        Debug.Log("LASER HIT: -" + laserHitPenalty + " points");
        UpdateTimerUI();
    }

    public void ReduceTime(float amount)
    {
        if (!timerRunning || levelEnded)
            return;

        currentTime -= amount;

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            UpdateTimerUI();
            TimerFinished();
            return;
        }

        UpdateTimerUI();
    }

    void TimerFinished()
    {
        if (levelEnded)
            return;

        levelEnded = true;
        timerRunning = false;

        finalScore = CalculateCurrentScore();

        Debug.Log("MISSION FAILED - TIME RAN OUT!");
        Debug.Log("FINAL SCORE: " + finalScore);

        SaveHighScore();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (failedPanel != null)
            failedPanel.SetActive(true);
        else
            Debug.LogError("FailedPanel is not assigned!");

        if (playerController != null)
            playerController.enabled = false;

        Time.timeScale = 0f;

        UpdateTimerUI();
        UpdateHighScoreUI();
    }

    public void CompleteLevel()
    {
        if (levelEnded)
            return;

        levelEnded = true;
        timerRunning = false;

        finalScore = Mathf.Max(
            0,
            completionBonus +
            (relicRetrieved ? relicBonus : 0) +
            Mathf.CeilToInt(currentTime) *
                pointsPerSecondRemaining -
            laserHits * laserHitPenalty
        );

        Debug.Log("MISSION COMPLETED!");
        Debug.Log("FINAL SCORE: " + finalScore);

        SaveHighScore();
        UpdateTimerUI();
        UpdateHighScoreUI();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void SaveHighScore()
    {
        int previous = PlayerPrefs.GetInt(HighScoreKey, 0);

        if (finalScore > previous)
        {
            PlayerPrefs.SetInt(HighScoreKey, finalScore);
            PlayerPrefs.Save();

            Debug.Log("NEW HIGH SCORE: " + finalScore);
        }
    }

    void UpdateHighScoreUI()
    {
        if (highScoreText != null)
        {
            highScoreText.text = "HIGH SCORE: " +
                PlayerPrefs.GetInt(HighScoreKey, 0);
        }
    }

    public float GetRemainingTime()
    {
        return currentTime;
    }

    public void StopTimer()
    {
        timerRunning = false;
        UpdateTimerUI();
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;

        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }
}
