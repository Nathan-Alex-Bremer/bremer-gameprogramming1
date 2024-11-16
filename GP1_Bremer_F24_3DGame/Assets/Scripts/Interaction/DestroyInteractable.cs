using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyInteractable : MonoBehaviour, IInteractable
{
    // Since we're implementing IInteractable, we need an Interact() function
    public void Interact(CharacterInteractManager characterInteractManager, CharacterMovement character)
    {
        // Request that the CharacterInteractManager stop tracking this object, since it's going away
        characterInteractManager.StopTrackingInteractable(this);

        // Destroy the GameObject the script is on when interacted with
        Destroy(gameObject); 
    }
}
