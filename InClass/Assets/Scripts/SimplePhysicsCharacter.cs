using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimplePhysicsCharacter : MonoBehaviour
{

    // Unlike transform, which is a built-in reference to a component, we need to find references to other components
    [SerializeField] private Rigidbody2D rb; // Reference to RigidBody2D component
    [SerializeField] private float accelSpeed = 10.0f; // 10m/s^2, since one unit is by default 1 meter

    private void Awake()
    {
        // Great place for object initialization
        rb = GetComponent<Rigidbody2D>(); // How to get a reference to the object's RigidBody2D dynamically
        // rb = gameObject.GetComponent<Rigidbody2D>(); // Alternate - gameObject is a reference to this object
    }

    // Start is called before the first frame update
    void Start()
    {
        if (rb != null) // Always add safety checks
        {
            // Instant force to the right when the game starts
            Vector2 force = new Vector2(40f, 0f);
            rb.AddForce(force, ForceMode2D.Impulse);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // FixedUpdate for physics
    private void FixedUpdate()
    {
        if (rb != null) // Always add safety checks
        {
            // Constantly accelerate to the left
            // Force = mass * acceleration
            // We also need to normalize for time though rather than applying once per fixed update, hence multiplying by Time.fixedDeltaTime
            // We don't actually NEED the deltaTime here but whatever
            Vector2 forceOverTime = new Vector2(-1f * accelSpeed * Time.fixedDeltaTime, 0f);
            rb.AddForce(forceOverTime, ForceMode2D.Force); // Multiplies in the mass for us
        }
    }
}
