using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject gardenBarrier;
    [SerializeField] private GameObject endingPanel;
    [SerializeField] private PlayerInteractor playerInteractor;

    // puzzle requirements for day 1
    [SerializeField] private ChillaStats[] chillas;

    // objective ui
    [SerializeField] private GameObject objectivePanel;
    [SerializeField] private TMP_Text dayText;
    [SerializeField] private TMP_Text tasksText;
    [SerializeField] private TMP_Text hintText;

    // puzzle references
    [SerializeField] private StreamPuzzle streamPuzzle;
    [SerializeField] private MossbackPuzzle mossbackPuzzle;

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

    void Update()
    {
        UpdateObjective();
    }

    void UpdateObjective()
    {
        if (WorldTime.Instance == null)
        {
            return;
        }

        // hide objectives when reading a letter or game is over
        if (GameEnded || Time.timeScale == 0f)
        {
            objectivePanel.SetActive(false);
            return;
        }

        objectivePanel.SetActive(true);
        dayText.text = "DAY " + CurrentDay;

        // change objectives based on the day
        switch (CurrentDay)
        {
            case 1:
                tasksText.text = "Grow and harvest food\n" + "Feed the Chillas: " + FedCount + "/" + chillas.Length;
                hintText.text = "A little care goes a long way.";
                break;

            case 2:
                tasksText.text = (StreamComplete ? "Done: " : "To do: ") + "Clear the Tidewater stream\n" + "Obstacles cleared: " + streamPuzzle.ClearedCount + "/" + streamPuzzle.TotalObstacles;
                hintText.text = "Remove the obstacles blocking the water stream.";
                break;

            case 3:
                tasksText.text = (MistComplete ? "Done: " : "To do: ") + "Restore the Mossback's mister\n" + (mossbackPuzzle.HasValve ? "Valve collected" : "Valve missing");
                hintText.text = mossbackPuzzle.HasValve ? "Return to the misting system." : "Hint: Find the missing valve.";
                break;
        }

        // all tasks complete
        if (DailyTasksComplete)
        {
            hintText.text = CurrentDay < 3 ? "Tasks complete! Head to bed." : "Tasks complete! Visit the back garden.";
        }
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
}
