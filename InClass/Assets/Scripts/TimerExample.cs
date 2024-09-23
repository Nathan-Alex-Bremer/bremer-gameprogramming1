using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TimerExample : MonoBehaviour
{
    // How many times are we going to count down?
    [SerializeField] private int numTimers = 3;

    // How long should each timer count down for?
    [SerializeField] private float timeDuration = 5f;

    // How long do we wait between each timer?
    [SerializeField] private float intervalDuration = 2f;

    // Keep a reference to the executing coroutine
    private IEnumerator myTimer;

    private void Start()
    {
        // Sets up the coroutine by creating an instance of our coroutine and then starting it, letting it run
        myTimer = TimerCoroutine(timeDuration);
        StartCoroutine(myTimer); // Starts the coroutine
    }

    private void Update()
    {
        if (Keyboard.current.bKey.wasPressedThisFrame) {
            if (myTimer != null) {

                Debug.Log("Do something!");
            }
        
        }

    }

    private IEnumerator TimerCoroutine(float countdownTime)
    {
        // For each of our timers
        for (int i = 0; i < numTimers; i++)
        {
            Debug.Log($"Starting timer {i}!");

            // Create a variable to store the count of the timer
            float count = 0f;

            while (count <= countdownTime)
            {
                Debug.Log($"{count} second have passed!");
                count += Time.deltaTime;

                // We are "yielding" (or giving up) control over the execution of this function
                // Pause here so we can resume execution later!
                yield return null; // yield return null pauses for one frame, then continues the following frame
            }

            Debug.Log($"Timer {i} completed!");
            // When a timer completes, wait intervalDuration seconds before starting the next one
            yield return new WaitForSeconds(intervalDuration);
        }

        Debug.Log("All timers completed!");

        // We don't need a reference to this coroutine anymore, since it's finished
        myTimer = null; 
    }
}
