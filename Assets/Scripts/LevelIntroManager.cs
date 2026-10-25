using UnityEngine;

public class LevelIntroManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject startPanel;
    public GameObject cluePanel;

    [Header("Clues")]
    public ClueManager clueManager;

    private void Start()
    {
        Debug.Log("Start ran");

        if (startPanel != null) startPanel.SetActive(true);
        if (cluePanel != null) cluePanel.SetActive(false);

        // Freeze the game (and the timer) until Confirm is pressed
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Hook this to the Confirm button's OnClick()
    public void OnConfirmClicked()
    {
        Debug.Log("CONFIRM CLICKED");

        if (startPanel != null) startPanel.SetActive(false);
        if (cluePanel != null) cluePanel.SetActive(true);

        if (clueManager != null) clueManager.ShowStartMessage();

        // Start the game and the timer
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}