using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptableInteractable : MonoBehaviour, IInteractable
{
    // Scriptable object that determines the interaction behaviour
    // No need for an instance here since we're not modifying the data
    [SerializeField] private InteractBehaviourSO interactBehaviour;

    public void Interact(CharacterInteractManager characterInteractManager, CharacterMovement character)
    {
        // Execute the interact behaviour when interacted with
        interactBehaviour.Interact(characterInteractManager, character);
    }
}
