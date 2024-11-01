using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Generic blackboard that represents all info that may be needed by our FSM

[System.Serializable] // Tells Unity we can show these in the editor
public class Blackboard
{
    // StateController that owns this blackboard
    public StateController owningController;

    // Timer value that indicates how long the FSM has been in the current state
    public float stateTimeElapsed = 0f;

    #region State Time Tracking

    // Since we don't reference MonoBehaviour, we need a way for the state controller to update our time

    // Increment state timer
    public void IncrementStateTime(float passedTime)
    {
        stateTimeElapsed += passedTime;
    }

    // Reset state timer when we enter a new state
    public void ResetStateTime()
    {
        stateTimeElapsed = 0f;
    }

    // Ask if we've been in a state for a certain amount of time
    public bool CheckIfStateTimeElapsed(float duration)
    {
        return stateTimeElapsed >= duration;
    }
    #endregion
}
