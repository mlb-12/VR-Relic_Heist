using UnityEngine;
using TMPro;
using System.Collections;

public class ExtractionPromptFade : MonoBehaviour
{
    [Header("Prompt References")]
    public GameObject promptPanel;
    public TMP_Text promptText;
    public CanvasGroup canvasGroup;


[Header("Fade Settings")]
    public float displayDuration = 3f;
    public float fadeDuration = 1f;

    private Coroutine fadeCoroutine;

    private void Start()
    {
        if (promptPanel != null)
            promptPanel.SetActive(false);

        if (canvasGroup != null)
            canvasGroup.alpha = 1f;
    }

    public void ShowPrompt(string message)
    {
        if (promptPanel == null || canvasGroup == null)
        {
            Debug.LogError("ExtractionPromptFade: Assign Prompt Panel and Canvas Group!");
            return;
        }

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        promptText.text = message;
        promptPanel.SetActive(true);
        canvasGroup.alpha = 1f;

        fadeCoroutine = StartCoroutine(FadeOut());
    }

    private IEnumerator FadeOut()
    {
        yield return new WaitForSeconds(displayDuration);

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        promptPanel.SetActive(false);
        fadeCoroutine = null;
    }

}
