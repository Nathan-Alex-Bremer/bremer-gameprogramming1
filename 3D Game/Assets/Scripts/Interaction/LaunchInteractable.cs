using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaunchInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private float launchForce = 10f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip playOnInteractClip;
    public void Interact(CharacterInteractManager characterInteractManager, CharacterMovement character)
    {
        GameManager.Instance.PlayerApplyForce(Vector3.up, launchForce);
        audioSource.clip = playOnInteractClip;
        audioSource.Play();
    }
}
