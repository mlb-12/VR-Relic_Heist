using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [Header("Tutorial UI")]
    public GameObject missionPanel;
    public GameObject movementPanel;

    [Header("Movement Detection")]
    public float movementThreshold = 0.5f;

    private Vector3 startingPosition;
    private bool movementTutorialStarted = false;
    private bool movementTutorialFinished = false;

    private void Start()
    {
        // Show the mission panel first
        if (missionPanel != null)
            missionPanel.SetActive(true);

        // Keep movement tutorial hidden initially
        if (movementPanel != null)
            movementPanel.SetActive(false);

        // Allow clicking the Confirm button
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Record the player's starting position
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
            startingPosition = player.transform.position;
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

        // Automatically finish when the player moves
        if (distanceMoved >= movementThreshold)
        {
            FinishMovementTutorial();
        }
    }

    public void ConfirmMission()
    {
        Debug.Log("MISSION CONFIRMED");

        if (missionPanel != null)
            missionPanel.SetActive(false);

        // Record the starting position when movement tutorial begins
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
            startingPosition = player.transform.position;

        movementTutorialFinished = false;
        movementTutorialStarted = true;

        if (movementPanel != null)
            movementPanel.SetActive(true);

        // Keep the cursor visible while testing the tutorial
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ContinueMovementTutorial()
    {
        FinishMovementTutorial();
    }

    private void FinishMovementTutorial()
    {
        if (movementTutorialFinished)
            return;

        movementTutorialFinished = true;
        movementTutorialStarted = false;

        if (movementPanel != null)
            movementPanel.SetActive(false);

        Debug.Log("MOVEMENT TUTORIAL COMPLETED");
    }
}