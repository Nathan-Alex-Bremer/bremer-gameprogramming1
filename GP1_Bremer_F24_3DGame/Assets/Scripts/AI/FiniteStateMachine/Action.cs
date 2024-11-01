using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Action : ScriptableObject
{
    // Overridden by child classes to perform a particular action
    public abstract void Act(Blackboard blackboard);
}
