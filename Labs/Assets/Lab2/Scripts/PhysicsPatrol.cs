using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhysicsPatrol : MonoBehaviour
{
    [SerializeField] private List<Vector2> targets = new List<Vector2>();
    [SerializeField] private float accelSpeed = 1.0f;
    private Vector2 current_target = new Vector2(0.0f, 0.0f);
    private int target_num = 0;
    private Rigidbody2D rb;
    private Vector2 velocity;

    // Awake is called before anything else

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    // Start is called before the first frame update
    void Start()
    {
        Vector2 new_position = new Vector2(0.0f, 0.0f); // Somehow this works fine

        if (targets.Count > 0 )
        {
            new_position = targets[0];
            transform.position = new_position;

        }

        if (targets.Count > 1)
        {
            current_target = targets[1];
            target_num = 1;
            velocity = new Vector2((targets[1].x - targets[0].x), (targets[1].y - targets[0].y));
        }

        Debug.Log("The initial position is: " + rb.position);
        Debug.Log("The initial target is: " + current_target);
        Debug.Log("Target count is: " + targets.Count);


    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (rb != null)
        {
            rb.MovePosition(rb.position + (velocity * accelSpeed * Time.fixedDeltaTime));
        }

        if ((Mathf.Abs(rb.position.x - current_target.x) < 0.1) && (Mathf.Abs(rb.position.y - current_target.y) < 0.1))
        {
            Vector2 prev_target = current_target;
            if (target_num == targets.Count - 1)
            {
                current_target = targets[0];
                target_num = 0;
                Debug.Log("The new target is: " + current_target);
            }
            else
            {
                target_num++;
                current_target = targets[target_num];
                Debug.Log("The new target is: " + current_target);
            }

            velocity = new Vector2((current_target.x - prev_target.x), (current_target.y - prev_target.y));
            Debug.Log("The new velocity is: " + velocity);
        }

    }
}
