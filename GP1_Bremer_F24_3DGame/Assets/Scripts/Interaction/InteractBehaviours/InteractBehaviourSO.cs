using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Represents some action to perform whenever we're interacted with
public abstract class InteractBehaviourSO : ScriptableObject
{
    // This function will be overridden, and the implementation will determine the interact behavior
    public abstract void Interact(CharacterInteractManager characterInteractManager, CharacterMovement character);
}
