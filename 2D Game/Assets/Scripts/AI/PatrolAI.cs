using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatrolAI : MonoBehaviour
{
    [SerializeField] private float accelSpeed = 1.0f;
    [SerializeField] private float walkDuration = 5.0f;
    [SerializeField] private float waitTime = 1.0f;
    [SerializeField] private LayerMask wallLayerMask;
    [SerializeField] private bool ignoreWalls = false;
 
    [SerializeField] private Vector2 direction = Vector2.right;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;

    private IEnumerator patrolCoroutine;

    #region Functions

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();

    }

    private void Start()
    {
        // Ensure that direction never has a length above 1
        direction.Normalize();

        patrolCoroutine = Patrol(walkDuration, waitTime);
        StartCoroutine(patrolCoroutine);
    }

    private IEnumerator Patrol(float walkDuration, float waitTime)
    {
        float walkTimeLeft = walkDuration;
        while (true)
        {
            

            // Only try to move the player if they're not next to a wall (unless we're ignoring them)
            if (ignoreWalls || !CheckIsOnWall())
            {
                // Picking a new position a bit ahead of the current position
                // TODO: Looks messy, could be made less messy
                Vector2 newPosition = new Vector2(transform.position.x + (direction.x * accelSpeed * Time.deltaTime), transform.position.y + (direction.y * accelSpeed * Time.deltaTime));

                // Flipping sprite if necessary
                if (newPosition.x < transform.position.x && spriteRenderer.flipX == false)
                {
                    spriteRenderer.flipX = true;
                }
                else if (newPosition.x > transform.position.x && spriteRenderer.flipX == true)
                {
                    spriteRenderer.flipX = false;
                }

                // Updating position
                rb.MovePosition(newPosition);
            }


            walkTimeLeft -= Time.deltaTime;

            if (walkTimeLeft <= 0)
            {
                // Reverse the movement direction
                // TODO: Could do this more cleanly I think
                Vector2 newDirection = new Vector2((direction.x * -1), (direction.y * -1));
                direction = newDirection;

                walkTimeLeft = walkDuration;

                yield return new WaitForSeconds(waitTime);
            }
            else
            {
                yield return new WaitForFixedUpdate();
            }

        }
    }

    public bool CheckIsOnWall()
    {
        RaycastHit2D boxCastHit;

        if (direction == Vector2.right)
        {
            boxCastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.right, 0.1f, wallLayerMask);
        }
        else
        {
            boxCastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.left, 0.1f, wallLayerMask);
        }


        // Return true if a wall is found, false if not
        return (boxCastHit.collider != null);

    }

    #endregion
}
