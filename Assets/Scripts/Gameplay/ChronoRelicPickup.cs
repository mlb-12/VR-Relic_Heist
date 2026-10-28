using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ChronoRelicPickup : MonoBehaviour
{
    public string victorySceneName = "Victory";
    public float victoryDelay = 1.5f;

    private bool isCollected = false;

    public void StartAssembly()
    {
        Debug.Log("Relic is ready. It will remain static.");
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("TRIGGER ENTERED by: " + other.name);

        bool isPlayer =
            other.CompareTag("Player") ||
            other.GetComponentInParent<CharacterController>() != null ||
            other.GetComponentInParent<ChronoRelicPickup>() == null &&
            other.transform.root.CompareTag("Player");

        if (!isPlayer)
        {
            Debug.Log("This collider was not identified as the player.");
            return;
        }

        if (isCollected)
            return;

        isCollected = true;
        Debug.Log("PLAYER DETECTED. Preparing Victory scene.");

        StartCoroutine(LoadVictoryScene());
    }

    private IEnumerator LoadVictoryScene()
    {
        yield return new WaitForSeconds(victoryDelay);

        Debug.Log("Loading scene: " + victorySceneName);
        SceneManager.LoadScene(victorySceneName);
    }
}