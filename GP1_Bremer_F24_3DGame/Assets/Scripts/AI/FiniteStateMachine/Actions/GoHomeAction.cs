using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Action that will make the AI Agent return to their home point
[CreateAssetMenu(menuName ="FSM/AI/Actions/GoHome", fileName ="A_GoHome")]
public class GoHomeAction : Action
{
    public override void Act(Blackboard blackboard)
    {
        // This action only makes sense for an AI FSM, don't run it otherwise
        // Only needed if a generic blackboard isn't being used
        if (blackboard.owningController is not AIStateController) { return; }

        // In this action, we'll tell the NavMeshAgent to go home
        GoHome(blackboard);
    }

    private void GoHome(Blackboard blackboard)
    {
        // Cast blackboard to AIBLackboard type with variable name aiBlackboard, and if it succeeds, keep going
        // Only needed if a generic blackboard isn't being used
        if (blackboard is AIBlackboard aIBlackboard)
        {
            // Tell the NavMeshAgent to navigate to home waypoint
            aIBlackboard.navMeshAgent.destination = aIBlackboard.homeWaypoint.position;
            aIBlackboard.navMeshAgent.isStopped = false;
        }
    }
}
