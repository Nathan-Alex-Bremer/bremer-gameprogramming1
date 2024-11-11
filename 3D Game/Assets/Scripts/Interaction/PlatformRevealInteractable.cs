using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformRevealInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private List<Transform> platforms;
    [SerializeField] private float revealTime = 10f;
    private Coroutine revealPlatformsCoroutine = null;
    private bool platformsRevealed = false;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip playOnInteractClip;

    public void Interact(CharacterInteractManager characterInteractManager, CharacterMovement character)
    {
        // If we've already revealed the platforms, do nothing
        if (platformsRevealed) return;

        // Otherwise, reveal the platforms for a set number of seconds
        revealPlatformsCoroutine = StartCoroutine(RevealPlatformsCoroutine());
    }

    private IEnumerator RevealPlatformsCoroutine()
    {
        // Mark platforms as revealed
        platformsRevealed = true;
        audioSource.clip = playOnInteractClip;
        audioSource.Play();

        // Set platform objects as active
        foreach (Transform t in platforms)
        {
            t.gameObject.SetActive(true);
        }

        // Wait for revealTIme seconds
        yield return new WaitForSeconds(revealTime);

        // Set platform objects as inactive
        foreach (Transform t in platforms)
        {
            t.gameObject.SetActive(false);
        }

        // Mark platforms as unrevealed
        platformsRevealed = false;

        revealPlatformsCoroutine = null;
    }
}
