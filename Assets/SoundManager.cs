using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    // Singleton instance
    public static SoundManager instance;

    // AudioSource for sound effects
    private AudioSource audioSource;

    // Clips for different sound effects
    public AudioClip shootClip;
    public AudioClip explosionClip;

    private void Awake()
    {
        // Ensure only one instance of SoundManager exists
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Persist across scenes
        }
        else
        {
            Destroy(gameObject); // Prevent duplicate instances
        }

        // Get the AudioSource component attached to this GameObject
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    // Method to play sound effects
    public void PlaySound(string soundName)
    {
        switch (soundName)
        {
            case "shoot":
                audioSource.PlayOneShot(shootClip);
                break;
            case "explosion":
                audioSource.PlayOneShot(explosionClip);
                break;
        }
    }

    // Method to stop playing sounds
    public void StopSound()
    {
        audioSource.Stop();
    }
}
