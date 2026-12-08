using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;

    [SerializeField]private AudioClip buttonClick;
    [SerializeField] private AudioClip explosionClip;
    [SerializeField] private AudioClip powerupClip;
    [SerializeField] private AudioClip deathClip;

    [SerializeField] private AudioClip matchMusic;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    public void PlayButton()
    {
        PlaySFX(buttonClick);
    }

    public void PlayExplosion()
    {
        PlaySFX(explosionClip);
    }

    public void PlayPowerup()
    {
        PlaySFX(powerupClip);
    }

    public void PlayDeath()
    {
        PlaySFX(deathClip);
    }

    public void PlayMatchMusic()
    {
        PlayMusic(matchMusic);
    }

    private void PlaySFX(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        sfxSource.PlayOneShot(clip);
    }

    private void PlayMusic(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        if (musicSource.clip == clip)
        {
            return;
        }

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }
}
