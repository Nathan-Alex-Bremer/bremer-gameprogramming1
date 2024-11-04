using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "FSM/Conditions/NotCondition", fileName = "C_NotCondition")]

public class NotCondition : Condition
{
    [SerializeField] private Condition baseCondition;

    public override bool Evaluate(Blackboard blackboard)
    {
        if (baseCondition != null)
        {
            if (baseCondition.Evaluate(blackboard) == false)
            {
                return true;
            }

            
        }
        return false;
    }
}
