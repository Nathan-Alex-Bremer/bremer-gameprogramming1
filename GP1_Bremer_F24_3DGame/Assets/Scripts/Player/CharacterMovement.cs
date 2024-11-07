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

    // Coyote Time
    [SerializeField] private float coyoteTime = 0.2f; // The length of the grace period after leaving a ledge
    private Coroutine coyoteTimeCoroutine = null; // The coroutine that handles coyote time
    bool isInCoyoteTime = false; // Indicate if coyote time is ongoing or not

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

    private void FixedUpdate()
    {
        // Check if our character is on the ground
        CheckIsGrounded();

        // Move our character each physics step
        MoveCharacter();

        // Perform our speed limiting
        LimitVelocity();
    }

    private void Update()
    {
        // Camera can move at any time, so recalculate camera relative input every frame
        CalculateCameraRelativeInput();
        // Rotating our character visually (no physics) to face toward our movement
        RotateCharacter();

        // Set animator parameters
        // Set horizontal speed to the length of our movement vector
        animator.SetFloat("HorizontalSpeed", GetHorizontalRBVelocity().magnitude);
        // Set is falling boolean to whether our y velocity is negative
        animator.SetBool("IsFalling", rigidbody.velocity.y < 0f);
    }

    #region Custom Functions

    #region Input

    public override void SetMovementInput(Vector2 moveInput)
    {
        // Execute the functionality defined in the base class (BaseMovement)
        base.SetMovementInput(moveInput);

        // Reinterpreting our horizontal movement such that moving "up" or "down" instead moves us forward or backwards
        // This doesn't move us relative to the camera though
        // TODO: Improve this input handling and consider the camera!
        // movementDirection = new Vector3(movementInput.x, 0, movementInput.y);
        // TODO: How to take CalculateCameraRelativeInput and use it here
    }

    void CalculateCameraRelativeInput()
    {
        // If we're not trying to move, don't waste time on calculations
        if (movementInput == Vector2.zero)
        {
            movementDirection = Vector2.zero;
            return;
        }

        // Get the (XZ only) forward and right vectors of our camera (without any Y value or verticality)
        Vector3 cameraForward = cameraTransform.forward;
        cameraForward.y = 0f;
        cameraForward.Normalize();
        // cameraForward = cameraForward.normalized;


        Vector3 cameraRight = cameraTransform.right;

        // Scale the camera direction vectors by the magnitude of our input vectors and add them together
        movementDirection = (cameraForward * movementInput.y) + (cameraRight * movementInput.x);

        // If our direction has a length longer than one, normalize it to set its length to 1
        if (movementDirection.sqrMagnitude > 1f)
        {
            movementDirection.Normalize();
        }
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
        // If our current velocity is greater than our max velocity
        if (Mathf.Abs(rigidbody.velocity.y) > maxVerticalSpeed)
        {
            // Use a VelocityChange force to counteract our velocity to slow down to max allowed velocity
            Vector3 counteractDirection = Vector3.up * Mathf.Sign(rigidbody.velocity.y) * -1f;
            float counteractAmount = Mathf.Abs(rigidbody.velocity.y) - maxVerticalSpeed; // Calculate how much we're speeding by
            rigidbody.AddForce(counteractDirection * counteractAmount, ForceMode.VelocityChange);
        }

        // TODO: Pick up from here
    }

    // Launch out character upwards (should handle multiple jumps)
    public override void Jump()
    {
        // If we're ready to jump based on cooldown and either we're on the ground or we have more jumps available

        // Added coyote time condition
        if (readyToJump && ((isGrounded || isInCoyoteTime) || currentJump < maxJumps))
        {
            // Cancel coyote time
            if (isInCoyoteTime)
            {
                isInCoyoteTime = false;
                if (coyoteTimeCoroutine != null)
                {
                    StopCoroutine(coyoteTimeCoroutine);
                }
                coyoteTimeCoroutine = null;
            }

            // Increment jump tracking
            currentJump += 1;

            // Jump, accounting for any pre-existing vertical velocity (for consistent jump height)
            float adjustedJumpForce = jumpForce - rigidbody.velocity.y;
            rigidbody.AddForce(Vector3.up * adjustedJumpForce, ForceMode.VelocityChange);

            // Let the animator know we jumped
            animator.SetTrigger("Jump");

            // Start our jump cooldown coroutine
            readyToJump = false;

            StartCoroutine(JumpCooldownCoroutine());

        }
    }

    // Handle tracking the player's jump cooldown
    private IEnumerator JumpCooldownCoroutine()
    {
        // Wait for jumpCooldown seconds, then end our jump cooldown
        yield return new WaitForSeconds(jumpCooldown);
        readyToJump = true;
    }

    // Coyote time coroutine
    private IEnumerator CoyoteTimeCoroutine()
    {
        // Indicate that coyote time is currently in progress
        isInCoyoteTime = true;

        // Wait for coyoteTime amount of seconds
        yield return new WaitForSeconds(coyoteTime);

        // Expend a jump after coyoteTime expires when becoming airborne (walking off a ledge)
        currentJump = 1;

        // Coyote time has ended
        isInCoyoteTime = false;

        // This coroutine has ended, discard our reference
        coyoteTimeCoroutine = null;
    }


    // Allow for partial jumps
    public override void CancelJump()
    {
        // If we're still moving upwards
        if (rigidbody.velocity.y > 0f)
        {
            //Halve our vertical velocity
            rigidbody.AddForce(Vector3.down * (rigidbody.velocity.y * 0.5f), ForceMode.VelocityChange);
        }
    }

    
    // Tell the character to start sprinting
    public override void StartSprinting()
    {
        isSprinting = true;
        currentMaxSpeed = maxSprintSpeed;
    }

    // Tell the character to stop sprinting
    public override void StopSprinting()
    {
        isSprinting = false;
        currentMaxSpeed = maxWalkSpeed;
    }

    #endregion

    #region Ground Checking

    // Check if our character is on the ground
    private void CheckIsGrounded()
    {
        // Record the grounded status of the last frame
        wasGroundedLastFrame = isGrounded;

        // Calculate the center of the spheres at the botton and the top of the spheres for our capsule cast

        RaycastHit hit; // Used to store information about what we hit

        // Add radius to just the y axis of our position (this is how we find p1)
        Vector3 p1 = transform.position + (Vector3.up * capsuleCollider.radius);

        // Add our full height to the y axis of our position and then subtract radius (this is how we find p2, the center of the top sphere)
        Vector3 p2 = transform.position + Vector3.up * ((capsuleCollider.bounds.size.y) - capsuleCollider.radius);

        isGrounded = Physics.CapsuleCast(p1,                            // Center of our first (lower) circle
                                        p2,                             // Center of our second (higher) circle
                                        capsuleCollider.radius,         // Radius of capsule
                                        Vector3.down,                   // Direction of our ray
                                        out hit,                        // RaycastHit object that receives info about what we hit
                                        groundCheckDistance,            // Distance of our ray
                                        environmentLayerMask            // LayerMask to specify which layers our cast can hit
                                        );

        // Double-checking in the case we're overlapping the ground
        if (!isGrounded)
        {
            // Collider check identical to the bottom of our capsule to see if it's overlapping anything we consider to be the ground
            Collider[] colliders = Physics.OverlapSphere(p1, capsuleCollider.radius + groundCheckDistance, environmentLayerMask);

            // We're on the ground if there's at least one collider around the bottom of our capsule
            isGrounded = (colliders.Length > 0);
        }

        // Tell the animator if we're on the ground
        animator.SetBool("IsGrounded", isGrounded);

        // Ground state change checking
        if (!wasGroundedLastFrame && isGrounded)
        {
            // Reset our jump counter when we hit the ground
            currentJump = 0;
        }
        else if (wasGroundedLastFrame && !isGrounded) { // If we became airborne this frame
            if (currentJump == 0) // IF we became airborne but did not jump
            {
                // Start coyote time
                coyoteTimeCoroutine = StartCoroutine(CoyoteTimeCoroutine());
            }
        }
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

    // OnDrawGizmosSelected() to only activate when the object is selected

    private void OnDrawGizmos()
    {
        // Show our ground check
        // ? = ternary expression operator/shorthand if statement
        // value = (condition ? trueValue : falseValue);
        Gizmos.color = isGrounded ? Color.green : Color.red;

        //if (isGrounded )
        //{
        //    Gizmos.color = Color.green;
        //}
        //else
        //{
        //    Gizmos.color= Color.red;
        //}

        // Add radius to just the y axis of our position (this is how we find p1)
        Vector3 p1 = transform.position + (Vector3.up * (capsuleCollider.radius - groundCheckDistance));
        Gizmos.DrawWireSphere(p1, capsuleCollider.radius);
    }
}
