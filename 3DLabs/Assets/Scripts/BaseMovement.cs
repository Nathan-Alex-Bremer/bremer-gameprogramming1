using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(AudioSource))]

public abstract class BaseMovement : MonoBehaviour
{
    #region Variables
    public float currentMaxSpeed = 7f;

    [SerializeField] protected float jumpForce = 6f;

    protected Vector2 movementInput;
    protected Vector3 movementDirection;

    [SerializeField] protected Animator animator;
    [SerializeField] protected CapsuleCollider capsuleCollider;
    [SerializeField] protected Rigidbody rigidbody;
    [SerializeField] protected AudioSource audioSource;
    [SerializeField] protected Transform characterModel;

    #endregion

    #region Custom Functions

    #region Input

    public virtual void SetMovementInput(Vector2 moveInput)
    {
        movementInput = moveInput;
    }

    #endregion

    #region Movement

    protected abstract void MoveCharacter();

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
