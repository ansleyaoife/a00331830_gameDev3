using UnityEngine;

public class MossbackPuzzle : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private ChillaStats mossbackChilla;
    [SerializeField] private GameObject mistEffect;
    private bool hasValve;
    public bool isComplete { get; private set; }

    void Start()
    {
        if (mistEffect != null)
        {
            mistEffect.SetActive(false);
        }
    }

    public void CollectValve()
    {
        hasValve = true;
    }

    public void Interact()
    {
        if (WorldTime.Instance.Day < 3)
        {
            return;
        }

        if (!hasValve || isComplete)
        {
            return;
        }

        isComplete = true;

        AudioManager.Instance?.PlayCompletion();

        if (mistEffect != null)
        {
            mistEffect.SetActive(true);
        }

        if (mossbackChilla != null)
        {
            mossbackChilla.happiness = Mathf.Min(100f, mossbackChilla.happiness + 40f);
        }

        gameManager.CompleteMist();
    }

    public string GetPrompt()
    {
        if (WorldTime.Instance.Day < 3)
        {
            return "The misting system seems to be acting up..";
        }

        if (isComplete)
        {
            return "Misting system restored";
        }
        if (hasValve)
        {
            return "Click to repair the mister";
        }

        return "Missing valve, it has to be around here somewhere...";
    }

    void OnGUI()
    {
        if (WorldTime.Instance.Day != 3)
        {
            return;
        }

        if (Time.timeScale == 0f)
        {
            return;
        }

        if (hasValve && !isComplete)
        {
            GUI.Label(new Rect(20, 145, 300, 25), "Valve found, now the mister can be fixed");
        }
    }

}
