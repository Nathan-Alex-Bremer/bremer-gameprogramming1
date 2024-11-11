using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckpointInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform checkpointPosition;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip playOnInteractClip;

    public void Interact(CharacterInteractManager characterInteractManager, CharacterMovement character)
    {
        GameManager.Instance.UpdateCheckpoint(checkpointPosition.position);
        audioSource.clip = playOnInteractClip;
        audioSource.Play();
    }
}
