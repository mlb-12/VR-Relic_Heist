using UnityEngine;
using UnityEngine.SceneManagement;

// Put this on the "Level Complete" panel (the object that appears when the level is finished).
// Then make a button on that panel call LevelLoader > LoadNext in its On Click () list.
public class LevelLoader : MonoBehaviour
{
    [Tooltip("Exact name of the scene file to load next, for example: level2")]
    public string nextSceneName;

    [Tooltip("Free the mouse cursor when this panel appears, so the button can be clicked")]
    public bool unlockCursorWhenShown = true;

    void OnEnable()
    {
        if (unlockCursorWhenShown)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void LoadNext()
    {
        Debug.Log("CONTINUE BUTTON CLICKED!");
        Time.timeScale = 1f;   // in case the game was paused when the level ended

        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogError("LevelLoader: Next Scene Name is empty.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogError("LevelLoader: scene '" + nextSceneName +
                           "' is not in the Build Profiles scene list (or the name is wrong).");
            return;
        }

        SceneManager.LoadScene(nextSceneName);
    }
}
