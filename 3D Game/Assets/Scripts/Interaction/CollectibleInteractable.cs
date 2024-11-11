using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectibleInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject collectibleItem;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip playOnInteractClip;
    public void Interact(CharacterInteractManager characterInteractManager, CharacterMovement character)
    {
        // Call powerup function
        GameManager.Instance.PlayerGetCollectible();
        audioSource.clip = playOnInteractClip;
        audioSource.Play();

        // Request that the CharacterInteractManager stop tracking this object, since it's going away
        characterInteractManager.StopTrackingInteractable(this);

        // Destroy the GameObject the script is on when interacted with
        Destroy(gameObject);
    }
}
