using System.Collections;
using UnityEngine;

public class RelicPickupAnimation : MonoBehaviour
{
    [Header("Animation")]
    public float animationDuration = 1.5f;
    public float liftHeight = 0.25f;
    public float rotationSpeed = 180f;

    [Header("Glow")]
    public Color glowColor = new Color(1f, 0.65f, 0.1f);
    public float maximumGlow = 2f;
    [Header("Particle Effect")]
    public ParticleSystem goldenParticles;
    private Vector3 originalLocalPosition;
    private Quaternion originalLocalRotation;
    private Renderer[] relicRenderers;
    private MaterialPropertyBlock propertyBlock;
    private bool isPlaying;

    private static readonly int EmissionColor =
        Shader.PropertyToID("_EmissionColor");

    private void Awake()
    {
        originalLocalPosition = transform.localPosition;
        originalLocalRotation = transform.localRotation;

        relicRenderers = GetComponentsInChildren<Renderer>();
        propertyBlock = new MaterialPropertyBlock();
    }

    public void PlayPickupAnimation()
    {
        if (!isPlaying)
        {
            StartCoroutine(PlayAnimation());
        }
    }

    private IEnumerator PlayAnimation()
    {
        isPlaying = true;
        if (goldenParticles != null)
        {
            goldenParticles.Play();
        }

        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / animationDuration
            );

            // Lift the relic smoothly.
            float liftProgress = Mathf.SmoothStep(0f, 1f, progress);

            transform.localPosition = originalLocalPosition
                + Vector3.up * (liftHeight * liftProgress);

            // Rotate the relic.
            transform.localRotation = originalLocalRotation
                * Quaternion.Euler(
                    0f,
                    rotationSpeed * Time.deltaTime,
                    0f
                );

            // Increase the golden glow.
            float glow = Mathf.Lerp(0f, maximumGlow, progress);

            foreach (Renderer relicRenderer in relicRenderers)
            {
                if (relicRenderer == null)
                    continue;

                relicRenderer.GetPropertyBlock(propertyBlock);

                propertyBlock.SetColor(
                    EmissionColor,
                    glowColor * glow
                );

                relicRenderer.SetPropertyBlock(propertyBlock);
            }

            yield return null;
        }

        // Disable the relic after the animation.
        gameObject.SetActive(false);
    }
}