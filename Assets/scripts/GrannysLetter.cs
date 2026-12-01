using UnityEngine;
using TMPro;

public class GrannysLetter : MonoBehaviour
{
    // ui references
    [SerializeField] private GameObject letterPanel;
    [SerializeField] private TMP_Text dayText;
    [SerializeField] private TMP_Text letterText;

    // player interaction
    [SerializeField] private PlayerInteractor playerInteractor;

    void Start()
    {
        ShowLetter();
    }

    public void ShowLetter()
    {

        // read worldTime to determine what day it is
        int day = WorldTime.Instance.Day;

        switch (day)
        {
            case 1:
                dayText.text = "Day 1: A new beginning";

                letterText.text = "Oh my dear,\n\n" +
                    "Thank you for coming on such short notice, the sanctuary would be a wreck without you. You know how important it is to me since your Grandpa passed.\n\n" +
                    "For today just get to know the Chillas and make sure they all have something to eat. You'll find all you'll need outside.\n\n" +
                    "Lots of love, \nGranny x";
                break;

            case 2:
                dayText.text = "Day 2: Trouble downstream";

                letterText.text = "My dear,\n\n" +
                    "I hope the little ones are settling in well with you.\n\n" +
                    "I've been worried about the Tidewater Chilla.\n\n" +
                    "It's stream has become blocked, and it hasn't quite been itself lately.\n\n" +
                    "Could you make sure it gets cleared today?\n\n" +
                    "Lots of love, \nGranny x";
                break;
            case 3:
                dayText.text = "Day 3: A little more life";

                letterText.text = "My dear,\n\n" +
                    "You've been doing a wonderful job with the sanctuary.\n\n" +
                    "The Mossbacks need their misting system to keep their habitat comfortable. Unfortunately, the valve has gone missing.\n\n" +
                    "Once you've repaired it, theres something I'd like you to see in the back garden.\n\n" +
                    "Lots of love, \nGranny x";
                break;
            default:
                return;
        }
        letterPanel.SetActive(true);
        playerInteractor.enabled = false;

        Time.timeScale = 0f;

        CursorManager.Instance.UnlockCursor();
    }

    public void CloseLetter()
    {
        letterPanel.SetActive(false);

        Time.timeScale = 1f;

        playerInteractor.enabled = true;

        CursorManager.Instance.LockCursor();
    }
}
