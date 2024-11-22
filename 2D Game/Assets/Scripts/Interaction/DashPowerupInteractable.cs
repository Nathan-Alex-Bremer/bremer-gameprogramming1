using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DashPowerupInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject powerupItem;
    // [SerializeField] private AudioSource audioSource;
    // [SerializeField] private AudioClip playOnInteractClip;
    public void Interact(CharacterInteractManager characterInteractManager, CharacterMovement character)
    {
        // Call powerup function
        GameManager.Instance.PlayerGetDashPowerup();
        Debug.Log("Player got powerup!");
        // audioSource.clip = playOnInteractClip;
        // audioSource.Play();

        // Request that the CharacterInteractManager stop tracking this object, since it's going away
        characterInteractManager.StopTrackingInteractable(this);

        // Destroy the GameObject the script is on when interacted with
        Destroy(gameObject);
    }
}
