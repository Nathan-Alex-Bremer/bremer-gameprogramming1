using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Evaluates to true if we're been in our state for at least waitForTime seconds 

[CreateAssetMenu(menuName ="FSM/Conditions/WaitForTime", fileName = "C_WaitForTime")]
public class StateTimeCondition : Condition
{
    [SerializeField] private float waitForTime = 3f;

    public override bool Evaluate(Blackboard blackboard)
    {
        // Return true if we've been in this state for at least waitForTime seconds
        return blackboard.CheckIfStateTimeElapsed(waitForTime);
    }
}
