using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class SimpleEnemyAI : MonoBehaviour
{
    [SerializeField] private NavMeshAgent navMeshAgent; // The NavMeshAgent that moves our enemy
    [SerializeField] private Camera mainCamera; // Camera used to perform a raycast
    private Vector3 mouseRaycastPosition; // Store the world position where the player clicked

    private void Update()
    {
        // Don't do this, use InputActions
        // Detect when the player presses the LMB
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            RaycastHit hit;
            // Perform a raycast from the camera to the screen position of our mouse as world position, output the results to hit, up to 100 units away
            if (Physics.Raycast(mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue()), out hit, 100))
            {
                // Tell the AI's NavMeshAgent to go to the position
                mouseRaycastPosition = hit.point;
                navMeshAgent.SetDestination(mouseRaycastPosition);
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(mouseRaycastPosition, 0.25f);
    }
}
