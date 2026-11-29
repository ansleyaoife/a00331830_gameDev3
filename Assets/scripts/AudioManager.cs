using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource sfxSource;

    //crop sounds
    [SerializeField] private AudioClip plantingSound;
    [SerializeField] private AudioClip harvestingSound;

    // chilla sounds
    [SerializeField] private AudioClip chillaSound;

    // puzzle sounds
    [SerializeField] private AudioClip obstacleSound;
    [SerializeField] private AudioClip completionSound;

    // ui sounds
    [SerializeField] private AudioClip buttonSound;

    void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void PlayPlanting()
    {
        PlaySound(plantingSound);
    }
    public void PlayHarvesting()
    {
        PlaySound(harvestingSound);
    }

    public void PlayChilla()
    {
        PlaySound(chillaSound);
    }
    public void PlayObstacle()
    {
        PlaySound(obstacleSound);
    }
    public void PlayCompletion()
    {
        PlaySound(completionSound);
    }
    public void PlayButton()
    {
        PlaySound(buttonSound);
    }
}
