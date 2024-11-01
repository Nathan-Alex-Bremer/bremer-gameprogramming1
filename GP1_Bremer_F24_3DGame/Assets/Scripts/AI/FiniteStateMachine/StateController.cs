using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;

// The object in our scene that tells a Scene when to do things
// This is our "context" that executes the functionality of our FSM in the scene
public class StateController : MonoBehaviour
{
    [Header("State Control")]
    public State currentState; // The current single state the FSM is in

    [Header("Blackboard Variables")]
    public Blackboard blackboard; // The information available to our FSM

    private void Awake()
    {
        // Initialize our context when the controller has started
        InitializeStateController();
    }

    private void Update()
    {
        // Update the blackboard's timers
        blackboard.IncrementStateTime(Time.deltaTime);

        // Update the current state (can result in a transition)
        currentState.UpdateState(blackboard);
    }

    public virtual void InitializeStateController()
    {
        // Perform any initialization for our context
    }

    // Called by the State when a transition condition is met
    public bool TransitionToState(State nextState)
    {
        // Only transition to a valid state
        if (nextState != null)
        {
            // Let the current state know we're about to exit
            currentState.ExitState(blackboard);

            // Reset the blackboard's time in current state
            blackboard.ResetStateTime();

            // Transition to the new state
            Debug.Log("Transitioning to state: " + nextState);
            currentState = nextState;

            // Let the new state know that we've entered it
            currentState.EnterState(blackboard);

            // Transition was successful
            return true;
        }

        // Transition was unsuccessful if we tried to transition to a null state
        return false;
    }

    private void OnDrawGizmos()
    {
#if UNITY_EDITOR
        // Draw debug text in the scene to show what state our StateController is in
        GUIStyle handlesStyle = new GUIStyle();
        handlesStyle.normal.textColor = Color.red;
        handlesStyle.fontSize = 24;
        UnityEditor.Handles.Label(transform.position, currentState.name, handlesStyle);
#endif
    }
}
