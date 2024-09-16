using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;

public class SimplyPlayerInput : MonoBehaviour
{

    [SerializeField] private float speed = 1.0f;
    private int counter = 0;

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.aKey.IsPressed()) {
            Debug.Log("A key pressed, moving left!");
            float newX = transform.position.x - (speed * Time.deltaTime);
            Vector3 newPosition = new Vector3(newX, transform.position.y, transform.position.z);
            transform.position = newPosition;
        }
        if (Keyboard.current.dKey.IsPressed())
        {
            Debug.Log("D key pressed, moving right!");
            float newX = transform.position.x + (speed * Time.deltaTime);
            Vector3 newPosition = new Vector3(newX, transform.position.y, transform.position.z);
            transform.position = newPosition;
        }

        if (Keyboard.current.wKey.IsPressed())
        {
            Debug.Log("W key pressed, moving up!");
            float newY = transform.position.y + (speed * Time.deltaTime);
            Vector3 newPosition = new Vector3(transform.position.x, newY, transform.position.z);
            transform.position = newPosition;
        }
        if (Keyboard.current.sKey.IsPressed())
        {
            Debug.Log("S key pressed, moving down!");
            float newY = transform.position.y - (speed * Time.deltaTime);
            Vector3 newPosition = new Vector3(transform.position.x, newY, transform.position.z);
            transform.position = newPosition;
        }

        // Counter
        counter += 1;
        Debug.Log("Stop bugging me " + counter);

    }
}
