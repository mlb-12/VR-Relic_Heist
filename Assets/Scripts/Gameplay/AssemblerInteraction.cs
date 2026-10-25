
using UnityEngine;

public class AssemblerInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public GameObject chronoRelic;
    public float interactionDistance = 4f;

    private bool hasAssembled;

    private void Update()
    {
        if (hasAssembled)
            return;

        if (!Input.GetMouseButtonDown(0))
            return;

        if (playerCamera == null || chronoRelic == null)
        {
            Debug.LogError(
                "AssemblerInteraction: Assign Player Camera and Chrono Relic."
            );
            return;
        }

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            if (hit.transform == transform ||
                hit.transform.IsChildOf(transform))
            {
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

                Debug.Log("Assembler activated!");
            }
        }
    }
}
