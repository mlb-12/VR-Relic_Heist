
using UnityEngine;

public class AssemblerInteraction : MonoBehaviour
{
    [Header("References")]
    public GameObject chronoRelic;

    [Header("Interaction Settings")]
    public KeyCode assembleKey = KeyCode.C;

    private bool hasAssembled;

    private void Update()
    {
        if (hasAssembled)
            return;

        // Wait until the player presses C.
        if (!Input.GetKeyDown(assembleKey))
            return;

        if (chronoRelic == null)
        {
            Debug.LogError(
                "AssemblerInteraction: Assign the Chrono Relic."
            );
            return;
        }

        ChronoRelicPickup pickup =
            chronoRelic.GetComponent<ChronoRelicPickup>();

        if (pickup == null)
        {
            Debug.LogError(
                "ChronoRelicPickup is missing from the relic parent."
            );
            return;
        }

        hasAssembled = true;

        chronoRelic.SetActive(true);
        pickup.StartAssembly();

        Debug.Log("Chrono Relic assembly activated!");
    }
}
