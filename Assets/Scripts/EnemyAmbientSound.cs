using UnityEngine;

public class EnemyAmbientSound : MonoBehaviour
{
    public AudioClip ambientClip;
    public float minInterval = 3f;
    public float maxInterval = 7f;

    private AudioSource audioSource;
    private float nextSoundTime;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        nextSoundTime = Time.time + Random.Range(0.5f, maxInterval);
    }

    private void Update()
    {
        if (audioSource == null || ambientClip == null)
            return;

        if (Time.time >= nextSoundTime)
        {
            audioSource.PlayOneShot(ambientClip);
            nextSoundTime = Time.time + Random.Range(minInterval, maxInterval);
        }
    }
}