using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "InteractBehaviours/Sequence", fileName = "SequenceIBSO")]
public class SequenceIBSO : InteractBehaviourSO
{
    // A list of the behaviors to execute in sequence
    [SerializeField] private List<InteractBehaviourSO> behaviours = new List<InteractBehaviourSO>();

    // The behavior we will execute next
    private int behaviourIndex = 0;

    public override void Interact(CharacterInteractManager characterInteractManager, CharacterMovement character)
    {
        // Don't interact if there are no defined behaviors
        if (behaviours.Count == 0)
        {
            Debug.LogWarning("No behaviors set in SequenceIBSO!");
            return;
        }

        // Execute the current interaction
        behaviours[behaviourIndex].Interact(characterInteractManager, character);

        // Move on to the next interaction
        // Modulo is a clever way to keep looping through a list!
        behaviourIndex = (behaviourIndex + 1) % behaviours.Count;
    }
}
