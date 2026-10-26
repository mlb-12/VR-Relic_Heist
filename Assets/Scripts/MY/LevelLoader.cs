using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Put this on the "Level Complete" panel (the object that appears when the level is finished).
// The button can call LevelLoader > LoadNext, and the chosen key does the same thing.
public class LevelLoader : MonoBehaviour
{
    [Tooltip("Exact name of the scene file to load next, for example: level2")]
    public string nextSceneName;

    [Tooltip("Free the mouse cursor when this panel appears, so the button can be clicked")]
    public bool unlockCursorWhenShown = true;

#if ENABLE_INPUT_SYSTEM
    [Tooltip("Keyboard key that also loads the next level")]
    public Key continueKey = Key.Enter;
#else
    [Tooltip("Keyboard key that also loads the next level")]
    public KeyCode continueKey = KeyCode.Return;
#endif

    void OnEnable()
    {
        if (unlockCursorWhenShown)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void Update()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null && kb[continueKey].wasPressedThisFrame)
        {
            LoadNext();
        }
#else
        if (Input.GetKeyDown(continueKey))
        {
            LoadNext();
        }
#endif
    }

    public void LoadNext()
    {
        Debug.Log("CONTINUE triggered!");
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