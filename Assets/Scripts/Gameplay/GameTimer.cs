using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    public float startingTime = 60f;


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
    public int TimeTaken =>
    Mathf.CeilToInt(startingTime - currentTime);

    public int TimeRemaining =>
        Mathf.CeilToInt(currentTime);

    public int RelicBonusEarned =>
        relicRetrieved ? relicBonus : 0;

    public int TimeBonusEarned =>
        Mathf.CeilToInt(currentTime) * pointsPerSecondRemaining;

    public int LaserPenaltyTotal =>
        laserHits * laserHitPenalty;
    private float currentTime;
    private bool timerRunning = false;
    private bool levelEnded = false;
    private bool relicRetrieved = false;
    private int laserHits = 0;
    private int finalScore = 0;

    private const string HighScoreKey = "VRRelicHeist_Level1_HighScore";

    public int FinalScore => finalScore;
    public int LaserHits => laserHits;
    public bool IsTimerRunning => timerRunning;

    void Start()
    {
        currentTime = startingTime;
        timerRunning = true;

        UpdateTimerUI();
        UpdateHighScoreUI();

        Debug.Log("LEVEL STARTED | Starting time: " + startingTime);
    }

    void Update()
    {
        Debug.Log("Time scale: " + Time.timeScale);
        if (!timerRunning)
            return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            timerRunning = false;

            UpdateTimerUI();
            TimerFinished();
            return;
        }

        UpdateTimerUI();
    }

    void UpdateTimerUI()
    {
        int seconds = Mathf.CeilToInt(currentTime);

        if (timerText != null)
            timerText.text = "TIME: " + seconds;

        if (scoreText != null)
        {
            scoreText.text = levelEnded
                ? "SCORE: " + finalScore
                : "SCORE: " + CalculateCurrentScore();
        }
    }

    int CalculateCurrentScore()
    {
        int timeBonus = Mathf.CeilToInt(currentTime) *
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

        Debug.Log("SCORING | Relic retrieved: +" + relicBonus);

        UpdateTimerUI();
    }

    public void RegisterLaserHit()
    {
        if (levelEnded || !timerRunning)
            return;

        laserHits++;

        Debug.Log(
            "SCORING | Laser hit #" + laserHits +
            " | Penalty: -" + laserHitPenalty
        );

        UpdateTimerUI();
    }

    void TimerFinished()
    {
        if (levelEnded)
            return;

        levelEnded = true;
        finalScore = CalculateCurrentScore();

        Debug.Log("MISSION FAILED - TIME RAN OUT!");
        LogFinalScore(false);
        SaveHighScore();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (failedPanel != null)
            failedPanel.SetActive(true);

        UpdateTimerUI();
        UpdateHighScoreUI();
    }

    public void CompleteLevel()
    {
        if (levelEnded)
            return;

        levelEnded = true;
        timerRunning = false;

        int timeBonus = Mathf.CeilToInt(currentTime) *
                        pointsPerSecondRemaining;

        finalScore = Mathf.Max(
            0,
            completionBonus +
            (relicRetrieved ? relicBonus : 0) +
            timeBonus -
            (laserHits * laserHitPenalty)
        );

        Debug.Log("MISSION COMPLETED!");
        LogFinalScore(true);
        SaveHighScore();

        UpdateTimerUI();
        UpdateHighScoreUI();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void LogFinalScore(bool completed)
    {
        Debug.Log("========== MISSION SCORE ==========");
        Debug.Log("Result: " + (completed ? "COMPLETED" : "FAILED"));
        Debug.Log("Time taken: " +
                  Mathf.CeilToInt(startingTime - currentTime) + " seconds");
        Debug.Log("Time remaining: " +
                  Mathf.CeilToInt(currentTime) + " seconds");
        Debug.Log("Relic retrieved: " + relicRetrieved);
        Debug.Log("Laser hits: " + laserHits);
        Debug.Log("Final score: " + finalScore);
        Debug.Log("===================================");
    }

    void SaveHighScore()
    {
        int previousHighScore = PlayerPrefs.GetInt(HighScoreKey, 0);

        if (finalScore > previousHighScore)
        {
            PlayerPrefs.SetInt(HighScoreKey, finalScore);
            PlayerPrefs.Save();

            Debug.Log("NEW HIGH SCORE! " + finalScore);
        }
        else
        {
            Debug.Log("HIGH SCORE REMAINS: " + previousHighScore);
        }
    }

    void UpdateHighScoreUI()
    {
        if (highScoreText != null)
        {
            highScoreText.text =
                "HIGH SCORE: " +
                PlayerPrefs.GetInt(HighScoreKey, 0);
        }
    }

    public void ReduceTime(float amount)
    {
        if (!timerRunning || levelEnded)
            return;

        currentTime -= amount;

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            timerRunning = false;

            UpdateTimerUI();
            TimerFinished();
            return;
        }

        UpdateTimerUI();
    }

    public float GetRemainingTime()
    {
        return currentTime;
    }

    public void StopTimer()
    {
        if (!timerRunning)
            return;

        timerRunning = false;
        UpdateTimerUI();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("TIMER STOPPED");
    }


}
