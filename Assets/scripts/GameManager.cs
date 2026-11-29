using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject gardenBarrier;
    [SerializeField] private GameObject endingPanel;
    [SerializeField] private PlayerInteractor playerInteractor;

    public bool StreamComplete { get; private set; }
    public bool MistComplete { get; private set; }
    public bool BothComplete => StreamComplete && MistComplete;
    public bool GameEnded { get; private set; }

    void Start()
    {
        if (gardenBarrier != null)
        {
            gardenBarrier.SetActive(true);
        }
        if (endingPanel != null)
        {
            endingPanel.SetActive(false);
        }
    }

    public void CompleteStream()
    {
        StreamComplete = true;
        CheckProgress();
    }

    public void CompleteMist()
    {
        MistComplete = true;
        CheckProgress();
    }

    void CheckProgress()
    {
        if (BothComplete && gardenBarrier != null)
        {
            gardenBarrier.SetActive(false);
        }
    }

    public void FinishGame()
    {
        if (!BothComplete || GameEnded)
        {
            return;
        }
        GameEnded = true;
        if (playerInteractor != null)
        {
            playerInteractor.enabled = false;
        }
        if (endingPanel != null)
        {
            endingPanel.SetActive(true);
        }
        if (CursorManager.Instance != null)
        {
            CursorManager.Instance.UnlockCursor();
        }
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    void OnGUI()
    {
        if (GameEnded)
        {
            return;
        }

        GUI.Box(new Rect(10, 10, 330, 105), "Grannys tasks: Restore the sanctuary");

        GUI.Label(new Rect(20, 40, 310, 25), (StreamComplete ? "Done: " : "To do: ") + "Clear the Tidewater Chillas stream");

        GUI.Label(new Rect(20, 65, 310, 25), (MistComplete ? "Done: " : "To do: ") + "Restore the Mossback Chillas habitat mister");

        if (!MistComplete)
        {
            GUI.Label(new Rect(20, 90, 310, 25), "Hint: Find the missing valve");
        }

        if (BothComplete) GUI.Label(new Rect(20, 90, 310, 25), "Visit the back garden!");
    }
}
