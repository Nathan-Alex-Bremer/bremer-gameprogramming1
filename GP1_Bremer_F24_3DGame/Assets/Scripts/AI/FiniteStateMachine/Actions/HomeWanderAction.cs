using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Action that makes the AI agent navigate to a random point near the home
[CreateAssetMenu(menuName = "FSM/AI/Actions/HomeWander", fileName = "A_HomeWander")]
public class HomeWanderAction : Action
{
    public override void Act(Blackboard blackboard)
    {
        // This action is designed specifically for AI FSMs, so don't run it otherwise!
        if (blackboard.owningController is not AIStateController) { return; }

        NavigateToRandomPoint(blackboard);
    }

    private void NavigateToRandomPoint(Blackboard blackboard)
    {
        // Get our AI-specific blackboard data
        if (blackboard is AIBlackboard aiBlackboard)
        {
            // Find a random point from within maxDistanceFromHome distance from homeWaypoint
            Vector3 randomOffset = Random.insideUnitSphere * aiBlackboard.maxDistanceFromHome;
            Vector3 randomPointInWanderRadius = aiBlackboard.homeWaypoint.position + randomOffset;

            // Update our navigation destination
            aiBlackboard.navMeshAgent.SetDestination(randomPointInWanderRadius);
            aiBlackboard.navMeshAgent.isStopped = false;

            Debug.Log($"HomeWanderAgent set a new destination at {randomPointInWanderRadius}");
        }
    }
}
