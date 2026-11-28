using UnityEngine;

public class ValvePickup : MonoBehaviour
{
    [SerializeField] private MossbackPuzzle mossbackPuzzle;

    public void Interact()
    {
        if (mossbackPuzzle == null) return;

        mossbackPuzzle.CollectValve();

        gameObject.SetActive(false);
    }

    public string GetPrompt()
    {
        return "Click to collect valve";
    }
}