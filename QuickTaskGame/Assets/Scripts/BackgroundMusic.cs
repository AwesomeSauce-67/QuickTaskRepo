using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    public AudioClip music;
    public float volume = 0.5f;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.clip = music;
        audioSource.volume = volume;
        audioSource.loop = true;
        audioSource.playOnAwake = true;

        audioSource.Play();
    }
}