using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Force Unity to require other components necessary for this class to function
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Animator))]
public class CharacterMovement2D : MonoBehaviour
{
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
    // Represents whether the character is on the ground or not
    private bool isGrounded = false;
    [Tooltip("The layer(s) that the game consider to be the 'ground' for ground-checking purposes")]
    [SerializeField] private LayerMask environmentLayerMask;

    [Header("Player Input")]
    private Vector2 movementInput;

    [Header("Component References")]
    private Rigidbody2D rigidbody;
    private BoxCollider2D boxCollider2D;
    private SpriteRenderer spriteRendrer;
    private Animator animator;

    #endregion

    #region Unity Functions

    private void Awake()
    {
        // Grab our component references (in code)
        rigidbody = GetComponent<Rigidbody2D>();
        boxCollider2D = GetComponent<BoxCollider2D>();
        spriteRendrer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        // First, check if we're grounded. Then if we need this info for other operations,
        // we'll know our correct ground status since we checked it first.
        CheckIsGrounded();

        // Any time we want to do physics operations over time
        // (like applying force / moving), we do them in FixedUpdate(), not Update()
        MoveHorizontal();

        // Limit our velocity AFTER moving, so we don't speed up after limiting has been performed
        LimitHorizontalVelocity();
    }

    private void Update()
    {
        // if moving right
        if (movementInput.x > 0f)
            spriteRendrer.flipX = false; // don't flip sprite
        else if (movementInput.x < 0f) // if moving left
            spriteRendrer.flipX = true; // do flip sprite
        // Implicit else: If not moving, do nothing

        animator.SetBool("IsMoving", (movementInput.x != 0f));
        animator.SetFloat("Speed", Mathf.Abs(rigidbody.velocity.x));
        animator.SetBool("IsFalling", (rigidbody.velocity.y < 0f));
    }

    #endregion

    #region Custom Functions

    // Our character will need a way to receive movement input from our PlayerController
    public void SetMovementInput(Vector2 moveInput)
    {
        // Store the player move input passed in by the PlayerController
        movementInput = moveInput;
    }

    #region Player Movement

    // Our character should be able to Jump
    public void Jump()
    {
        // Only jump if we're on the ground
        if (isGrounded)
        {
            // Apply an upwards impulse of force to jump
            rigidbody.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

            // Tell our animator that it should play our jumping animation
            animator.SetTrigger("Jump");
        }
    }

    // We also want to know if the player stops jumping, so we can cut their momentum early
    public void CancelJump()
    {
        // If we're moving upwards
        if (rigidbody.velocity.y > 0f)
        {
            // Reduce our current vertical (y axis) velocity by half to cut our jump short
            rigidbody.AddForce(Vector2.down * rigidbody.velocity.y * 0.5f, ForceMode2D.Impulse);
        }
    }

    // Our character should be able to move horizontally both on the ground and in the air
    public void MoveHorizontal()
    {
        // We are trying to move (based on player input)
        if (Mathf.Abs(movementInput.x) > 0.01f)
        {
            // Use horizontal movement input to detemine which way to go go
            // (1 = right, 0 = nothing, -1 = left)
            Vector2 dir = new Vector2(movementInput.x, 0f);
            rigidbody.AddForce(dir * accelerationRate, ForceMode2D.Force);
        }
        // If we're not trying to move, but we're on the ground and are still in motion
        else if (isGrounded && Mathf.Abs(rigidbody.velocity.x) > 0.1f)
        {
            // Get opposite direction of horizontal velocity
            Vector2 dir = new Vector2(Mathf.Sign(rigidbody.velocity.x) * -1f, 0f);
            rigidbody.AddForce(dir * decelerationRate, ForceMode2D.Force);
        }
    }

    // At the same time, we need a way to limit our character's velocity, or we'll continue speeding up forver
    public void LimitHorizontalVelocity()
    {
        // We only want to counteract any excess speed, so calculate the difference between current and max velocity
        float excessSpeed = Mathf.Abs(rigidbody.velocity.x) - maxSpeed;

        // Are we over the speed limit?
        if (excessSpeed > 0f)
        {
            // Get opposite direction of horizontal velocity
            Vector2 dir = new Vector2(Mathf.Sign(rigidbody.velocity.x) * -1f, 0f);
            // Apply counteracting force in the opposite direction INSTANTLY as an impulse
            rigidbody.AddForce(dir * excessSpeed, ForceMode2D.Impulse);
        }
    }

    // Finally, since we want to jump, we need to know if we're on the ground or not
    public void CheckIsGrounded()
    {
        // Use a boxcast to check a rectangular area under the character's collider for objects in the Environment layer
        RaycastHit2D boxCastHit = Physics2D.BoxCast(boxCollider2D.bounds.center,  // The Box's origin
                                            boxCollider2D.bounds.size,      // The Box's size
                                            0f,                             // The Box's rotation
                                            Vector2.down,                   // The Ray's direction
                                            0.1f,                           // The Ray's length
                                            environmentLayerMask);  // Layers our box is allowed to collide with

        // We're on the ground if our BoxCast hit a collider
        isGrounded = (boxCastHit.collider != null);

        // Tell the animator our grounded state
        animator.SetBool("IsGrounded", isGrounded);
    }

    #endregion

    public void Damage(int damageAmount)
    {
        Debug.Log($"The character took {damageAmount} damage!");

        // Notify the GameManager that the player lost
        GameManager.Instance.PlayerLost();
    }

    #endregion
}
