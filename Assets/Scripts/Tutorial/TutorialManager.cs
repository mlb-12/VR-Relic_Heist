using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [Header("Tutorial UI")]
    public GameObject missionPanel;
    public GameObject movementText;

    private Vector3 startingPosition;
    private bool movementTutorialStarted = false;
    private bool movementTutorialFinished = false;

    private void Start()
    {
        // Show mission
        if (missionPanel != null)
            missionPanel.SetActive(true);

        // Hide movement tutorial until mission is confirmed
        if (movementText != null)
            movementText.SetActive(false);

        // Unlock mouse so the player can click CONFIRM
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Remember player's starting position
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            startingPosition = player.transform.position;
        }
    }

    private void Update()
    {
        if (!movementTutorialStarted || movementTutorialFinished)
            return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
            return;

        float distanceMoved = Vector3.Distance(
            player.transform.position,
            startingPosition
        );

        if (distanceMoved > 0.5f)
        {
            FinishMovementTutorial();
        }
    }

    public void ConfirmMission()
    {
        Debug.Log("MISSION CONFIRMED");

        // Hide mission
        if (missionPanel != null)
            missionPanel.SetActive(false);

        // Start movement tutorial
        movementTutorialStarted = true;

        if (movementText != null)
            movementText.SetActive(true);

        // Return control to FPS player
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void FinishMovementTutorial()
    {
        movementTutorialFinished = true;

        if (movementText != null)
            movementText.SetActive(false);
    }
}