using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(AudioSource))]

public abstract class BaseMovement : MonoBehaviour
{
    // Define any variables and functions every movement object needs
    #region Variables
    [Header("Character - Ground Movement")]
    public float currentMaxSpeed = 7f; // The current max move speed of this object

    [Header("Character - Air Movement")]
    [SerializeField] protected float jumpForce = 6f; // The amount of power used by this object to jump

    [Header("Character - Character Input")]
    protected Vector2 movementInput; // The 2D movement input from the controller
    protected Vector3 movementDirection; // The 3D direction in which this character should move

    [Header("Character - Component/Object References")]
    [SerializeField] protected Animator animator;
    [SerializeField] protected CapsuleCollider capsuleCollider;
    [SerializeField] protected Rigidbody rigidbody;
    [SerializeField] protected AudioSource audioSource;
    [SerializeField] protected Transform characterModel;

    #endregion

    #region Custom Functions

    #region Input

    // Virtual functions can have base implementations and can be overridden in child classes
    public virtual void SetMovementInput(Vector2 moveInput)
    {
        movementInput = moveInput;
    }

    #endregion

    #region Movement

    // All child classes MUST (mandatory) implement this function (thus, abstract)
    protected abstract void MoveCharacter();

    // All child classes CAN (optional) implement this function (thus, virtual)
    protected virtual void RotateCharacter()
    {
        // Do nothing
    }

    public virtual void Jump()
    {
        // Do nothing
    }

    public virtual void CancelJump()
    {
        // Do nothing
    }

    public virtual void StartSprinting()
    {
        // Do nothing
    }

    public virtual void StopSprinting()
    {
        // Do nothing
    }

    #endregion

    #endregion
}
