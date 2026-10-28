
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class ChronoRelicAssembly : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public Transform interactionTarget;
    public GameObject chronoRelic;
    public Transform relicTarget;

    [Header("Interaction")]
    public float interactionDistance = 4f;

    [Header("Materialization")]
    public float summonPause = 0.35f;

    [Header("Flight Animation")]
    public float throwDuration = 1.0f;
    public float descentDuration = 2.0f;
    public float hoverHeight = 0.6f;
    public float rotationSpeed = 300f;

    [Header("Final Rotation")]
    public float finalRotationDuration = 8f;

    [Header("Announcement")]
    public string announcementText = "MISSION COMPLETED";
    public float announcementDuration = 2.5f;
    public float announcementFadeDuration = 0.5f;
    public float announcementFontSize = 38f;

    [Header("Assembly Lighting")]
    public Light assemblyFlashLight;
    public ParticleSystem assemblyFlashEffect;
    public float flashIntensity = 18f;
    public float flashPulses = 2f;
    public float flashDuration = 3f;
    public float rotationGlowIntensity = 5f;

    [Header("Scene Transition")]
    public float fadeDuration = 1.5f;
    public string victorySceneName = "Victory";

    [Header("Optional Effects")]
    public Light relicGlowLight;
    public ParticleSystem summonEffect;
    public ParticleSystem lockEffect;
    public AudioSource assemblyAudio;

    private bool assemblyStarted;

    private void Awake()
    {
        if (chronoRelic != null)
        {
            chronoRelic.SetActive(false);
        }
    }

    private void Start()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        if (relicGlowLight != null)
        {
            relicGlowLight.gameObject.SetActive(false);
        }

        if (assemblyFlashLight != null)
        {
            assemblyFlashLight.intensity = 0f;
        }
    }

    private void Update()
    {
        if (assemblyStarted)
            return;

        if (!Input.GetMouseButtonDown(0))
            return;

        if (playerCamera == null)
            playerCamera = Camera.main;

        if (playerCamera == null ||
            interactionTarget == null ||
            chronoRelic == null ||
            relicTarget == null)
        {
            Debug.LogError(
                "Assign Player Camera, Interaction Target, " +
                "Chrono Relic and Relic Target in the Inspector.");

            return;
        }

        Ray ray = playerCamera.ScreenPointToRay(
            Input.mousePosition);

        if (Physics.Raycast(
            ray, out RaycastHit hit, interactionDistance))
        {
            bool clickedAssembler =
                hit.transform == interactionTarget ||
                hit.transform.IsChildOf(interactionTarget);

            if (clickedAssembler)
            {
                assemblyStarted = true;
                StartCoroutine(AssembleRelic());
            }
        }
    }

    private IEnumerator AssembleRelic()
    {
        Transform relic = chronoRelic.transform;

        // PHASE 1: Materialize in front of the player.
        Vector3 spawnPosition =
            playerCamera.transform.position +
            playerCamera.transform.forward * 0.8f;

        chronoRelic.SetActive(true);

        relic.SetPositionAndRotation(
            spawnPosition,
            playerCamera.transform.rotation);

        // Show the announcement during launch.
        StartCoroutine(ShowAnnouncement());

        Rigidbody rb = chronoRelic.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.angularVelocity = Vector3.zero;
        }

        Collider[] colliders =
            chronoRelic.GetComponentsInChildren<Collider>();

        foreach (Collider col in colliders)
        {
            col.enabled = false;
        }

        PlayEffect(summonEffect, spawnPosition);

        yield return new WaitForSeconds(summonPause);

        // PHASE 2: Smooth flight to the assembler.
        Vector3 startPosition = relic.position;

        Vector3 hoverPosition =
            relicTarget.position +
            Vector3.up * hoverHeight;

        Quaternion startRotation = relic.rotation;

        float elapsed = 0f;

        while (elapsed < throwDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / throwDuration);

            float smoothT = 1f - Mathf.Pow(1f - t, 3f);

            Vector3 position = Vector3.Lerp(
                startPosition,
                hoverPosition,
                smoothT);

            position += Vector3.up *
                        Mathf.Sin(t * Mathf.PI) * 0.4f;

            relic.position = position;

            relic.rotation = startRotation *
                Quaternion.Euler(
                    0f,
                    rotationSpeed * elapsed,
                    0f);

            yield return null;
        }

        relic.position = hoverPosition;

        // PHASE 3: Slowly descend and align.
        elapsed = 0f;

        Quaternion hoverRotation = relic.rotation;
        Quaternion targetRotation = relicTarget.rotation;

        while (elapsed < descentDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / descentDuration);

            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            relic.position = Vector3.Lerp(
                hoverPosition,
                relicTarget.position,
                smoothT);

            relic.rotation = Quaternion.Slerp(
                hoverRotation,
                targetRotation,
                smoothT);

            yield return null;
        }

        // PHASE 4: Lock into the centre.
        relic.SetPositionAndRotation(
            relicTarget.position,
            relicTarget.rotation);

        relic.SetParent(relicTarget, true);

        PlayEffect(lockEffect, relicTarget.position);

        if (assemblyAudio != null)
        {
            assemblyAudio.Play();
        }

        Debug.Log("Chrono Relic locked into the assembler!");

        // PHASE 5: Slow rotation with growing energy.
        Quaternion lockedRotation = relicTarget.rotation;

        if (assemblyFlashLight != null)
        {
            assemblyFlashLight.transform.position =
                relicTarget.position + Vector3.down * 0.3f;

            assemblyFlashLight.color =
                new Color(0.75f, 0.9f, 1f);

            assemblyFlashLight.intensity = 0f;
            assemblyFlashLight.gameObject.SetActive(true);
        }

        if (assemblyFlashEffect != null)
        {
            assemblyFlashEffect.Play();
        }

        elapsed = 0f;

        while (elapsed < finalRotationDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / finalRotationDuration);

            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            relic.rotation = lockedRotation *
                Quaternion.Euler(
                    0f,
                    360f * smoothT,
                    0f);

            float buildUp = Mathf.SmoothStep(0f, 1f, t);

            float pulse = 0.8f +
                0.2f * Mathf.Sin(t * Mathf.PI * 4f);

            float fade = 1f -
                Mathf.SmoothStep(0.8f, 1f, t);

            if (assemblyFlashLight != null)
            {
                assemblyFlashLight.intensity =
                    rotationGlowIntensity *
                    buildUp *
                    pulse *
                    fade;
            }

            yield return null;
        }

        relic.rotation = lockedRotation;

        // PHASE 6: Final energy burst beneath the assembly.
        yield return StartCoroutine(PlayAssemblyFlash());

        if (assemblyFlashLight != null)
        {
            assemblyFlashLight.intensity = 0f;
        }

        Debug.Log("Chrono Relic sequence complete!");

        // PHASE 7: Fade out, load Victory, fade back in.
        FadeToVictory();
    }

    private IEnumerator ShowAnnouncement()
    {
        GameObject textCanvas = new GameObject(
            "SlayedAnnouncementCanvas");

        Canvas canvas = textCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        textCanvas.AddComponent<CanvasScaler>();
        textCanvas.AddComponent<GraphicRaycaster>();

        CanvasGroup group =
            textCanvas.AddComponent<CanvasGroup>();

        GameObject textObject = new GameObject(
            "SlayedAnnouncementText");

        textObject.transform.SetParent(
            textCanvas.transform, false);

        TextMeshProUGUI text =
            textObject.AddComponent<TextMeshProUGUI>();

        text.text = announcementText;
        text.fontSize = announcementFontSize;
        text.fontStyle = FontStyles.Bold | FontStyles.Italic;
        text.alignment = TextAlignmentOptions.Center;
        text.color = new Color(0.8f, 0.95f, 1f);
        text.characterSpacing = 2f;
        text.outlineWidth = 0.18f;
        text.outlineColor = new Color(0.02f, 0.08f, 0.15f);

        RectTransform rect =
            text.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.1f, 0.4f);
        rect.anchorMax = new Vector2(0.9f, 0.6f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        group.alpha = 0f;

        // Fade in.
        float elapsed = 0f;

        while (elapsed < announcementFadeDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / announcementFadeDuration);

            group.alpha = Mathf.SmoothStep(0f, 1f, t);

            yield return null;
        }

        group.alpha = 1f;

        float visibleTime = Mathf.Max(
            0f,
            announcementDuration -
            announcementFadeDuration * 2f);

        yield return new WaitForSeconds(visibleTime);

        // Fade out.
        elapsed = 0f;

        while (elapsed < announcementFadeDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / announcementFadeDuration);

            group.alpha = 1f -
                Mathf.SmoothStep(0f, 1f, t);

            yield return null;
        }

        Destroy(textCanvas);
    }

    private IEnumerator PlayAssemblyFlash()
    {
        float elapsed = 0f;

        if (assemblyFlashLight != null)
        {
            assemblyFlashLight.intensity = 0f;
            assemblyFlashLight.gameObject.SetActive(true);
        }

        if (assemblyFlashEffect != null)
        {
            assemblyFlashEffect.Play();
        }

        while (elapsed < flashDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / flashDuration);

            float intensity;

            // Phase 1: Smooth energy build-up.
            if (t < 0.35f)
            {
                float build = Mathf.SmoothStep(
                    0f, 1f, t / 0.35f);

                intensity = Mathf.Lerp(
                    0f, flashIntensity, build);
            }
            // Phase 2: Bright energy release.
            else if (t < 0.55f)
            {
                float pulseT = (t - 0.35f) / 0.2f;

                intensity = flashIntensity *
                    (1f + 0.25f *
                    Mathf.Sin(pulseT * Mathf.PI));
            }
            // Phase 3: Gradually fade the light.
            else
            {
                float fadeT = (t - 0.55f) / 0.45f;

                float fade = 1f - Mathf.SmoothStep(
                    0f, 1f, fadeT);

                intensity = flashIntensity * fade;
            }

            if (assemblyFlashLight != null)
            {
                assemblyFlashLight.intensity = intensity;
            }

            yield return null;
        }

        if (assemblyFlashLight != null)
        {
            assemblyFlashLight.intensity = 0f;
        }
    }

    private void FadeToVictory()
    {
        if (!Application.CanStreamedLevelBeLoaded(
            victorySceneName))
        {
            Debug.LogError(
                "Victory scene could not be loaded. " +
                "Check the exact scene name and Build Profiles.");

            return;
        }

        GameObject fadeObject = new GameObject(
            "VictoryFadeOverlay");

        Canvas canvas = fadeObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999;

        fadeObject.AddComponent<CanvasScaler>();
        fadeObject.AddComponent<GraphicRaycaster>();

        CanvasGroup group =
            fadeObject.AddComponent<CanvasGroup>();

    GameObject imageObject = new GameObject("BlueEnergyFade");

    imageObject.transform.SetParent(
        fadeObject.transform, false);

    Image image = imageObject.AddComponent<Image>();
    image.color = new Color(0.025f, 0.005f, 0.12f, 1f);
    image.raycastTarget = false;

        RectTransform rect =
            image.GetComponent<RectTransform>();

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        group.alpha = 0f;

        VictoryFadeController controller =
            fadeObject.AddComponent<VictoryFadeController>();

        controller.fadeDuration = fadeDuration;

        DontDestroyOnLoad(fadeObject);

        controller.BeginTransition(victorySceneName);
    }

    private void PlayEffect(
        ParticleSystem effectPrefab,
        Vector3 position)
    {
        if (effectPrefab != null)
        {
            ParticleSystem effect = Instantiate(
                effectPrefab,
                position,
                Quaternion.identity);

            effect.Play();

            Destroy(effect.gameObject, 5f);
        }
    }
}
