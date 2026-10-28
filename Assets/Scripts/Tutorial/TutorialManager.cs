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
        // Show the mission panel first.
        if (missionPanel != null)
            missionPanel.SetActive(true);

        // Keep movement tutorial hidden initially.
        if (movementPanel != null)
            movementPanel.SetActive(false);

        // Allow the player to click Confirm.
        UnlockCursor();

        // Record the player's starting position.
        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player != null)
            startingPosition = player.transform.position;
    }

    private void Update()
    {
        if (!movementTutorialStarted || movementTutorialFinished)
            return;

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player == null)
            return;

        float distanceMoved = Vector3.Distance(
            player.transform.position,
            startingPosition
        );

        // Finish the tutorial when the player moves.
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

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player != null)
            startingPosition = player.transform.position;

        movementTutorialFinished = false;
        movementTutorialStarted = true;

        if (movementPanel != null)
            movementPanel.SetActive(true);

        // Lock the cursor for PC gameplay.
        LockCursor();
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

        LockCursor();

        Debug.Log("MOVEMENT TUTORIAL COMPLETED");
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
            return;

        // Restore the appropriate cursor state when returning to the game.
        if (missionPanel != null && missionPanel.activeInHierarchy)
        {
            UnlockCursor();
        }
        else
        {
            LockCursor();
        }
    }
}

