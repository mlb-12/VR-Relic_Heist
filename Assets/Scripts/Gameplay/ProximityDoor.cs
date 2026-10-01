using UnityEngine;

public class ProximityDoor : MonoBehaviour
{
    [Header("References")]
    public Transform player;

    public Transform doorTop;
    public Transform doorTop2;

    [Header("Door Settings")]
    public float activationDistance = 2.5f;
    public float openHeight = 1.5f;
    public float openSpeed = 3f;

    private Vector3 closedPosition1;
    private Vector3 openPosition1;

    private Vector3 closedPosition2;
    private Vector3 openPosition2;

    private void Start()
    {
        if (player == null)
        {
            Debug.LogError("Player is not assigned!");
            return;
        }

        if (doorTop == null)
        {
            Debug.LogError("Door Top is not assigned!");
            return;
        }

        if (doorTop2 == null)
        {
            Debug.LogError("Door Top 2 is not assigned!");
            return;
        }

        // Door 1
        closedPosition1 = doorTop.localPosition;
        openPosition1 = closedPosition1 + Vector3.up * openHeight;

        // Door 2
        closedPosition2 = doorTop2.localPosition;
        openPosition2 = closedPosition2 + Vector3.up * openHeight;
    }

    private void Update()
    {
        if (player == null ||
            doorTop == null ||
            doorTop2 == null)
            return;

        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        bool playerIsNear = distance <= activationDistance;

        Vector3 target1;
        Vector3 target2;

        if (playerIsNear)
        {
            target1 = openPosition1;
            target2 = openPosition2;
        }
        else
        {
            target1 = closedPosition1;
            target2 = closedPosition2;
        }

        // Move Door 1
        doorTop.localPosition = Vector3.Lerp(
            doorTop.localPosition,
            target1,
            openSpeed * Time.deltaTime
        );

        // Move Door 2
        doorTop2.localPosition = Vector3.Lerp(
            doorTop2.localPosition,
            target2,
            openSpeed * Time.deltaTime
        );
    }
}