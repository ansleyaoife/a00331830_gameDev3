using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class ChillaStats : MonoBehaviour
{

    //Stats
    [UnityEngine.Range(0, 100)] public float hunger = 80f;
    [UnityEngine.Range(0, 100)] public float energy = 80f;
    [UnityEngine.Range(0, 100)] public float cleanliness = 80f;
    [UnityEngine.Range(0, 100)] public float happiness = 80f;

    //Decay per in game hour
    public float hungerDecay = 2f;
    public float energyDecay = 1.5f;
    public float cleanlinessDecay = 1f;
    public float happinessDecay = 0.75f;

    public bool IsSleeping {  get; private set; }
    public bool HasBeenFed { get; private set; }

    private float lastTimeOfDay;
    private bool wasNight;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lastTimeOfDay = WorldTime.Instance != null ? WorldTime.Instance.TimeOfDay : 0f;

        wasNight = WorldTime.Instance != null && WorldTime.Instance.IsNight;

        SetSleeping(wasNight);
    }

    // Update is called once per frame
    void Update()
    {
        if (WorldTime.Instance == null)
        {
            return;
        }

        bool isNight = WorldTime.Instance.IsNight;

        // sleep or wake depending on time
        if (isNight != wasNight)
        {
            SetSleeping(isNight);
            wasNight = isNight;
        }

        // prevent need decay when time is paused
        if (WorldTime.Instance.IsPaused)
        {
            return;
        }

        float current = WorldTime.Instance.TimeOfDay;
        float hoursPassed = current - lastTimeOfDay;

        if (hoursPassed < 0)
        {
            hoursPassed += 24f;
        }

        lastTimeOfDay = current;

        if (hoursPassed <= 0f || hoursPassed > 12f)
        {
            return;
        }

        Decay(hoursPassed);
    }

    void Decay(float hours)
    {
        // night multiplier
        float nightMultiplier = WorldTime.Instance.IsNight ? 0.5f : 1f;

        // decay stats
        hunger = Mathf.Max(0f, hunger - hungerDecay * hours * nightMultiplier);
        cleanliness = Mathf.Max(0f, cleanliness - cleanlinessDecay * hours * nightMultiplier);

        if (IsSleeping)
        {
            energy = Mathf.Min(100f, energy + 15f * hours);
        }
        else
        {
            energy = Mathf.Max(0f, energy - energyDecay * hours);
        }

        // happiness decay speeds up with low needs
        float penalty = 1f;

        if (hunger < 30f) penalty += 0.5f;
        if (cleanliness < 30f) penalty += 0.5f;
        if (energy < 30f) penalty += 0.5f;

        happiness = Mathf.Max(0f, happiness - happinessDecay * hours * penalty);

    }

    public void Feed()
    {
        AudioManager.Instance?.PlayChilla();

        hunger = Mathf.Min(100f, hunger + 40f);

        happiness = Mathf.Min(100f, happiness + 5f);

        HasBeenFed = true;
    }

    public void Clean()
    {
        cleanliness = Mathf.Min(100f, cleanliness + 50f);

        happiness = Mathf.Min(100f, happiness + 5f);
    }

    public void Play()
    {
        AudioManager.Instance?.PlayChilla();

        //too tired to play?
        if (energy < 10f)
        {
            return;
        }

        happiness = Mathf.Min(100f, happiness + 30f);

        energy = Mathf.Max(0f, energy - 10f);
    }

    public void SetSleeping(bool sleeping)
    {
        IsSleeping = sleeping;
    }

    public void ToggleSleep()
    {
        IsSleeping = !IsSleeping;
    }
}
