using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject gardenBarrier;
    [SerializeField] private GameObject endingPanel;
    [SerializeField] private PlayerInteractor playerInteractor;

    // puzzle requirements for day 1
    [SerializeField] private ChillaStats[] chillas;

    public bool StreamComplete { get; private set; }
    public bool MistComplete { get; private set; }
    
    public bool GameEnded { get; private set; }
    public static GameManager Instance { get; private set; }

    public bool BothComplete => StreamComplete && MistComplete;
    public int CurrentDay => WorldTime.Instance.Day;

    void Awake()
    {
        Instance = this;
    }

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

    // count how many chillas can be found
    public int FedCount
    {
        get
        {
            int count = 0;

            foreach (ChillaStats chilla in chillas)
            {
                if (chilla != null && chilla.HasBeenFed)
                {
                    count++;
                }
            }
            return count;
        }
    }
    public bool AllChillasFed => chillas.Length > 0 && FedCount == chillas.Length;

    // check for daily objectives
    public bool DailyTasksComplete
    {
        get
        {
            switch (CurrentDay)
            {
                case 1:
                    return AllChillasFed;
                case 2:
                    return StreamComplete;
                case 3:
                    return MistComplete;

                default:
                    return false;
            }
        }
    }

    // sleeping condition
    public bool CanSleep => !GameEnded && CurrentDay < 3 && DailyTasksComplete;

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
        if (CurrentDay == 3 && BothComplete && gardenBarrier != null)
        {
            gardenBarrier.SetActive(false);
        }
    }

    public void FinishGame()
    {
        if (CurrentDay != 3 || !BothComplete || GameEnded)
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
        if (GameEnded || WorldTime.Instance == null)
        {
            return;
        }

        // hide objectives when letter open
        if (Time.timeScale == 0f)
        {
            return;
        }

        GUI.Box(new Rect(10, 10, 360, 105), "Grannys tasks: Day " + CurrentDay);

        // change objectives based on the day
        switch (CurrentDay)
        {
            case 1:
                GUI.Label(new Rect(20, 40, 340, 25), "Grow and harvest food");
                GUI.Label(new Rect(20, 65, 340, 25), "Feed the Chillas: " + FedCount + "/" +chillas.Length);
                break;
            case 2:
                GUI.Label(new Rect(20, 40, 340, 25), (StreamComplete ? "Done: " : "To do: ") + "Clear the Tidewater stream");
                break;
            case 3:
                GUI.Label(new Rect(20, 40, 340, 25), (MistComplete ? "Done" : "To do: ") + "Restore the Mossbacks mister");
                if (!MistComplete)
                {
                    GUI.Label(new Rect(20, 65, 340, 25), "Hint: Find the missing valve");
                }
                break;
        }

        // all tasks complete
        if (DailyTasksComplete)
        {
            GUI.Label(new Rect(20, 90, 340, 25), CurrentDay < 3 ? "Tasks complete! Head to bed." : "Visit the back garden!");
        }
    }
}
