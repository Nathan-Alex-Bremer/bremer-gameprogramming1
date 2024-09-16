using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SimpleInput : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.dKey.isPressed) //Input type -> current input type -> button -> input to look for
        {
            Debug.Log("D key is pressed! Move object to the right!");
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame) //Input type -> current input type -> button -> input to look for
        {
            Debug.Log("Space key is pressed! Move object to the right!");
        }
    }
}
