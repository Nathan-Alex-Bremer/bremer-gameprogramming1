using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[System.Serializable]
public class AIBlackboard : Blackboard
{
    [Header("AI Blackboard")]
    public NavMeshAgent navMeshAgent;
    public Transform homeWaypoint;
    public float maxDistanceFromHome;
    public Animator animator;
    public AudioSource audioSource;

    [Header("Patrol AI")]
    public List<Transform> patrolWaypoints;
    public int nextWaypoint;

    [Header("Chase AI")]
    public Transform chaseTarget;

    [Header("Perception")]
    public Transform eyes;
    public float lookDistance = 8f;
    public float lookSphereCastRadius = 1f;

    [Header("Searching")]
    public float searchDuration = 8f;
    public float searchTurningSpeed = 120f;

    [Header("Attacking")]
    public float attackDistance = 2f;
    public float attackDuration = 0.25f;
}
