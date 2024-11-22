using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterInteractManager : MonoBehaviour
{
    // Script will live on a GameObject that has a trigger, in our character's hierarchy
    // Listens for trigger enter and exit, and tracks objects in the trigger

    // We can treat interfaces as types, so this is a list of objects that implement IInteractable
    private List<IInteractable> interactableObjects = new List<IInteractable>();

    // Keep a reference to our character that we can pass into the Interact() function (IInteractable)
    [SerializeField] private CharacterMovement owningCharacter;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Get any component on the other object that has the IInteractable interface
        // IInteractable interactable = other.GetComponent<IInteractable>();

        // if (interactable != null)
        Debug.Log("Something entered trigger");

        // Does the same as above, just in a single line
        // "out" declares the variable interactable and puts whatever was found into that variable
        if (other.TryGetComponent<IInteractable>(out IInteractable interactable))
        {
            Debug.Log("Found interactable!");
            TrackInteractable(interactable);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent<IInteractable>(out IInteractable interactable))
        {
            StopTrackingInteractable(interactable);
        }
    }

    // Called by PlayerController when the Interact input occurs
    public void Interact()
    {
        Debug.Log("Interact called!");
        // Do nothing if there's nothing to interact with
        if (interactableObjects.Count == 0) { return; }

        // Interact with the first interactable in the list
        interactableObjects[0].Interact(this, owningCharacter);
    }

    private void TrackInteractable(IInteractable interactableToTrack)
    {
        // Track object in our interactableObjects list
        interactableObjects.Add(interactableToTrack);
    } 
    
    public void StopTrackingInteractable(IInteractable trackedInteractable)
    {
        // If we're tracking this object
        if (interactableObjects.Contains(trackedInteractable))
        {
            // Remove it from the list, stop tracking it
            interactableObjects.Remove(trackedInteractable);
        }
    }
}
