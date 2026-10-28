using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainMenuManager : MonoBehaviour
{
    [Header("Game Settings")]
    public string levelToLoad = "Level1";

    [Header("Button Sound")]
    public AudioSource audioSource;
    public AudioClip buttonClickSound;

    public void StartGame()
    {
        Time.timeScale = 1f;

        if (audioSource != null && buttonClickSound != null)
        {
            audioSource.PlayOneShot(buttonClickSound);
            StartCoroutine(LoadLevelAfterSound());
        }
        else
        {
            SceneManager.LoadScene(levelToLoad);
        }
    }

    private IEnumerator LoadLevelAfterSound()
    {
        yield return new WaitForSecondsRealtime(
            buttonClickSound.length
        );

        Time.timeScale = 1f;
        SceneManager.LoadScene(levelToLoad);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}

