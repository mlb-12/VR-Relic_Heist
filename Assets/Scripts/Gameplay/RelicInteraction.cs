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

    [Header("Extraction Objective Prompt")]
    public ExtractionPromptFade extractionPromptFader;

    [Header("Relic Audio")]
    public AudioClip relicAcquiredSound;
    public float relicSoundVolume = 0.8f;

    [Header("Camera Effect")]
    public CameraShake cameraShake;

    [Header("Drawer")]
    public RelicDrawer relicDrawer;

    private bool collected = false;
    private RelicPickupAnimation pickupAnimation;

    public bool IsCollected()
    {
        return collected;
    }

    private void Start()
    {
        pickupAnimation = GetComponent<RelicPickupAnimation>();

        if (relicDrawer == null)
        {
            relicDrawer = GetComponentInParent<RelicDrawer>();
        }

        SetPromptVisible(false);
    }

    private void Update()
    {
        if (collected || player == null)
        {
            SetPromptVisible(false);
            return;
        }

        // Wait until the drawer reveals the relic.
        if (relicDrawer == null || !relicDrawer.IsRevealed())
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

    private void ShowExtractionPrompt()
    {
        if (extractionPromptFader != null)
        {
            extractionPromptFader.ShowPrompt(
                "<b>RELIC SECURED!</b>\n" +
                "Objective Updated: Reach the extraction room!"
            );
        }
        else
        {
            Debug.LogError(
                "ExtractionPromptFade is not assigned! " +
                "Assign the component from your main Canvas."
            );
        }
    }

    private void CollectRelic()
    {
        collected = true;

        GameTimer gameTimer = FindFirstObjectByType<GameTimer>();

        if (gameTimer != null)
        {
            gameTimer.RegisterRelicRetrieved();
        }

        if (cameraShake != null)
        {
            cameraShake.Shake();
        }

        SetPromptVisible(false);
        ShowExtractionPrompt();

        Debug.Log("RELIC ACQUIRED! SECURITY LOCKDOWN INITIATED!");

        // Trigger security lockdown.
        LightFlickers lightFlickers =
            FindFirstObjectByType<LightFlickers>();

        if (lightFlickers != null)
        {
            lightFlickers.TriggerLockdown();
        }
        else
        {
            Debug.LogWarning("LightFlickers script not found!");
        }

        // Show the security breach warning.
        SecurityWarning securityWarning =
            FindFirstObjectByType<SecurityWarning>();

        if (securityWarning != null)
        {
            securityWarning.ShowWarning();
        }
        else
        {
            Debug.LogWarning("SecurityWarning component not found!");
        }

        // Play the relic acquisition sound.
        if (relicAcquiredSound != null)
        {
            AudioSource.PlayClipAtPoint(
                relicAcquiredSound,
                transform.position,
                relicSoundVolume
            );
        }

        // Play the pickup animation.
        if (pickupAnimation != null)
        {
            pickupAnimation.PlayPickupAnimation();
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    private void OnDisable()
    {
        SetPromptVisible(false);
    }


}
