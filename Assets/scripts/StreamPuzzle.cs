using UnityEngine;

public class StreamPuzzle : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private ChillaStats tidewaterChilla;
    [SerializeField] private GameObject waterFlow;
    [SerializeField] private int totalObstacles = 3;
    private int cleared;
    public bool isComplete { get; private set; }

    public void RemoveObstacle()
    {
        if (isComplete) return;

        cleared++;

        if (cleared < totalObstacles) return;

        isComplete = true;

        AudioManager.Instance?.PlayCompletion();

        if (waterFlow != null) waterFlow.SetActive(true);

        if (tidewaterChilla != null)
        {
            tidewaterChilla.happiness = Mathf.Min(100f, tidewaterChilla.happiness + 40f);
        }
        gameManager.CompleteStream();
    }

    void OnGUI()
    {
        if (WorldTime.Instance.Day != 2)
        {
            return;
        }
        if (Time.timeScale == 0f)
        {
            return;
        }

        if (!isComplete)
        {
            GUI.Label(new Rect(20, 120, 300, 25), "Stream obstacles: " + cleared + "/" + totalObstacles);
        }
    }
}
