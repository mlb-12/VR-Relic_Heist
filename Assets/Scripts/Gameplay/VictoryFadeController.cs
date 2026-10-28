
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryFadeController : MonoBehaviour
{
    public float fadeDuration = 1.5f;

    private CanvasGroup canvasGroup;
    private bool transitionStarted;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void BeginTransition(string sceneName)
    {
        if (transitionStarted)
            return;

        transitionStarted = true;

        StartCoroutine(Transition(sceneName));
    }

    private IEnumerator Transition(string sceneName)
    {
        if (canvasGroup == null)
        {
            Debug.LogError("Fade overlay is missing its CanvasGroup.");
            Destroy(gameObject);
            yield break;
        }

        // Fade to white.
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / fadeDuration);

            canvasGroup.alpha =
                Mathf.SmoothStep(0f, 1f, t);

            yield return null;
        }

        canvasGroup.alpha = 1f;

        // Load the destination while the screen is white.
        AsyncOperation operation =
            SceneManager.LoadSceneAsync(sceneName);

        if (operation == null)
        {
            Debug.LogError(
                "Could not load scene: " + sceneName);

            Destroy(gameObject);
            yield break;
        }

        while (!operation.isDone)
        {
            yield return null;
        }

        // Reveal the Victory scene.
        elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / fadeDuration);

            canvasGroup.alpha =
                1f - Mathf.SmoothStep(0f, 1f, t);

            yield return null;
        }

        canvasGroup.alpha = 0f;

        Destroy(gameObject);
    }
}
