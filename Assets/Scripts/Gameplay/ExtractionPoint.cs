using UnityEngine;

public class ExtractionPoint : MonoBehaviour
{
    [Header("Relic")]
    public RelicInteraction relic;

    [Header("Level Complete UI")]
    public GameObject completePanel;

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

        if (completePanel != null)
        {
            completePanel.SetActive(true);
        }
    }
}