using UnityEngine;
using TMPro;
using System.Collections;

public class TVHint : MonoBehaviour
{
    [Header("Hint")]
    [SerializeField] private GameObject hintText;
    [SerializeField] private TMP_Text hintTextComponent;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hintBeep;

    [Header("TV Screen")]
   /* [SerializeField] private Renderer tvScreen;
    [SerializeField]
    private Color emissionColor =
    new Color(0.005f, 0.12f, 0.25f, 1f);*/

    [Header("Lighting")]
    [SerializeField] private float emissionOffDelay = 3f;

    private Material screenMaterial;
    private Coroutine turnOffCoroutine;

    private void Start()
    {
        if (hintText != null)
            hintText.SetActive(false);

        /*if (tvScreen != null)
        {
            // Create an instance so other TVs are unaffected.
            screenMaterial = tvScreen.material;

            if (screenMaterial.HasProperty("_EmissionColor"))
            {
                screenMaterial.DisableKeyword("_EMISSION");
            }
        }*/

        if (hintTextComponent != null)
        {
            hintTextComponent.color =
                new Color32(16, 36, 58, 255);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        // Cancel pending shutdown if the player returns.
        if (turnOffCoroutine != null)
        {
            StopCoroutine(turnOffCoroutine);
            turnOffCoroutine = null;
        }

        if (hintText != null)
            hintText.SetActive(true);

        SetEmission(true);

        if (audioSource != null && hintBeep != null)
            audioSource.PlayOneShot(hintBeep);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        // Hide the hint immediately.
        if (hintText != null)
            hintText.SetActive(false);

        // Keep the screen glowing briefly.
        if (turnOffCoroutine != null)
            StopCoroutine(turnOffCoroutine);

        turnOffCoroutine = StartCoroutine(
            TurnOffEmissionAfterDelay()
        );
    }

    private IEnumerator TurnOffEmissionAfterDelay()
    {
        yield return new WaitForSeconds(emissionOffDelay);

        SetEmission(false);
        turnOffCoroutine = null;
    }

    private void SetEmission(bool enabled)
    {
        if (screenMaterial == null)
            return;

        if (!screenMaterial.HasProperty("_EmissionColor"))
            return;

       /* if (enabled)
        {
            screenMaterial.EnableKeyword("_EMISSION");
            screenMaterial.SetColor(
                "_EmissionColor",
                emissionColor
            );
        }
        else
        {
            screenMaterial.DisableKeyword("_EMISSION");
        }*/
    }

    private void OnDestroy()
    {
        if (screenMaterial != null)
            Destroy(screenMaterial);
    }
}