using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// The IInteractable interface, which scripts can implement to signify they can be interacted with

public interface IInteractable
{
    // This function will execute the functionality of our interaction for this particular interactable object
    public void Interact(CharacterInteractManager characterInteractManager, CharacterMovement character);
}
