using UnityEngine;

public class StartingPanelController : MonoBehaviour
{
    public GameObject startingPanel;
    public GameObject systemPanel;   // drag your system panel here in the Inspector

    public void OnConfirmClicked()
    {
        if (startingPanel != null)
            startingPanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W) ||
            Input.GetKeyDown(KeyCode.A) ||
            Input.GetKeyDown(KeyCode.S) ||
            Input.GetKeyDown(KeyCode.D))
        {
            if (systemPanel != null)
                systemPanel.SetActive(false);
        }
    }
}