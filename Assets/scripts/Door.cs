using UnityEngine;

public class Door : MonoBehaviour
{
    public void Interact()
    {
        // are tasks done ?
        if (GameManager.Instance.CanSleep)
        {
            SleepManager.Instance.GoToSleep();
        }
    }

    public string GetPrompt()
    {
        if (WorldTime.Instance.Day == 3)
        {
            return "Finish Granny's tasks first.";
        }

        if (GameManager.Instance.CanSleep)
        {
            return "Click to go to bed";
        }

        return "Finish today's tasks before sleeping.";
    }
}
