using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public abstract class Condition : ScriptableObject
{
    // Overridden by child class to determine some condition
    public abstract bool Evaluate(Blackboard blackboard);
}
