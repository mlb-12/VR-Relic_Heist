using UnityEngine;

public class AutoDoorTop : MonoBehaviour
{
    [Header("Door Part")]
    public Transform doorTop;

    [Header("Movement")]
    public float openHeight = 1.5f;
    public float openSpeed = 3f;

    private Vector3 closedPosition;
    private Vector3 openPosition;

    private bool playerInside = false;

    private void Start()
    {
        if (doorTop == null)
        {
            Debug.LogError("Door Top is not assigned!");
            return;
        }

        closedPosition = doorTop.localPosition;
        openPosition = closedPosition + Vector3.up * openHeight;
    }

    private void Update()
    {
        if (doorTop == null)
            return;

        Vector3 targetPosition =
            playerInside ? openPosition : closedPosition;

        doorTop.localPosition = Vector3.Lerp(
            doorTop.localPosition,
            targetPosition,
            openSpeed * Time.deltaTime
        );
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
        }
    }
}