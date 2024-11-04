using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[CreateAssetMenu(menuName = "FSM/Conditions/PlayerNotInRange", fileName = "C_PlayerNotInRange")]
public class PlayerNotInRangeCondition : Condition
{
    [SerializeField] private float maxDistanceFromPlayer = 8f;

    public override bool Evaluate(Blackboard blackboard)
    {
        
        if (blackboard is AIBlackboard aiBlackboard)
        {
            if (aiBlackboard.chaseTarget == null) return false;
            Vector3 vectorToChaseTarget = (aiBlackboard.chaseTarget.position - aiBlackboard.owningController.transform.position);

            float sqrDistanceToChaseTarget = vectorToChaseTarget.magnitude;

            bool chaseTargetInRange = (sqrDistanceToChaseTarget <= maxDistanceFromPlayer * maxDistanceFromPlayer);

            return (chaseTargetInRange);
        }
        return false;
    }
}
