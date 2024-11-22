using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioOnExitTrigger : MonoBehaviour
{
    // Reference to the AudioSource component that will play our sounds
    [SerializeField] private AudioSource audioSource;

    // Two audio clip asset references
    [SerializeField] private AudioClip clip;

    private void PlayClip()
    {
        // Set the clip to the desired clip, then play the audio
        audioSource.clip = clip;
        audioSource.Play();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayClip();
        }
    }
}
