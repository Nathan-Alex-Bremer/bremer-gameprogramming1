using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class CharacterMovement : BaseMovement
{
    #region Variables
    [Space(20)]

    [Header("Player - Ground Movement")]
    [SerializeField] private float accelerationRate = 60f; // The rate at which this character accelerates in m/s
    [SerializeField] private float decelerationRate = 60f; // The rate at which this character decelerates in m/s
    [SerializeField] private float maxWalkSpeed = 4f; // Max horizontal character walking speed in m/s
    [SerializeField] private float maxSprintSpeed = 7f; // Max horizontal character sprinting speed in m/s
    [SerializeField] private float maxVerticalSpeed = 25f; // Max vertical character  speed in m/s
    private bool isSprinting = true; // Indicates whether the character is sprinting

    [Header("Player - Air Movement")]
    [SerializeField] private int maxJumps = 2; // Maximum number of jumps the player can make before grounding
    private int currentJump = 0; // The number of times you've jumped since leaving the ground
    [SerializeField] private float jumpCooldown = 0.25f; // Minimum amount of time that must elapse between jumps
    [SerializeField] private float airControlMultiplier = 0.4f; // The multiplier used to affect the amount of control you have in the air (1 being full control, 0 being none)
    private bool readyToJump = true; // Boolean flag indicating if our jump cooldown is over

    [Header("Player - Rotation")]
    [SerializeField] private float groundRotationRate = 10f; // The rate at which the player rotates when grounded 
    [SerializeField] private float airRotationRate = 3f; // The rate at which the player rotates when airborne
                                                         // 
    [Header("Player - Ground Checking")]
    [SerializeField] private float groundCheckDistance = 0.1f; // How far below the player will we check for ground
    [SerializeField] private LayerMask environmentLayerMask; // Which layers are considered to be the environment (what layers can we stand on)
    private bool wasGroundedLastFrame = false; // Denotes whether we were on the ground last frame
    private bool isGrounded = false; // Denotes whether you're on the ground or not

    [Header("Camera")]
    [SerializeField] private Transform cameraTransform; // The transform component of our character's camera


    #endregion


    #region Custom Functions

    #region Input

    public override void SetMovementInput(Vector2 moveInput)
    {
        // Execute the functionality defined in the base class (BaseMovement)
        base.SetMovementInput(moveInput);

        // Reinterpreting our horizontal movement such that moving "up" or "down" instead moves us forward or backwards
        // This doesn't move us relative to the camera though
        // TODO: Improve this input handling and consider the camera!
        movementDirection = new Vector3(movementInput.x, 0, movementInput.y);
    }

    #endregion

    #region Movement

    // Apply forces to accelerate or decelerate the character
    protected override void MoveCharacter()
    {
        // If we're trying to move
        if (movementDirection != Vector3.zero)
        {
            // If we're on the ground
            if (isGrounded)
            {
                // Move according to accelerationRate
                rigidbody.AddForce(movementDirection * accelerationRate, ForceMode.Acceleration);
            }
            else // If we're in the air
            {
                // Move according to accelerationRate and airControlMultiplier
                rigidbody.AddForce(movementDirection * (accelerationRate * airControlMultiplier), ForceMode.Acceleration);
            }
        }
        else if (isGrounded) // If we're not trying to move, and we're on the ground
        {
            
            // Use an opposing acceleration force to slow down gradually
            Vector3 currentVelocity = GetHorizontalRBVelocity();

            // If we're still moving
            if (currentVelocity.magnitude > 0.5f)
            {
                // Use an opposing acceleration force to slow down gradually
                Vector3 counteractDirection = currentVelocity.normalized * -1f;
                rigidbody.AddForce(counteractDirection * decelerationRate, ForceMode.Acceleration);
            }

        }
    }
    
    // Rotate the character model to face the direction of movement
    protected override void RotateCharacter()
    {
        // Just rotating the model is easier to code and simplifies some collision checking but it's not the only way to do it

        // If we're trying to move
        if (movementDirection != Vector3.zero)
        {
            // If we're on the ground
            if (isGrounded)
            {
                // Slerp is like Lerp except spherical
                // Slowly rotate the model's forward vector to equal the movement vector's normalized direction
                characterModel.forward = Vector3.Slerp(characterModel.forward, movementDirection.normalized, groundRotationRate * Time.deltaTime);
            }
            else // If we're airborne
            {
                characterModel.forward = Vector3.Slerp(characterModel.forward, movementDirection.normalized, airRotationRate * Time.deltaTime);
            }
        }
        
        
    }

    // Limit our horizontal and vertical velocity
    private void LimitVelocity()
    {
        // Limit horizontal velocity
        // If our current velocity is greater than our max velocity
        Vector3 currentVelocity = GetHorizontalRBVelocity();
        if (currentVelocity.magnitude > currentMaxSpeed)
        {
            // Use a VelocityChange force to counteract our velocity to slow down to max allowed velocity
            Vector3 counteractDirection = currentVelocity.normalized * -1f;
            float counteractAmount = currentVelocity.magnitude - currentMaxSpeed; // Calculate how much we're speeding by
            rigidbody.AddForce(counteractDirection * counteractAmount, ForceMode.VelocityChange);
        }

        // Limit vertical velocity

        // TODO: Pick up from here
    }

    // Launch out character upwards (should handle multiple jumps)
    public override void Jump()
    {
        
    }

    // Allow for partial jumps
    public override void CancelJump()
    {
        
    }

    // Handle tracking the player's jump cooldown
    private IEnumerator JumpCooldownCoroutine()
    {
        yield return null;
    }

    // Tell the character to start sprinting
    public override void StartSprinting()
    {
        isSprinting = true;
    }

    // Tell the character to stop sprinting
    public override void StopSprinting()
    {
        isSprinting = false;
    }

    #endregion

    #region Ground Checking

    // Check if our character is on the ground
    private void CheckIsGrounded()
    {

    }

    #endregion

    #region Helper Functions

    // Get XZ components of our rigidbody's velocity
    private Vector3 GetHorizontalRBVelocity()
    {
        return new Vector3(rigidbody.velocity.x, 0f, rigidbody.velocity.z);
    }
    #endregion

    #endregion
}
