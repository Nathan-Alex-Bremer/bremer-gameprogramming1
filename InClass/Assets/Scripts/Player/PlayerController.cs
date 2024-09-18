using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // We need this to use the Input System package in our script!

public class PlayerController : MonoBehaviour
{

    // The object we'll use to subscribe to input events
    // Whatever we named the InputActions we made earlier, we'll need that name here
    private PlayerInputActions playerInputActions;

    // Where we'll store our movement input when it occurs
    private Vector2 movementInput;

    private void Awake()
    {
        // This is the object that listens for inputs, at the hardware level
        playerInputActions = new PlayerInputActions();

        // Actually perform our event subscriptions
        SubscribeInputActions();
    }

    private void OnEnable()
    {
        // When the object is activated, subscribe our inputs
        SubscribeInputActions();

        // Start listening to inputs
        playerInputActions.Player.Enable();
    }

    private void OnDisable()
    {
        // When the object is deactivated, unsubscribe our inputs
        // This prevents Null Reference Exceptions!
        UnsubscribeInputActions();

        // Stop listening to inputs
        playerInputActions.Player.Disable();
    }

    private void SubscribeInputActions()
    {
        // Here we can "subscribe" our functions to input action events
        // But every subscribe needs an unsubscribe!
        // Basically, we're telling the input action listener, whenever a given input is given, let us know so we can run this function
        playerInputActions.Player.Move.started += MoveAction;
        playerInputActions.Player.Move.performed += MoveAction;
        playerInputActions.Player.Move.canceled += MoveAction;
        playerInputActions.Player.Dance.performed += DanceActionPerformed;

    }

    private void UnsubscribeInputActions()
    {
        // Here we can "unsubscribe" our functions to input action events
        // Every subscribe needs an unsubscribe!
        // Basically, we're telling the input action listener to stop listening for inputs so we don't get an error
        playerInputActions.Player.Move.started -= MoveAction;
        playerInputActions.Player.Move.performed -= MoveAction;
        playerInputActions.Player.Move.canceled -= MoveAction;
        playerInputActions.Player.Dance.performed -= DanceActionPerformed;

    }

    // The functions that actually get called
    private void MoveAction(InputAction.CallbackContext context)
    {
        // Reading in the Vector2 value of our player input
        movementInput = context.ReadValue<Vector2>();
        Debug.Log($"The player is trying to move: {movementInput}");
    }

    private void DanceActionPerformed(InputAction.CallbackContext context)
    {
        Debug.Log("The player is trying to dance!");
    }
}
