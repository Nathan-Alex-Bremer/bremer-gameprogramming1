using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class AIStateController : StateController
{
    [Header("AI Variables")]

    public AIBlackboard aiBlackboard; // Blackboard containing relevant info for an AI

    // Configuring our blackboard to use our AIBlackboard instead by overriding it with our own variable
    public override void InitializeStateController()
    {
        blackboard = aiBlackboard;
    }
}
