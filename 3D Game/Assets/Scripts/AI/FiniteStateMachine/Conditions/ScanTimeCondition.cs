using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "FSM/Conditions/ScanTime", fileName = "C_ScanTime")]
public class ScanTimeCondition : Condition
{
    public override bool Evaluate(Blackboard blackboard)
    {

        if (blackboard is AIBlackboard aiBlackboard)
        {
            return (aiBlackboard.stateTimeElapsed >= aiBlackboard.searchDuration);
        }

        return false;
            
    }
}
