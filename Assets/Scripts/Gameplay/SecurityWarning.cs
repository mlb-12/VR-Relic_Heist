using System.Collections;
using UnityEngine;

public class SecurityWarning : MonoBehaviour
{
    [Header("Warning Panel")]
    public GameObject warningPanel;
    public CanvasGroup canvasGroup;

    [Header("Timing")]
    public float displayDuration = 3f;
    public float fadeDuration = 1f;

    private Coroutine warningCoroutine;

    private void Awake()
    {
        if (warningPanel != null)
        {
            warningPanel.SetActive(false);
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
        }
    }

    public void ShowWarning()
    {
        if (warningPanel == null || canvasGroup == null)
        {
            Debug.LogWarning(
                "SecurityWarning: Assign the Warning Panel and CanvasGroup!"
            );

            return;
        }

        if (warningCoroutine != null)
        {
            StopCoroutine(warningCoroutine);
        }

        warningCoroutine = StartCoroutine(ShowWarningRoutine());
    }

    private IEnumerator ShowWarningRoutine()
    {
        warningPanel.SetActive(true);

        canvasGroup.alpha = 1f;

        // Keep the warning visible.
        yield return new WaitForSeconds(displayDuration);

        // Fade out smoothly.
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            canvasGroup.alpha = Mathf.Lerp(
                1f,
                0f,
                elapsed / fadeDuration
            );

            yield return null;
        }

        canvasGroup.alpha = 0f;

        warningPanel.SetActive(false);

        warningCoroutine = null;
    }
}