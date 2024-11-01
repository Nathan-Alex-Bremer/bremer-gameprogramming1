using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractableObject : MonoBehaviour, IInteractable
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clip;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private InteractType interactType;
    public void Interact(CharacterInteractManager characterInteractManager, CharacterMovement character)
    {

        switch (interactType)
        {
            case InteractType.Text:
                Debug.Log("I am an Interactable and I am proud!");
                break;
            case InteractType.Sound:
                audioSource.clip = clip;
                audioSource.Play();
                break;
            case InteractType.Jump:
                rb.AddForce(new Vector3(0f, 10f, 0f), ForceMode.VelocityChange);
                break;
            default:
                break;
        }

    }
}

public enum InteractType
{
    Text,
    Sound,
    Jump
}