using UnityEngine;

public class StreamObstacle : MonoBehaviour
{
    [SerializeField] private StreamPuzzle streamPuzzle;
    private bool removed;

    public void Interact()
    {
        if (removed || streamPuzzle == null) return;
        
        removed = true;

        AudioManager.Instance?.PlayObstacle();

        streamPuzzle.RemoveObstacle();
        
        gameObject.SetActive(false);
    }

    public string GetPrompt() 
    {
        return "Click to remove obstacle"; 
    }
}
