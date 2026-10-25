using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class RelicInteraction : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Interaction")]
    public float interactionDistance = 2f;

    [Header("Retrieval Prompt")]
    public GameObject retrievalPrompt;
    public TMP_Text retrievalPromptText;

    [Header("Relic Audio")]
    public AudioClip relicAcquiredSound;
    public float relicSoundVolume = 0.8f;

    private bool collected = false;

    public bool IsCollected()
    {
        return collected;
    }

    private void Start()
    {
        SetPromptVisible(false);
    }

    private void Update()
    {
        if (collected || player == null)
        {
            SetPromptVisible(false);
            return;
        }

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        bool inRange = distance <= interactionDistance;

        SetPromptVisible(inRange);

        if (inRange &&
            Keyboard.current != null &&
            Keyboard.current.fKey.wasPressedThisFrame)
        {
            CollectRelic();
        }
    }

    private void SetPromptVisible(bool visible)
    {
        if (retrievalPrompt != null &&
            retrievalPrompt.activeSelf != visible)
        {
            retrievalPrompt.SetActive(visible);
        }

        if (visible && retrievalPromptText != null)
        {
            retrievalPromptText.text =
                "<size=70%>RELIC DETECTED</size>\n" +
                "<b>[F] RETRIEVE RELIC</b>";
        }
    }

    private void CollectRelic()
    {
        collected = true;

        SetPromptVisible(false);

        Debug.Log("RELIC ACQUIRED!");

        if (relicAcquiredSound != null)
        {
            AudioSource.PlayClipAtPoint(
                relicAcquiredSound,
                transform.position,
                relicSoundVolume
            );
        }

        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        SetPromptVisible(false);
    }
}
