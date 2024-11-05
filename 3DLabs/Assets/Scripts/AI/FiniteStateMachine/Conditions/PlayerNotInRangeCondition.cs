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
        Debug.Log("NotInRange Condition call");
        if (blackboard is AIBlackboard aiBlackboard)
        {
            Debug.Log("NotInRange AI Blackboard pass");
            if (aiBlackboard.chaseTarget == null) return false;
            Vector3 vectorToChaseTarget = (aiBlackboard.chaseTarget.position - aiBlackboard.owningController.transform.position);

            float sqrDistanceToChaseTarget = vectorToChaseTarget.sqrMagnitude;
            Debug.Log(sqrDistanceToChaseTarget);

            bool chaseTargetNotInRange = (sqrDistanceToChaseTarget >= maxDistanceFromPlayer * maxDistanceFromPlayer);

            Debug.Log(chaseTargetNotInRange);

            return (chaseTargetNotInRange);
        }
        return false;
    }
}
