using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkUntilObstacleAI : MonoBehaviour
{
    [SerializeField] private float accelSpeed = 1.0f;
    [SerializeField] private float walkDuration = 5.0f;
    [SerializeField] private float waitTime = 1.0f;

    [SerializeField] private LayerMask wallLayerMask;
    [SerializeField] private LayerMask environmentLayerMask;

    private Vector2 direction = Vector2.right;

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;
    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;

    private IEnumerator walkUntilObstacleCoroutine;

    #region Functions

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();

    }

    private void Start()
    {
        walkUntilObstacleCoroutine = WalkUntilObstacle();
        StartCoroutine(walkUntilObstacleCoroutine);
    }

    private IEnumerator WalkUntilObstacle()
    {
        while (true)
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

            // If the player is about to move into a wall or off a ledge
            if (CheckIsOnWall() || CheckIsOnLedge())
            {
                // Reverse the movement direction
                // TODO: Could do this more cleanly I think

                animator.SetBool("Moving", false);
                yield return new WaitForSeconds(waitTime);
                animator.SetBool("Moving", true);

                Vector2 newDirection = new Vector2((direction.x * -1), (direction.y * -1));
                direction = newDirection;
            }

            yield return new WaitForFixedUpdate();

        }
    }

    public bool CheckIsOnWall()
    {
        RaycastHit2D boxCastHit;

        if (direction == Vector2.right)
        {
            boxCastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size * 0.95f, 0, Vector2.right, 0.12f, wallLayerMask);
        }
        else
        {
            boxCastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size * 0.95f, 0, Vector2.left, 0.12f, wallLayerMask);
        }


        // Return true if a wall is found, false if not
        return (boxCastHit.collider != null);

    }

    public bool CheckIsOnLedge()
    {
        RaycastHit2D boxCastHit;

        if (direction == Vector2.right)
        {
            boxCastHit = Physics2D.BoxCast(new Vector2(boxCollider.bounds.max.x + 0.1f, boxCollider.bounds.min.y), boxCollider.bounds.size * 0.1f, 0, Vector2.down, 0.1f, environmentLayerMask);
        }
        else
        {
            boxCastHit = Physics2D.BoxCast(new Vector2(boxCollider.bounds.min.x - 0.1f, boxCollider.bounds.min.y), boxCollider.bounds.size * 0.1f, 0, Vector2.down, 0.1f, environmentLayerMask);
        }


        // Return true if a wall is found, false if not
        return (boxCastHit.collider == null);

    }

    #endregion
}
