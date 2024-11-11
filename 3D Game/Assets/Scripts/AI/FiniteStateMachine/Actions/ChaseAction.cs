using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "FSM/AI/Actions/Chase", fileName = "A_Chase")]
public class ChaseAction : Action
{
    public override void Act(Blackboard blackboard)
    {
        if (blackboard.owningController is not AIStateController) { return; }
        Chase(blackboard);
    }

    private void Chase(Blackboard blackboard)
    {
        if (blackboard is AIBlackboard aiBlackboard)
        {

            if (aiBlackboard.chaseTarget == null) { return; }
            aiBlackboard.navMeshAgent.destination = aiBlackboard.chaseTarget.position;
            aiBlackboard.navMeshAgent.isStopped = false;
        }
    }
}
