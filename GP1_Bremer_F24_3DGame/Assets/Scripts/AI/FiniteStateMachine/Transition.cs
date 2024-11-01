using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Transition
{
    // The condition being evaluated by this Transition
    public Condition condition;
    
    // The state to transition to if the condition evaluates to true
    public State nextState;
}
