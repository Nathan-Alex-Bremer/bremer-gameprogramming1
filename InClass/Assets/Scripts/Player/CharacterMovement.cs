using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Establish components necessary for the script to function
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Animator))]

public class CharacterMovement : MonoBehaviour
{
    // Player needs to move and jump

    #region Variables

    [Header("Player Movement")]
    
    [Tooltip("The max horizontal speed of this character")]
    [SerializeField] private float maxSpeed = 9f;
    [Tooltip("The rate at which this character accelerates")]
    [SerializeField] private float accelerationRate = 9f;
    [Tooltip("The rate at which this character decelerates")]
    [SerializeField] private float decelerationRate = 9f;
    [Tooltip("The amount of power used by this character to jump")]
    [SerializeField] private float jumpForce = 10f;

    // Represents whether the character is on the ground
    private bool isGrounded = false;

    [Tooltip("The layer(s) that the game considers to be the 'ground' for collision ground-checking purposes")]
    [SerializeField] private LayerMask environmentLayerMask;


    [Header("Player Input")]

    private Vector2 movementInput;


    [Header("Component References")]

    private Rigidbody2D rigidbody;
    private BoxCollider2D boxCollider2D;
    private SpriteRenderer spriteRenderer;
    private Animator animator;


    #endregion

    #region Unity Functions

    private void Awake()
    {
        // Grab our component references in code
        rigidbody = GetComponent<Rigidbody2D>();
        boxCollider2D = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        // First, check if we're grounded, so we have it for future operations
        CheckIsGrounded();

        // FixedUpdate is best for physics operations over time
        MoveHorizontal();

        // Limit velocity AFTER moving so we don't speed up after limiting 
        LimitHorizontalVelocity();
    }

    private void Update()
    {
        // If moving right, don't flip sprite
        if (movementInput.x > 0f)
        {
            spriteRenderer.flipX = false;
        }
        // If moving left, flip
        else if (movementInput.x < 0f)
        {
            spriteRenderer.flipX = true;
        }
        // Implicit else: we're not flipping anything if we're not moving

        animator.SetBool("IsMoving", (movementInput.x != 0f));
        animator.SetFloat("Speed", Mathf.Abs(rigidbody.velocity.x));
        animator.SetBool("IsFalling", (rigidbody.velocity.y < 0f));
    }

    #endregion

    #region Custom Functions
    // Regions are just for organization

    // Our character will need a way to receive movement input from our PlayerController

    public void SetMovementInput(Vector2 moveInput)
    {
        // Store the player move input passed in by the PlayerController
        movementInput = moveInput;

        // That's it!
    }

    #region Player Movement

    // Our character should be able to jump
    public void Jump()
    {
        // Only jump if we're on the ground
        if (isGrounded)
        {
            // Apply an upwards impulse force to jump!
            rigidbody.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse); // up is shorthand for (0, 1)

            // Tell our animator that it should play our jump animation
            animator.SetTrigger("Jump");
        }

    }

    // Helps control jump height - if the player stops jumping we want to know so we can cut their momentum early
    public void CancelJump()
    {
        // If we're moving upwards...
        if (rigidbody.velocity.y > 0f)
        {
            // Reduce our current vertical (y axis) velocity to cut the jump short
            // By applying a downward force half as strong as our current upward velocity
            rigidbody.AddForce(Vector2.down * rigidbody.velocity.y * 0.5f, ForceMode2D.Impulse);
        }
    }

    // Our character should be able to move horizontally both on the ground and in the air
    public void MoveHorizontal()
    {
        // If we're trying to move (based on player input)...
        if (Mathf.Abs(movementInput.x) > 0.01f) // Probably better than != 0 because of floating-point imprecision
        {
            // Accelerate by using our horizontal movement input to determine which way to go
            Vector2 dir = new Vector2(movementInput.x, 0f); // A gives us -1, D gives us 1
            rigidbody.AddForce(dir * accelerationRate, ForceMode2D.Force);
        }

        // If we're NOT trying to move, but we're in motion and are on the ground...
        else if (isGrounded && Mathf.Abs(rigidbody.velocity.x) > 0.1f) // If the value we're comparing to is too small we can overshoot
        {
            // Decelerate by applying an opposite force
            Vector2 dir = new Vector2(Mathf.Sign(rigidbody.velocity.x) * -1f, 0f);
            rigidbody.AddForce(dir * decelerationRate, ForceMode2D.Force);
        }
    }

    // We need a way to limit the velocity of our character!
    public void LimitHorizontalVelocity()
    {
        // We're basically going to add an opposite force to the player equal to however much higher their current speed is than their max speed
        // First, calculate how much we're speeding by
        float excessSpeed = Mathf.Abs(rigidbody.velocity.x) - maxSpeed;

        if (excessSpeed > 0f)
        {
            // Get opposite direction of horizontal velocity
            Vector2 dir = new Vector2(Mathf.Sign(rigidbody.velocity.x) * -1f, 0f);
            // Apply counteracting force in the opposite direction INSTANTLY as an impulse, to instantly drop the player's speed to our limit
            rigidbody.AddForce(dir * excessSpeed, ForceMode2D.Impulse);
        }
    }

    // We need a way to check whether the player is on the ground, so we know whether the player can jump
    public void CheckIsGrounded()
    {
        // Physics operations yeah yeah yeah
        // Allow us to ask about the world from a physics perspective (are there objects in the way, any colliders nearby, etc)
        // For example, raycasts - shooting a ray out from the object at a given angle and distance to see if it collides with anything
        // Boxcast: Like a raycast, but we slide a box around that ray, and we get info on whether it hits something (we'll use this)

        //Making our box cast to check the rectangular area under the character's collider for objects in the environment
        RaycastHit2D boxCastHit = Physics2D.BoxCast(boxCollider2D.bounds.center,      // The box's origin
                                            boxCollider2D.bounds.size,        // The box's size
                                            0,                                // The box's rotation
                                            Vector2.down,                     // The ray's direction
                                            0.1f,                             // How far to slide the box
                                            environmentLayerMask);            // Layers our box is allowed to collide with

        // We're on the ground if our boxcast hit a collider
        isGrounded = (boxCastHit.collider != null);

        // Telling the animator whether we're in a grounded state
        animator.SetBool("IsGrounded", isGrounded);
    }

    #endregion

    public void Damage(int damageAmount)
    {
        Debug.Log($"The character took {damageAmount} damage!");

        // Notify the GameManager that the player lost!
        GameManager.Instance.PlayerLost();
    }

    #endregion
}
