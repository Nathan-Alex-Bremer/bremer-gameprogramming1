using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "FSM/Conditions/Look", fileName = "C_Look")]
public class LookCondition : Condition
{
    public override bool Evaluate(Blackboard blackboard)
    {
        if (blackboard is AIBlackboard aiBlackboard)
        {
            return Look(aiBlackboard);
        }
        return false;
    }

    private bool Look(Blackboard blackboard)
    {
        if (blackboard is AIBlackboard aiBlackboard)
        {
            Debug.DrawRay(aiBlackboard.eyes.position, aiBlackboard.eyes.forward.normalized * aiBlackboard.lookDistance, Color.green);
            RaycastHit[] hits = Physics.SphereCastAll(aiBlackboard.eyes.position,
                                                        aiBlackboard.lookSphereCastRadius,
                                                        aiBlackboard.eyes.forward,
                                                        aiBlackboard.lookDistance);
            foreach (RaycastHit hit in hits)
            {
                if (hit.collider.CompareTag("Player"))
                {
                    aiBlackboard.chaseTarget = hit.collider.transform;

                    return true;
                }
            }

            Collider[] cols = Physics.OverlapSphere(aiBlackboard.eyes.position, aiBlackboard.lookSphereCastRadius);
            foreach (Collider col in cols)
            {
                if (col.CompareTag("Player"))
                {
                    aiBlackboard.chaseTarget = col.transform;

                    return true;
                }
            }
        }
        return false;
    }
}
