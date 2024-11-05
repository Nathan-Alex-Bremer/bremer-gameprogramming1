using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "FSM/Conditions/NotCondition", fileName = "C_NotCondition")]

public class NotCondition : Condition
{
    [SerializeField] private Condition baseCondition;

    public override bool Evaluate(Blackboard blackboard)
    {
        Debug.Log("Not Condition call");
        if (baseCondition != null)
        {
            return !(baseCondition.Evaluate(blackboard));
            
        }
        return false;
    }
}
