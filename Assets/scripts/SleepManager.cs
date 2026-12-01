using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SleepManager : MonoBehaviour
{
    public static SleepManager Instance;

    // ui references
    [SerializeField] private GameObject bedtimePopup;
    [SerializeField] private Image fadeImage;
    [SerializeField] private TMP_Text bedtimeText;

    // narrative references
    [SerializeField] private GrannysLetter grannysLetter;
    [SerializeField] private PlayerInteractor playerInteractor;

    private bool isSleeping = false;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return;}
        Instance = this;
    }

    void Start()
    {
        bedtimePopup.SetActive(false);
        fadeImage.color = new Color(0, 0, 0, 0);
        fadeImage.gameObject.SetActive(false);

        if (WorldTime.Instance != null) { WorldTime.Instance.OnBedtime += ShowBedTimePrompt; }
    }

    private void OnDestroy()
    {
        if (WorldTime.Instance != null) { WorldTime.Instance.OnBedtime -= ShowBedTimePrompt; }
    }

    void Update()
    {
        if (!bedtimePopup.activeSelf)
        {
            return;
        }

        if (WorldTime.Instance.Day >= 3)
        {
            bedtimePopup.SetActive(false);
            return;
        }

        if (GameManager.Instance.CanSleep)
        {
            bedtimeText.text = "Bedtime! Please head to bed.";
        }
        else
        {
            bedtimeText.text = "It's getting late! Finish todays tasks.";
        }
    }

    void ShowBedTimePrompt()
    {
        if (WorldTime.Instance.Day < 3)
        {
            bedtimePopup.SetActive(true);
        }
    }

    public void GoToSleep()
    {
        if (isSleeping)
        { 
            return; 
        }
        
        if (!GameManager.Instance.CanSleep)
        {
            return;
        }
        
        StartCoroutine(SleepRoutine());
    }

    IEnumerator SleepRoutine()
    {
        isSleeping = true;

        playerInteractor.enabled = false;

        WorldTime.Instance.PauseTime();

        bedtimePopup.SetActive(false);
        fadeImage.gameObject.SetActive(true);

        // fade to black
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime;
            fadeImage.color = new Color(0, 0, 0, Mathf.Clamp01(t));
            yield return null;
        }

        // skip time
        WorldTime.Instance.SkipToMorning();
        yield return new WaitForSeconds(1f);

        // fade back in
        t = 1f;
        while (t > 0f)
        {
            t -= Time.deltaTime;
            fadeImage.color = new Color(0, 0, 0, Mathf.Clamp01(t));
            yield return null;
        }

        fadeImage.gameObject.SetActive(false);

        isSleeping = false;

        // trigger letter from granny
        grannysLetter.ShowLetter();
    }
}
