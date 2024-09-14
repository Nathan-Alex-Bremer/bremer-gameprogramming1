using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Patrol : MonoBehaviour
{

    // Variables
    [SerializeField] private float speed = 1.0f;
    [SerializeField] List<Vector3> targets;
    // [SerializeField] private Vector3 target_one = new Vector3(0.0f, 0.0f, 0.0f);
    // [SerializeField] private Vector3 target_two = new Vector3(10.0f, 10.0f, 0.0f);
    private Vector3 current_target = new Vector3(0.0f, 0.0f, 0.0f); // since I can't create a Vector3 with no initial values?
    private int target_num = 0;

    // Start is called before the first frame update
    void Start()
    {
        // Initializing value to location of target one
        Vector3 new_position = new Vector3(0.0f, 0.0f, 0.0f);
        if (targets.Count != 0)
        {
            new_position = targets[0];
            transform.position = new_position;
            Debug.Log("The initial position is: " + transform.position);
        }

        // Initializing target to target two
        if (targets.Count > 1)
        {
            current_target = targets[1];
            Debug.Log("The initial target is: " + current_target);
        }
        else // Just here as a failsafe
        {
            current_target = transform.position;
        }
        
        
        Debug.Log("The initial rotation is: " + transform.rotation);
    }

    // Update is called once per frame
    void Update()
    {
        // Patrol between two targets

        float step = speed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, current_target, step);
        Debug.Log("The new position is: " + transform.position);

        if (transform.position == current_target)
        {
            // Keeping track of which point in the array we're on currently
            if (target_num == (targets.Count - 1))
            {
                current_target = targets[0];
                target_num = 0;
            } else
            {
                target_num += 1;
                current_target = targets[target_num]; 
            }

            Debug.Log("Destination reached, target position has switched to " + current_target);
        }



        // Move in one direction
        /*
        float newX = transform.position.x + (speed);

        Vector3 new_position = new Vector3(newX, transform.position.y, transform.position.z);

        transform.position = new_position;

        Debug.Log("The new position is: " + transform.position);
        */
    }
}
