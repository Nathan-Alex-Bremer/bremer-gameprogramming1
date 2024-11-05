using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "FSM/Conditions/SelectorCondition", fileName = "C_SelectorCondition")]
public class SelectorCondition : Condition
{
    [SerializeField] private List<Condition> baseConditions;
    public override bool Evaluate(Blackboard blackboard)
    {
        if (baseConditions != null)
        {
            foreach (Condition condition in baseConditions)
            {
                if (condition.Evaluate(blackboard) == true)
                {
                    // Return true if any of the conditions evaluate to true
                    return true;
                }
            }
        }

        return false;
    }
}
