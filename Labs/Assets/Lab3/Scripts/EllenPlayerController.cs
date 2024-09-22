using System.Collections;
using System.Collections.Generic;
using Unity.PlasticSCM.Editor.WebApi;
using UnityEngine;
using UnityEngine.InputSystem;

public class EllenPlayerController : MonoBehaviour
{

    private EllenInputActions ellenInputActions;

    // Storing movement input
    private Vector2 movementInput;

    // TODO: Add a reference to our movement system code here
    [SerializeField] private EllenCharacterMovement ellenCharacterMovement;

    void Awake()
    {
        ellenInputActions = new EllenInputActions();
    }

    private void OnEnable()
    {
        SubscribeInputActions();
        ellenInputActions.Player.Enable();

    }

    private void OnDisable()
    {
        UnsubscribeInputActions();
        ellenInputActions.Player.Disable();
    }

    private void SubscribeInputActions()
    {
        ellenInputActions.Player.Move.started += MoveAction;
        ellenInputActions.Player.Move.performed += MoveAction;
        ellenInputActions.Player.Move.canceled += MoveAction;

        ellenInputActions.Player.Jump.performed += JumpActionPerformed;
        ellenInputActions.Player.Jump.canceled += JumpActionCanceled;
    }

    private void UnsubscribeInputActions()
    {
        ellenInputActions.Player.Move.started -= MoveAction;
        ellenInputActions.Player.Move.performed -= MoveAction;
        ellenInputActions.Player.Move.canceled -= MoveAction;

        ellenInputActions.Player.Jump.performed -= JumpActionPerformed;
        ellenInputActions.Player.Jump.canceled -= JumpActionCanceled;
    }

    private void MoveAction(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
        ellenCharacterMovement.SetMovementInput(movementInput);
    }

    private void JumpActionPerformed(InputAction.CallbackContext context)
    {
        ellenCharacterMovement.Jump();
    }

    private void JumpActionCanceled(InputAction.CallbackContext context)
    {
        ellenCharacterMovement.CancelJump();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
