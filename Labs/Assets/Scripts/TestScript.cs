using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// This is a test script written in-class on day 1, which I'm using as reference!
public class TestScript : MonoBehaviour
{

    [SerializeField] private float speed = 0.01f; // Forces Unity to create a field for this value in the editor

    private void Awake()
    {
        Debug.Log("This is the Awake function!");
    }
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("This is the Start function!");
        Vector3 newPosition = new Vector3(-5f, -1f, 0f);
        transform.position = newPosition;
    }

    // Update is called once per frame
    void Update()
    {

        // Find our new X position
        float newXPos = transform.position.x + (speed * Time.deltaTime);

        // Make a vector that represents the whole new position
        Vector3 newPosition = new Vector3(newXPos, transform.position.y, transform.position.z);

        // Tell the transform component to use newPosition as the current position
        transform.position = newPosition;

        // Debug.Log("The new x value is: " + newXPos);
        Debug.Log($"The new x value is: {newXPos}");
    }
}
