using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExampleAudio : MonoBehaviour
{
    // Reference to the AudioSource component that will play our sounds
    [SerializeField] private AudioSource audioSource;

    // Two audio clip asset references
    [SerializeField] private AudioClip firstClip;
    [SerializeField] private AudioClip secondClip;

    private void PlayFirstClip()
    {
        // Set the clip to the desired clip, then play the audio
        audioSource.clip = firstClip;
        audioSource.Play();
    }

    private void PlaySecondClip()
    {
        // Set the clip to the desired clip, then play the audio
        audioSource.clip = secondClip;
        audioSource.Play();
    }

    private void StopPlaying()
    {
        // Stop playing any currently playing audio
        audioSource.Stop();
    }
}
