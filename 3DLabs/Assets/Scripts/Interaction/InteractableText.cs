using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractableText : MonoBehaviour, IInteractable
{
    public void Interact(CharacterInteractManager characterInteractManager, CharacterMovement character)
    {
        Debug.Log("I am an Interactable and I am proud!");
    }

}
