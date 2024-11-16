using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// So Unity knows it can display this in the editor
[System.Serializable]
public class AIBlackboard : Blackboard
{
    [Header("AI Blackboard")]
    public NavMeshAgent navMeshAgent; // NavMeshAgent the AIContrroller will use for movement and navigation
    public Transform homeWaypoint; // The "home" location of the AI
    public float maxDistanceFromHome; // The max distance this AI can be from the home waypoint
}
