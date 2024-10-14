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
    #region Variables

    [SerializeField] private float maxHorizontalSpeed = 9f;
    [SerializeField] private float accelerationRate = 9f;
    [SerializeField] private float decelerationRate = 9f;
    [SerializeField] private float slipperyDecelerationRate = 2f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float wallJumpForce = 10f;
    [SerializeField] private float maxVerticalSpeed = 20f;

    private bool isGrounded = false;
    private bool wasGroundedLastFrame = false;
    private bool isOnSlippery = false;

    // Controls jump buffering leniency
    [SerializeField] private float jumpBufferTime = 0.25f;
    [SerializeField] private float jumpCooldownTime = 0.25f;
    private bool tryingToJump = false;

    // Controls coyote time leniency
    [SerializeField] private float coyoteTime = 0.25f;
    private float coyoteTimeLeft;

    // Controls walljump coyote time leniency
    [SerializeField] private float wallCoyoteTime = 0.25f;
    private float wallCoyoteTimeLeft;

    private bool facingRight = true;
    private bool isOnWall = false;
    private bool wasOnWallLastFrame = false;
    private bool hasWallJumped = false;

    private bool isRunning = false;
    private bool wasRunningLastFrame = false;

    [Tooltip("The layer(s) that the game considers to be part of the environment for the purposes of ground detection")]
    [SerializeField] private LayerMask environmentLayerMask;
    [SerializeField] private LayerMask wallLayerMask;
    [SerializeField] private LayerMask slipperyLayerMask;

    private Vector2 movementInput;

    // Component references

    private Rigidbody2D rigidbody;
    private BoxCollider2D boxCollider2D;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    [SerializeField] private AudioSource singleAudioSource;
    [SerializeField] private AudioSource loopAudioSource;

    [SerializeField] private AudioClip runClip;
    [SerializeField] private AudioClip landClip;
    #endregion

    #region Unity Functions
    void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        boxCollider2D = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        coyoteTimeLeft = coyoteTime;
        wallCoyoteTimeLeft = 0;
    }

    private void FixedUpdate()
    {
        CheckIsGrounded();
        CheckIsOnWall();
        CheckIsOnSlippery();

        MoveHorizontal();
        LimitHorizontalVeclocity();

        LimitVerticalVelocity();


    }

    // Update is called once per frame
    void Update()
    {
        if (movementInput.x > 0f)
        {
            spriteRenderer.flipX = false;
            facingRight = true;
        }
        else if (movementInput.x < 0f)
        {
            spriteRenderer.flipX = true;
            facingRight = false;
        }

        animator.SetBool("IsMoving", (movementInput.x != 0f));
        animator.SetFloat("Speed", Mathf.Abs(rigidbody.velocity.x));
        animator.SetBool("IsFalling", (rigidbody.velocity.y < -0.01f));

        JumpAction();
        WallJumpAction();
    }
    #endregion

    #region Custom Functions

    public void SetMovementInput(Vector2 moveInput)
    {
        movementInput = moveInput;
    }

    //public void Jump()
    //{
    //    if (isGrounded)
    //    {
    //        rigidbody.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

    //        animator.SetTrigger("Jump");

    //    }
    //}

    public void Jump()
    {
        tryingToJump = true;
        StartCoroutine(JumpBufferCoroutine());
    }

    private IEnumerator JumpBufferCoroutine()
    {
        yield return new WaitForSeconds(jumpBufferTime);
        tryingToJump = false;

    }

    private void JumpAction()
    {
        
        // If we've given a jump input recently and we're either grounded or in coyote time
        if (tryingToJump && (isGrounded || coyoteTimeLeft > 0f))
        {
            float adjustedJumpForce = jumpForce - rigidbody.velocity.y;
            rigidbody.AddForce(Vector3.up * adjustedJumpForce, ForceMode2D.Impulse);
            animator.SetTrigger("Jump");

            // Turn off jump buffer and coyote time, we've already jumped
            tryingToJump = false;
            coyoteTimeLeft = 0f;

            // Put the player into a jump cooldown, mostly to prevent stupid coyote time stuff
            // jumpCooldown = true;
            // StartCoroutine(JumpCooldownCoroutine());

        }
        
    }



    //public void WallJump()
    //{
    //    if (!isGrounded && isOnWall && !hasWallJumped)
    //    {
    //        Vector2 wallJumpVector;

    //        if (facingRight)
    //        {
    //            wallJumpVector = new Vector2((wallJumpForce * -1), jumpForce);
    //        }
    //        else
    //        {
    //            wallJumpVector = new Vector2(wallJumpForce, jumpForce);
    //        }
    //        rigidbody.AddForce(wallJumpVector, ForceMode2D.Impulse);

    //        animator.SetTrigger("Jump");

    //        // If the player is wall-jumping, set the variable hasWallJumped so they can't do it again
    //        if (!isGrounded && isOnWall)
    //        {
    //            hasWallJumped = true;
    //        }

    //    }
    //}

    public void WallJumpAction()
    {
        if (tryingToJump && !isGrounded && (isOnWall || wallCoyoteTimeLeft > 0f) && !hasWallJumped)
        {
            Vector2 wallJumpVector;

            if (facingRight)
            {
                wallJumpVector = new Vector2((wallJumpForce * -1), jumpForce);
            }
            else
            {
                wallJumpVector = new Vector2(wallJumpForce, jumpForce);
            }
            rigidbody.AddForce(wallJumpVector, ForceMode2D.Impulse);

            animator.SetTrigger("Jump");

            hasWallJumped = true;
            wallCoyoteTimeLeft = 0f;

            // jumpCooldown = true;
            // StartCoroutine(JumpCooldownCoroutine());
        }
    }




    public void CancelJump()
    {
        if (rigidbody.velocity.y > 0f)
        {
            rigidbody.AddForce(Vector2.down * rigidbody.velocity.y * 0.5f, ForceMode2D.Impulse);
        }
    }

    public void LimitVerticalVelocity()
    {
        float excessSpeed = Mathf.Abs(rigidbody.velocity.y) - maxVerticalSpeed;

        if (excessSpeed > 0f)
        {
            Vector2 dir = new Vector2(0f, Mathf.Sign(rigidbody.velocity.y) * -1f);
            rigidbody.AddForce(dir * excessSpeed, ForceMode2D.Impulse);
        }
    }

    public void MoveHorizontal()
    {
        wasRunningLastFrame = isRunning;

        if (Mathf.Abs(movementInput.x) > 0.01)
        {
            Vector2 dir = new Vector2(movementInput.x, 0f);
            rigidbody.AddForce(dir * accelerationRate, ForceMode2D.Force);

            if (isGrounded && !wasRunningLastFrame)
            {
                isRunning = true;
                loopAudioSource.clip = runClip;
                loopAudioSource.Play();
            }
        }

        else if (isGrounded && Mathf.Abs(rigidbody.velocity.x) > 0.1f)
        {
            Vector2 dir = new Vector2(Mathf.Sign(rigidbody.velocity.x) * -1f, 0f);

            if (isOnSlippery)
            {
                Debug.Log("MoveHorizontal: Is on slippery!");
                rigidbody.AddForce(dir * (slipperyDecelerationRate), ForceMode2D.Force);
            }
            else
            {
                rigidbody.AddForce(dir * decelerationRate, ForceMode2D.Force);
            }
            
        }

        // Ugly but should work?
        if (wasRunningLastFrame && (Mathf.Abs(movementInput.x) <= 0.01 || !isGrounded))
        {

            isRunning = false;
            loopAudioSource.Stop();
            
        }
    }

    public void LimitHorizontalVeclocity()
    {
        float excessSpeed = Mathf.Abs(rigidbody.velocity.x) - maxHorizontalSpeed;

        if (excessSpeed > 0f)
        {
            Vector2 dir = new Vector2(Mathf.Sign(rigidbody.velocity.x) * -1f, 0f);
            rigidbody.AddForce(dir * excessSpeed, ForceMode2D.Impulse);
        }
    }

    public void CheckIsGrounded()
    {
        

        wasGroundedLastFrame = isGrounded;

        RaycastHit2D boxCastHit = Physics2D.BoxCast(boxCollider2D.bounds.center, boxCollider2D.bounds.size, 0, Vector2.down, 0.1f, environmentLayerMask);

        isGrounded = (boxCastHit.collider != null);

        animator.SetBool("IsGrounded", isGrounded);

        // Setting things we need to reset on being grounded
        if (isGrounded)
        {
            if (!wasGroundedLastFrame)
            {
                coyoteTimeLeft = coyoteTime;
                singleAudioSource.clip = landClip;
                singleAudioSource.Play();
            }
            // Resetting the player's wall jump on landing
            if (hasWallJumped)
            {
                hasWallJumped = false;
            }

        }
        else
        {
            if (coyoteTimeLeft > 0f)
            {
                coyoteTimeLeft -= Time.deltaTime;
            }
        }
        
    }

    public void CheckIsOnWall()
    {

        wasOnWallLastFrame = isOnWall;

        RaycastHit2D boxCastHit;

        if (facingRight)
        {
            boxCastHit = Physics2D.BoxCast(boxCollider2D.bounds.center, boxCollider2D.bounds.size, 0, Vector2.right, 0.1f, wallLayerMask);
        }
        else
        {
            boxCastHit = Physics2D.BoxCast(boxCollider2D.bounds.center, boxCollider2D.bounds.size, 0, Vector2.left, 0.1f, wallLayerMask);
        }
        
        

        isOnWall = (boxCastHit.collider != null);


        animator.SetBool("IsOnWall", isOnWall);

        if (isOnWall)
        {
            // If the player just reached a wall and hasn't wall jumped yet, restore their wall coyote time
            if (!wasOnWallLastFrame && !hasWallJumped)
            {
                wallCoyoteTimeLeft = wallCoyoteTime;
            }
        }

        else
        {
            if (wallCoyoteTimeLeft > 0f)
            {
                wallCoyoteTimeLeft -= Time.deltaTime;
            }
        }
    }

    public void CheckIsOnSlippery()
    {
        Debug.Log("CheckIsOnSlippery: Is on slippery!");

        RaycastHit2D boxCastHit = Physics2D.BoxCast(boxCollider2D.bounds.center, boxCollider2D.bounds.size, 0, Vector2.down, 0.1f, slipperyLayerMask);

        isOnSlippery = (boxCastHit.collider != null);

    }

    public void SuddenlyDead()
    {
        animator.SetTrigger("Dead");
    }


    #endregion

}
