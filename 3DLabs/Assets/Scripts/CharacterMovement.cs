using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterMovement : BaseMovement
{
    #region Variables

    [Space(20)]

    [Header("Player - Ground Movement")]
    [SerializeField] private float accelerationRate = 60f;
    [SerializeField] private float decelerationRate = 60f;
    [SerializeField] private float maxWalkSpeed = 4f;
    [SerializeField] private float maxSprintSpeed = 7f;
    [SerializeField] private float maxVerticalSpeed = 25f;
    private bool isSprinting = true;

    [Header("Player - Air Movement")]
    [SerializeField] private int maxJumps = 2;
    private int currentJump = 0;
    [SerializeField] private float jumpCooldown = 0.25f;
    [SerializeField] private float airControlMultiplier = 0.4f;
    private bool readyToJump = true;

    [Header("Player - Rotation")]
    [SerializeField] private float groundRotationRate = 10f;
    [SerializeField] private float airRotationRate = 3f;

    [Header("Player - Ground Checking")]
    [SerializeField] private float groundCheckDistance = 0.1f;
    [SerializeField] private LayerMask environmentLayerMask;
    private bool wasGroundedLastFrame = false;
    private bool isGrounded = false;

    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;

    #endregion

    #region Unity Functions

    private void FixedUpdate()
    {
        CheckIsGrounded();

        MoveCharacter();

        LimitVelocity();
    }

    private void Update()
    {
        CalculateCameraRelativeInput();

        RotateCharacter();

        animator.SetFloat("HorizontalSpeed", GetHorizontalRBVelocity().magnitude);
        animator.SetBool("IsFalling", rigidbody.velocity.y < 0);
    }

    #endregion

    #region Custom Functions

    #region Input

    public override void SetMovementInput(Vector2 moveInput)
    {
        base.SetMovementInput(moveInput);
    }

    void CalculateCameraRelativeInput()
    {
        if (movementInput == Vector2.zero)
        {
            // Don't bother calculating
            movementDirection = Vector2.zero;
            return;
        }

        Vector3 cameraForward = cameraTransform.forward;
        cameraForward.y = 0f;
        cameraForward.Normalize();

        Vector3 cameraRight = cameraTransform.right;

        movementDirection = (cameraForward * movementInput.y) + (cameraRight * movementInput.x);

        if (movementDirection.sqrMagnitude > 1f)
        {
            movementDirection.Normalize();
        }
    }

    #endregion

    #region Movement

    protected override void MoveCharacter()
    {
        if (movementDirection != Vector3.zero)
        {
            if (isGrounded)
            {
                rigidbody.AddForce(movementDirection * accelerationRate, ForceMode.Acceleration);
            }
            else
            {
                rigidbody.AddForce(movementDirection * (accelerationRate * airControlMultiplier), ForceMode.Acceleration);
            }
        }
        else if (isGrounded) 
        {
            Vector3 currentVelocity = GetHorizontalRBVelocity();

            if (currentVelocity.magnitude > 0.5f)
            {
                Vector3 counteractDirection = currentVelocity.normalized * -1f;
                rigidbody.AddForce(counteractDirection * decelerationRate, ForceMode.Acceleration);
            }

        }
    }

    protected override void RotateCharacter()
    {
        if (movementDirection != Vector3.zero)
        {
            if (!isGrounded)
            {
                characterModel.forward = Vector3.Slerp(characterModel.forward, movementDirection.normalized, groundRotationRate * Time.deltaTime);
            }
            else
            {
                characterModel.forward = Vector3.Slerp(characterModel.forward, movementDirection.normalized, airRotationRate * Time.deltaTime);
            }
        }
    }

    private void LimitVelocity()
    {
        Vector3 currentVelocity = GetHorizontalRBVelocity();
        if (currentVelocity.magnitude > currentMaxSpeed)
        {
            Vector3 counteractDirection = currentVelocity.normalized * -1f;
            float counteractAmount = currentVelocity.magnitude - currentMaxSpeed;
            rigidbody.AddForce(counteractDirection * counteractAmount, ForceMode.VelocityChange);
        }

        if (Mathf.Abs(rigidbody.velocity.y) > maxVerticalSpeed)
        {
            Vector3 counteractDirection = Vector3.up * Mathf.Sign(rigidbody.velocity.y) * -1f;
            float counteractAmount = Mathf.Abs(rigidbody.velocity.y) - maxVerticalSpeed;
            rigidbody.AddForce(counteractDirection * counteractAmount, ForceMode.VelocityChange);
        }
    }

    public override void Jump()
    {
        if (readyToJump && (isGrounded || currentJump < maxJumps))
        {
            currentJump += 1;

            float adjustedJumpForce = jumpForce - rigidbody.velocity.y;
            rigidbody.AddForce(Vector3.up * adjustedJumpForce, ForceMode.VelocityChange);

            animator.SetTrigger("Jump");

            readyToJump = false;
            StartCoroutine(JumpCooldownCoroutine());
        }
    }

    private IEnumerator JumpCooldownCoroutine()
    {
        // Wait for jumpCooldown seconds, then end our jump cooldown
        yield return new WaitForSeconds(jumpCooldown);
        readyToJump = true;
    }

    public override void CancelJump()
    {
        if (rigidbody.velocity.y > 0f)
        {
            rigidbody.AddForce(Vector3.down * (rigidbody.velocity.y * 0.5f), ForceMode.VelocityChange);
        }
    }

    public override void StartSprinting()
    {
        isSprinting = true;
        currentMaxSpeed = maxSprintSpeed;
    }

    public override void StopSprinting()
    {
        isSprinting = false;
        currentMaxSpeed = maxWalkSpeed;
    }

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
        else if (wasGroundedLastFrame && !isGrounded)
        { // If we became airborne this frame
            if (currentJump == 0) // IF we became airborne but did not jump
            {
                currentJump = 1; // Expend a jump when becoming airborne by walking off a ledge
            }
        }
    }

    #endregion

    #region Helper Functions

    private Vector3 GetHorizontalRBVelocity()
    {
        return new Vector3(rigidbody.velocity.x, 0f, rigidbody.velocity.z);
    }

    #endregion

    #endregion

}
