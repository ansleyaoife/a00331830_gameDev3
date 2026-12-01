using UnityEngine;

public class StreamObstacle : MonoBehaviour
{
    [SerializeField] private StreamPuzzle streamPuzzle;
    private bool removed;

    public void Interact()
    {
        if (removed || streamPuzzle == null) 
        { 
            return; 
        }

        // prevent interaction before day 2
        if (WorldTime.Instance.Day < 2)
        {
            return;
        }
        
        removed = true;

        AudioManager.Instance?.PlayObstacle();

        streamPuzzle.RemoveObstacle();
        
        gameObject.SetActive(false);
    }

    public string GetPrompt() 
    {
        if (WorldTime.Instance.Day < 2)
        {
            return "I'll come back to this tomorrow..";
        }

        return "Click to remove bloackage";
    }
}
