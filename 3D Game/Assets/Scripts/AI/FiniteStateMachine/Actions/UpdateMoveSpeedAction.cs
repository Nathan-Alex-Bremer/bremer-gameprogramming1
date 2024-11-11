using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "FSM/AI/Actions/UpdateMoveSpeed", fileName = "A_UpdateMoveSpeed")]
public class UpdateMoveSpeedAction : Action
{
    public override void Act(Blackboard blackboard)
    {
        if (blackboard.owningController is not AIStateController) { return; }

        if (blackboard is AIBlackboard aiBlackboard)
        {
            // Updating animator variable to reflect current movement speed
            Vector3 horizontalSpeed = new Vector3(aiBlackboard.navMeshAgent.velocity.x, 0f, aiBlackboard.navMeshAgent.velocity.z);
            aiBlackboard.animator.SetFloat("MovementSpeed", horizontalSpeed.magnitude);
        }
    }
}
