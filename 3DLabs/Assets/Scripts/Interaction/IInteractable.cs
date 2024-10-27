using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IInteractable
{
    // This function will execute the functionality of our interaction for this particular interactable object
    public void Interact(CharacterInteractManager characterInteractManager, CharacterMovement character);
}
