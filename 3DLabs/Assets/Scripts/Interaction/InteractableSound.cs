using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractableSound : MonoBehaviour, IInteractable
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clip;
    [SerializeField] private InteractType interactType;
    public void Interact(CharacterInteractManager characterInteractManager, CharacterMovement character)
    {

        audioSource.clip = clip;
        audioSource.Play();

    }
}

