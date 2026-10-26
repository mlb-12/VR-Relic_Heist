using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Game Settings")]
    public string levelToLoad = "Level1";

    public void StartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(levelToLoad);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
