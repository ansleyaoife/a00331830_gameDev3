using UnityEngine;

public class ValvePickup : MonoBehaviour
{
    [SerializeField] private MossbackPuzzle mossbackPuzzle;

    public void Interact()
    {
        if (mossbackPuzzle == null)
        {

            return;
        }

        // stop interaction before day 3
        if (WorldTime.Instance.Day < 3)
        {
            return;
        }

        mossbackPuzzle.CollectValve();

        gameObject.SetActive(false);
    }

    public string GetPrompt()
    {
        if (WorldTime.Instance.Day < 3)
        {
            return "I wonder what this belongs to..";
        }

        return "Click to collect valve";
    }
}