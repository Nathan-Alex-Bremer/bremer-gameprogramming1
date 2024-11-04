using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "FSM/AI/Actions/Patrol", fileName = "A_Patrol")]
public class PatrolAction : Action
{
    public override void Act(Blackboard blackboard)
    {
        if (blackboard.owningController is not AIStateController) { return; }
        Patrol(blackboard);
    }

    private void Patrol(Blackboard blackboard)
    {
        if (blackboard is AIBlackboard aiBlackboard)
        {
            aiBlackboard.navMeshAgent.destination = aiBlackboard.patrolWaypoints[aiBlackboard.nextWaypoint].position;
            aiBlackboard.navMeshAgent.isStopped = false;

            if (aiBlackboard.navMeshAgent.remainingDistance <= aiBlackboard.navMeshAgent.stoppingDistance && aiBlackboard.navMeshAgent.pathPending)
            {
                aiBlackboard.nextWaypoint = ((aiBlackboard.nextWaypoint + 1) % aiBlackboard.patrolWaypoints.Count);
            } 
        }
    }
}
