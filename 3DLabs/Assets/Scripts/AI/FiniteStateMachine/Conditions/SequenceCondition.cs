using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

[CreateAssetMenu(menuName = "FSM/Conditions/SequenceCondition", fileName = "C_SequenceCondition")]
public class SequenceCondition : Condition
{
    [SerializeField] private List<Condition> baseConditions;
    public override bool Evaluate(Blackboard blackboard)
    {
        if (baseConditions != null)
        {
            foreach (Condition condition in baseConditions)
            {
                if (condition.Evaluate(blackboard) == false)
                {
                    return false;
                }
            }

            // Return true only if all conditions evaluate to true
            return true;
        }

        return false;
    }

}
