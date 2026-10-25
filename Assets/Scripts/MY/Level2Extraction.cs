
using UnityEngine;

public class Level2Extraction : MonoBehaviour
{
    public RelicInteraction relic;
    public GameObject completePanel;

    private bool levelCompleted = false;

    private void Start()
    {
        if (completePanel != null)
        {
            completePanel.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (levelCompleted)
            return;

        if (relic != null && relic.IsCollected())
        {
            levelCompleted = true;
            GameTimer timer = FindFirstObjectByType<GameTimer>();
            if (timer != null) timer.StopTimer();

            if (completePanel != null)
            {
                completePanel.SetActive(true);
            }

            Debug.Log("LEVEL 2 COMPLETE!");
        }
        else
        {
            Debug.Log("Collect the relic first!");
        }
    }
}
