using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class AIStateController : StateController
{
    [Header("AI Variables")]

    public AIBlackboard aiBlackboard;

    public override void InitializeStateController()
    {
        blackboard = aiBlackboard;
    }
}
