using System.Collections;
using System.Collections.Generic;
using UnityEditor.Build.Content;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    #region Variables
    private PlayerInputActions playerInputActions;
    private Vector2 movementInput;

    [SerializeField] private BaseMovement baseMovement;
    [SerializeField] private CharacterInteractManager characterInteractManager;

    #endregion

    #region Unity Functions

    private void Awake()
    {
        playerInputActions = new PlayerInputActions();
    }

    private void Start()
    {
        // Not needed without a GameState
    }

    private void OnDestroy()
    {
        // Not needed without a GameState   
    }

    private void OnEnable()
    {
        SubscribeInputActions();
        playerInputActions.Player.Enable();
    }

    private void OnDisable()
    {
        UnsubscribeInputActions();
        playerInputActions.Player.Disable();
    }

    #endregion

    #region Custom Functions

    #region Input Handling

    private void SubscribeInputActions()
    {
        playerInputActions.Player.Move.started += MoveAction;
        playerInputActions.Player.Move.performed += MoveAction;
        playerInputActions.Player.Move.canceled += MoveAction;

        playerInputActions.Player.Jump.performed += JumpActionPerformed;
        playerInputActions.Player.Jump.canceled += JumpActionCanceled;

        playerInputActions.Player.Sprint.performed += SprintActionPerformed;
        playerInputActions.Player.Sprint.canceled += SprintActionCanceled;

        playerInputActions.Player.Interact.performed += InteractActionPerformed;
    }

    private void UnsubscribeInputActions()
    {
        playerInputActions.Player.Move.started -= MoveAction;
        playerInputActions.Player.Move.performed -= MoveAction;
        playerInputActions.Player.Move.canceled -= MoveAction;

        playerInputActions.Player.Jump.performed -= JumpActionPerformed;
        playerInputActions.Player.Jump.canceled -= JumpActionCanceled;

        playerInputActions.Player.Sprint.performed -= SprintActionPerformed;
        playerInputActions.Player.Sprint.canceled -= SprintActionCanceled;

        playerInputActions.Player.Interact.performed -= InteractActionPerformed;
    }

    #endregion

    #region Input Actions

    private void MoveAction(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
        Debug.Log("The player is trying to move: " + movementInput);
        baseMovement.SetMovementInput(movementInput);
    }

    private void JumpActionPerformed(InputAction.CallbackContext context)
    {
        Debug.Log("THe player is trying to jump!");
        baseMovement.Jump();
    }

    private void JumpActionCanceled(InputAction.CallbackContext context)
    {
        Debug.Log("The player is trying to Stop Jumping!");
        baseMovement.CancelJump();
    }

    //private void TogglePauseActionPerformed(InputAction.CallbackContext context)
    //{
    //    GameManager.Instance.TogglePause();
    //}

    private void SprintActionPerformed(InputAction.CallbackContext context)
    {
        Debug.Log("The player is starting to sprint!");
        baseMovement.StartSprinting();

    }

    private void SprintActionCanceled(InputAction.CallbackContext context)
    {
        Debug.Log("The player is no longer sprinting!");
        baseMovement.StopSprinting();
    }

    #endregion

    private void InteractActionPerformed(InputAction.CallbackContext context)
    {
        Debug.Log("Player is trying to interact!");
        characterInteractManager.Interact();
    }

    #region Pause Callbacks

    //private void OnGamePausedReceived()
    //{
    //    SwitchActionMap("UI");
    //}

    //private void OnGameResumedReceived()
    //{
    //    SwitchActionMap("Player");
    //}

    #endregion

    #endregion

}
