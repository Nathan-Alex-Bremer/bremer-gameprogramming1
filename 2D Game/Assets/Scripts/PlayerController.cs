using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    #region Variables
    // Storing movement input
    private PlayerInputActions playerInputActions;

    private Vector2 movementInput;

    [SerializeField] private CharacterMovement characterMovement;

    #endregion

    #region Unity Functions

    private void Awake()
    {
        playerInputActions = new PlayerInputActions();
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

    private void SubscribeInputActions()
    {
        playerInputActions.Player.Run.started += MoveAction;
        playerInputActions.Player.Run.performed += MoveAction;
        playerInputActions.Player.Run.canceled += MoveAction;

        playerInputActions.Player.Jump.performed += JumpActionPerformed;
        playerInputActions.Player.Jump.canceled += JumpActionCanceled;
    }

    private void UnsubscribeInputActions()
    {
        playerInputActions.Player.Run.started -= MoveAction;
        playerInputActions.Player.Run.performed -= MoveAction;
        playerInputActions.Player.Run.canceled -= MoveAction;

        playerInputActions.Player.Jump.performed -= JumpActionPerformed;
        playerInputActions.Player.Jump.canceled -= JumpActionCanceled;
    }

    #endregion

    #region Custom Functions

    private void MoveAction(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
        characterMovement.SetMovementInput(movementInput);
    }

    private void JumpActionPerformed(InputAction.CallbackContext context) {
        characterMovement.Jump();
        characterMovement.WallJump();
    }

    private void JumpActionCanceled(InputAction.CallbackContext context) {
        characterMovement.CancelJump();
    }

    #endregion

}
