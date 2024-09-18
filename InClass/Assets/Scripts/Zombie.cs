using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zombie : MonoBehaviour
{
    // Reference to the Zombie's Animator component
    [SerializeField] private Animator animator;

    private float timer = 0f; // Count to 5 seconds

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // Count up our timer every frame
        timer += Time.deltaTime; // Getting the time that's passed since last update, and adding it to our timer

        if (timer > 5f)
        {
            // Invert the value of isMoving ("!" for "not")
            bool oppositeMoveValue = !animator.GetBool("isMoving");
            animator.SetBool("isMoving", oppositeMoveValue);

            // Reset timer
            timer = 0f;
        }
    }
}
