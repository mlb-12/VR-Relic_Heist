using UnityEngine;
using TMPro;

// Put this on an empty GameObject called "ClueManager" in Level 2.
// Clue i is shown while the player stands inside ClueSpot i (and hidden when they walk away).
public class ClueManager : MonoBehaviour
{
    [Header("Clue i is shown at ClueSpot i. It should point to where ClueSpot i+1 is.")]
    [TextArea(2, 4)] public string[] clues;

    [Header("Optional message shown at the start (leave empty to show nothing)")]
    [TextArea(2, 4)] public string startMessage;

    [Header("UI")]
    public TMP_Text clueText;

    [Header("Optional: the panel that holds the clue text. Shown only while a clue is showing.")]
    public GameObject clueFrame;

    [Header("Ticked = a clue shows only while standing at its spot. Unticked = it stays on screen.")]
    public bool hideClueWhenLeavingSpot = true;

    [Header("Optional: revealed when the last spot is reached (leave empty if a drawer holds the relic)")]
    public GameObject relic;

    // The next spot the player has to reach (0 = nothing reached yet)
    public int NextSpot { get; private set; } = 0;

    int shownSpot = -1;

    void Start()
    {
        if (relic != null)
            relic.SetActive(false);

        SetText("");
    }

    public void EnterSpot(int spotIndex)
    {
        if (spotIndex < 0 || spotIndex >= clues.Length) return;   // no clue for this spot
        if (spotIndex > NextSpot) return;          // spots must be reached in order

        if (spotIndex == NextSpot)
        {
            NextSpot++;
            if (NextSpot >= clues.Length && relic != null) relic.SetActive(true);
        }
        else if (!hideClueWhenLeavingSpot)
        {
            return;                                // already visited: leave the text alone
        }

        shownSpot = spotIndex;
        SetText(clues[spotIndex]);
    }

    public void ExitSpot(int spotIndex)
    {
        if (hideClueWhenLeavingSpot && spotIndex == shownSpot)
        {
            shownSpot = -1;
            SetText("");
        }
    }
    public void ShowStartMessage()
    {
        SetText(startMessage);
    }
    void SetText(string text)
    {
        if (clueText != null) clueText.text = text;
        if (clueFrame != null) clueFrame.SetActive(!string.IsNullOrEmpty(text));
    }
}
