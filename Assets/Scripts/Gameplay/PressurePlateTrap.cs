
using UnityEngine;
using System.Collections;

public class PressurePlateTrap : MonoBehaviour
{
    [Header("Trap Settings")]
    public float delayBeforeOpening = 0.5f;
    public float plateSinkDistance = 0.15f;
    public float plateSinkSpeed = 5f;

    [Header("Landing Point")]
    public Transform landingPoint;

    private bool activated;
    private Vector3 originalPosition;

    void Start()
    {
        originalPosition = transform.position;

        Debug.Log("Pressure plate ready: " + name);

        if (landingPoint == null)
        {
            Debug.LogError(
                "Assign TrapLandingPoint in the Inspector!", this);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Pressure plate touched by: " + other.name);

        CharacterController playerController =
            other.GetComponentInParent<CharacterController>();

        if (playerController == null)
        {
            playerController =
                other.transform.root.GetComponent<CharacterController>();
        }

        if (playerController == null)
        {
            Debug.Log("No CharacterController found on the detected object.");
            return;
        }

        if (activated)
            return;

        activated = true;
        StartCoroutine(ActivateTrap(playerController));
    }

    IEnumerator ActivateTrap(CharacterController playerController)
    {
        Vector3 targetPosition =
            originalPosition - Vector3.up * plateSinkDistance;

        while (Vector3.Distance(
            transform.position, targetPosition) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                plateSinkSpeed * Time.deltaTime);

            yield return null;
        }

        yield return new WaitForSeconds(delayBeforeOpening);

        if (landingPoint == null)
        {
            Debug.LogError("Landing Point is not assigned!");
            yield break;
        }

        // Reposition the FPS player safely.
        playerController.enabled = false;
        playerController.transform.position = landingPoint.position;
        playerController.enabled = true;

        Debug.Log("Player moved to the trap landing point.");

        gameObject.SetActive(false);
    }
}
