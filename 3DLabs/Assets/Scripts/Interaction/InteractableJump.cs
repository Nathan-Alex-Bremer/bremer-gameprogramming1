using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractableJump : MonoBehaviour, IInteractable
{
    [SerializeField] private Rigidbody rb;

    public void Interact(CharacterInteractManager characterInteractManager, CharacterMovement character)
    {
        rb.AddForce(new Vector3(0f, 10f, 0f), ForceMode.VelocityChange);
    }
}
