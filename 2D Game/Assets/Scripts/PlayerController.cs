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
    [SerializeField] private CharacterInteractManager characterInteractManager;

    #endregion

    #region Unity Functions

    private void Awake()
    {
        playerInputActions = new PlayerInputActions();
    }

    private void Start()
    {
        GameState.Instance.onGamePaused.AddListener(OnGamePausedReceived);
        GameState.Instance.onGameResumed.AddListener(OnGameResumedReceived);
        GameState.Instance.onPlayerWon.AddListener(OnPlayerWonReceived);
        GameState.Instance.onPlayerLost.AddListener(OnPlayerLostReceived);
        GameState.Instance.onPlayerLostLife.AddListener(OnPlayerLostLifeReceived);
    }

    private void OnDestroyed()
    {
        GameState.Instance.onGamePaused.RemoveListener(OnGamePausedReceived);
        GameState.Instance.onGameResumed.RemoveListener(OnGameResumedReceived);
        GameState.Instance.onPlayerWon.RemoveListener(OnPlayerWonReceived);
        GameState.Instance.onPlayerLost.RemoveListener(OnPlayerLostReceived);
        GameState.Instance.onPlayerLostLife.RemoveListener(OnPlayerLostLifeReceived);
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

        playerInputActions.Player.Dash.performed += DashActionPerformed;

        playerInputActions.Player.TogglePause.performed += TogglePauseActionPerformed;
        playerInputActions.PauseMenu.TogglePause.performed += TogglePauseActionPerformed;

        playerInputActions.Player.Interact.performed += InteractActionPerformed;

    }

    private void UnsubscribeInputActions()
    {
        playerInputActions.Player.Run.started -= MoveAction;
        playerInputActions.Player.Run.performed -= MoveAction;
        playerInputActions.Player.Run.canceled -= MoveAction;

        playerInputActions.Player.Jump.performed -= JumpActionPerformed;
        playerInputActions.Player.Jump.canceled -= JumpActionCanceled;

        playerInputActions.Player.Dash.performed -= DashActionPerformed;

        playerInputActions.Player.TogglePause.performed -= TogglePauseActionPerformed;
        playerInputActions.PauseMenu.TogglePause.performed -= TogglePauseActionPerformed;

        playerInputActions.Player.Interact.performed -= InteractActionPerformed;
    }

    #endregion

    #region Custom Functions

    private void SwitchActionMap(string mapName = "")
    {
        playerInputActions.Player.Disable();
        playerInputActions.PauseMenu.Disable();

        switch(mapName)
        {
            case "Player":
                playerInputActions.Player.Enable();

                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;

                break;

            case "PauseMenu":
                playerInputActions.PauseMenu.Enable();

                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                break;

            default:
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                break;
        }
    }

    private void MoveAction(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
        characterMovement.SetMovementInput(movementInput);
    }

    private void JumpActionPerformed(InputAction.CallbackContext context) {
        characterMovement.Jump();
        // characterMovement.WallJump();
    }

    private void JumpActionCanceled(InputAction.CallbackContext context) {
        characterMovement.CancelJump();
    }

    private void TogglePauseActionPerformed(InputAction.CallbackContext context)
    {
        GameManager.Instance.TogglePause();
    }

    private void InteractActionPerformed(InputAction.CallbackContext context)
    {
        characterInteractManager.Interact();
        Debug.Log("The player is trying to interact!");
    }

    private void DashActionPerformed(InputAction.CallbackContext context)
    {
        characterMovement.DashAction();
        Debug.Log("The player is trying to dash!");
    }

    private void OnGamePausedReceived()
    {
        SwitchActionMap("PauseMenu");
    }

    private void OnGameResumedReceived()
    {
        SwitchActionMap("Player");
    }

    private void OnPlayerWonReceived()
    {
        SwitchActionMap("");
    }

    private void OnPlayerLostReceived()
    {
        SwitchActionMap("");
    }

    // Hacky solution to an animator bug
    private void OnPlayerLostLifeReceived()
    {
        characterMovement.SuddenlyDead();
    }

    #endregion

}
