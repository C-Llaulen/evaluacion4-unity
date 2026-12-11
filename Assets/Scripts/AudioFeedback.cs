using UnityEngine;

public class AudioFeedback : MonoBehaviour
{
    public static AudioFeedback Instance;

    [Header("Audio Sources")]
    public AudioSource audioSource;     
    public AudioSource musicSource;     

    [Header("Ambiente")]
    public AudioClip forestAmbience;
    [Range(0f, 1f)] public float musicVolume = 0.25f;

    [Header("Sound Effects (Originales)")]
    public AudioClip gem;
    public AudioClip bodyFall;
    public AudioClip gameOver;
    public AudioClip victory;

    [Header("Sound Effects (Nuevos)")]
    public AudioClip hitAttack;         
    public AudioClip passArch;          

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        if (musicSource != null && forestAmbience != null)
        {
            musicSource.clip = forestAmbience;
            musicSource.loop = true;
            musicSource.volume = musicVolume;
            musicSource.Play();
        }
    }


    public void PlayCollect()
    {
        PlaySound(gem);
    }

    public void PlayDamage()
    {
        PlaySound(bodyFall);
    }

    public void PlayLose()
    {
        if (musicSource != null) musicSource.Stop();
        PlaySound(gameOver, false);
    }

    public void PlayWin()
    {
        if (musicSource != null) musicSource.Stop();
        PlaySound(victory, false);
    }


    public void PlayHit()
    {
        PlaySound(hitAttack);
    }

    public void PlayArch()
    {
        PlaySound(passArch, false);
    }

    private void PlaySound(AudioClip clip, bool variarTono = true)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.pitch = variarTono ? Random.Range(0.95f, 1.05f) : 1f;
            audioSource.PlayOneShot(clip);
        }
    }
}
