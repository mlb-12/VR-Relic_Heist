using UnityEngine;
using UnityEngine.InputSystem;

public class RelicInteraction : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Interaction")]
    public float interactionDistance = 2f;

    private bool collected = false;

    public bool IsCollected()
    {
        return collected;
    }

    void Update()
    {
        if (collected || player == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= interactionDistance)
        {
            if (Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                CollectRelic();
            }
        }
    }

    void CollectRelic()
    {
        collected = true;

        Debug.Log("RELIC ACQUIRED!");

        // Hide the placeholder
        gameObject.SetActive(false);
    }
}