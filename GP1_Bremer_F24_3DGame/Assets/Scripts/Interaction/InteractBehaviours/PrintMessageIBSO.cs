using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "InteractBehaviours/PrintMessage", fileName = "PrintMessageIBSO")]
public class PrintMessageIBSO : InteractBehaviourSO
{
    // Message to print when interacted with
    [SerializeField] private string messageToPrint;


    // Use "override" keyword when overriding an abstract function
    public override void Interact(CharacterInteractManager characterInteractManager, CharacterMovement character)
    {
        // When interacted with, print the message
        Debug.Log("PrintMessageIBSO: " + messageToPrint);
    }
}
