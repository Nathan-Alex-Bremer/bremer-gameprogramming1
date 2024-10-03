using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.InputSystem; // We need this to use the Input System package in our script!

public class PlayerController : MonoBehaviour
{

    // The object we'll use to subscribe to input events
    // Whatever we named the InputActions we made earlier, we'll need that name here
    private PlayerInputActions playerInputActions;

    // Where we'll store our movement input when it occurs
    private Vector2 movementInput;

    [Header("Component / Object References")] // Useful for organization - optional
    [SerializeField] private CharacterMovement characterMovement; // Set in the editor

    private void Awake()
    {
        // This is the object that listens for inputs, at the hardware level
        playerInputActions = new PlayerInputActions();

    }

    private void Start()
    {
        // Create GameState callback listeners
        GameState.Instance.OnGamePaused.AddListener(OnGamePausedReceived);
        GameState.Instance.OnGameResumed.AddListener(OnGameResumedReceived);
    }

    private void OnDestroy()
    {
        // Remove GameState callback listeners
        GameState.Instance.OnGamePaused.RemoveListener(OnGamePausedReceived);
        GameState.Instance.OnGameResumed.RemoveListener(OnGameResumedReceived);
    }

    private void OnEnable()
    {
        // When the object is activated, subscribe our inputs
        SubscribeInputActions();

        // Start listening to inputs
        SwitchActionMap("Player"); // Enables the player action map only
    }

    private void OnDisable()
    {
        // When the object is deactivated, unsubscribe our inputs
        // This prevents Null Reference Exceptions!
        UnsubscribeInputActions();

        // Stop listening to inputs
        SwitchActionMap(); // Disables all action maps
    }

    private void SubscribeInputActions()
    {
        // Here we can "subscribe" our functions to input action events
        // But every subscribe needs an unsubscribe!
        // Basically, we're telling the input action listener, whenever a given input is given, let us know so we can run this function
        playerInputActions.Player.Move.started += MoveAction;
        playerInputActions.Player.Move.performed += MoveAction;
        playerInputActions.Player.Move.canceled += MoveAction;

        playerInputActions.Player.Jump.performed += JumpActionPerformed;
        playerInputActions.Player.Jump.canceled += JumpActionCanceled;

        playerInputActions.Player.TogglePause.performed += TogglePauseActionPerformed;
        playerInputActions.UI.TogglePause.performed += TogglePauseActionPerformed;

    }

    private void UnsubscribeInputActions()
    {
        // Here we can "unsubscribe" our functions to input action events
        // Every subscribe needs an unsubscribe!
        // Basically, we're telling the input action listener to stop listening for inputs so we don't get an error
        playerInputActions.Player.Move.started -= MoveAction;
        playerInputActions.Player.Move.performed -= MoveAction;
        playerInputActions.Player.Move.canceled -= MoveAction;

        playerInputActions.Player.Jump.performed -= JumpActionPerformed;
        playerInputActions.Player.Jump.canceled -= JumpActionCanceled;

        playerInputActions.Player.TogglePause.performed -= TogglePauseActionPerformed;
        playerInputActions.UI.TogglePause.performed -= TogglePauseActionPerformed;

    }

    // Helper function to switch to a single action map in our PlayerInputActions
    private void SwitchActionMap(string mapName = "")
    {
        // Disable all action maps
        playerInputActions.Player.Disable();
        playerInputActions.UI.Disable();

        // Enable only the action map we want
        switch(mapName)
        {
            case "Player":
                // Enable the corresponding action map
                playerInputActions.Player.Enable();

                // Hide and lock the cursor
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
                break;

            case "UI":
                // Enable the corresponding action map
                playerInputActions.UI.Enable();

                // Show and unlock the cursor
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                break;

            default:

                // Show and unlock the cursor
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                break;
        }
    }

    // The functions that actually get called
    private void MoveAction(InputAction.CallbackContext context)
    {
        // Reading in the Vector2 value of our player input
        movementInput = context.ReadValue<Vector2>();
        Debug.Log($"The player is trying to move: {movementInput}");

        // Pass movement input to CharacterMovement component
        characterMovement.SetMovementInput(movementInput);
    }

    private void JumpActionPerformed(InputAction.CallbackContext context)
    {
        Debug.Log("The player is trying to jump!");

        // Tell the CharacterMovement component to jump
        characterMovement.Jump();
    }

    private void JumpActionCanceled(InputAction.CallbackContext context)
    {
        Debug.Log("The player is trying to stop jumping!");

        // Tell the CharacterMovement component to stop ascending
        characterMovement.CancelJump();
    }

    private void TogglePauseActionPerformed(InputAction.CallbackContext context)
    {
        Debug.Log("The player is trying to pause/unpause!");
        GameManager.Instance.TogglePause();
    }

    private void OnGamePausedReceived()
    {
        SwitchActionMap("UI");
    }

    private void OnGameResumedReceived()
    {
        SwitchActionMap("Player");
    }

}
