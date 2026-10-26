using UnityEngine;
using UnityEngine.InputSystem;

public class RelicInteraction : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Interaction")]
    public float interactionDistance = 2f;

    [Header("Relic Audio")]
    public AudioClip relicAcquiredSound;
    public float relicSoundVolume = 0.8f;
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
        if (relicAcquiredSound != null)
        {
            AudioSource.PlayClipAtPoint(
                relicAcquiredSound,
                transform.position,
                relicSoundVolume
            );
        }
        // Hide the placeholder
        gameObject.SetActive(false);
    }
}