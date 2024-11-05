using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "FSM/AI/Actions/ScanRotate", fileName = "A_ScanRotate")]
public class ScanRotateAction : Action
{
    public override void Act(Blackboard blackboard)
    {
        if (blackboard.owningController is not AIStateController) { return; }
        ScanRotate(blackboard);
    }

    private void ScanRotate(Blackboard blackboard)
    {
        if (blackboard is AIBlackboard aiBlackboard)
        {
            aiBlackboard.navMeshAgent.transform.Rotate(0f, aiBlackboard.searchTurningSpeed * Time.deltaTime, 0f);
        }
    }
}
