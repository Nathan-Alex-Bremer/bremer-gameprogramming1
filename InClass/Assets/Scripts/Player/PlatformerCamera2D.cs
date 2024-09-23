using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformerCamera2D : MonoBehaviour
{
    #region variables

    [Tooltip("The Transform that this camera will follow.")]
    [SerializeField] private Transform followTarget;
    [Tooltip("How far away the camera should be (on the Z axis).")]
    [SerializeField] private float cameraDistance = -10f;

    [Tooltip("Follow mode of the camera (direct or smooth).")]
    [SerializeField] private bool directFollow = true;

    [Tooltip("Percent of the distance covered when LERPing.")]
    [Range(0f, 1f)] // Restricts range of values for smoothFollowRate
    [SerializeField] private float smoothFollowRate = 5;

    [Tooltip("Determines if this camera only moves right, or if it can move both directions.")]
    [SerializeField] private bool onlyMoveRight = false;

    // The most recently recorded X position of the follow target
    private float minimumXPosition = 0f;

    #endregion

    private void Start()
    {
        // Initializing most recent x position of target to their starting position
        minimumXPosition = followTarget.position.x;

        // Start camera at target position
        Vector3 targetPosition = followTarget.position; // Create a vector at the target's position
        targetPosition.z = cameraDistance; // Correct Z camera distance

        // Set camera's position
        transform.position = targetPosition;

    }

    private void LateUpdate()
    {
        // If our target has moved further to the right than our largest recorded x position, we update it
        if (followTarget.position.x > minimumXPosition)
        {
            minimumXPosition = followTarget.position.x;
        }

        // If we want to directly follow the target
        if (directFollow)
        {
            // Create vector at target's position with proper offset
            Vector3 directTargetPosition = followTarget.position;
            directTargetPosition.z = cameraDistance;

            // If we're in only right mode, don't move to the left of our largest recorded x position
            if (onlyMoveRight)
            {
                directTargetPosition.x = Mathf.Max(minimumXPosition, directTargetPosition.x);
            }

            // Set transform to camera
            transform.position = directTargetPosition;

        }

        else // If we want to SMOOTHLY follow the target
        {
            Vector3 currentPosition = transform.position;
            currentPosition.z = followTarget.position.z; // Since we want to lerp in two dimensions, set the z value to be the same for both camera and object

            // Calculate where the camera is trying to move to
            float targetXPosition = followTarget.position.x;

            // If we're in only move right mode, don't move left of our min recorded x value
            if (onlyMoveRight)
            {
                targetXPosition = Mathf.Max(minimumXPosition, followTarget.position.x);
            }


            Vector3 targetPosition = new Vector3(targetXPosition, followTarget.position.y, followTarget.position.z);

            // Lerp (linearly interpolate) from current position to target position)
            Vector3 smoothTargetPosition = Vector3.Lerp(currentPosition, targetPosition, smoothFollowRate * Time.deltaTime);
            smoothTargetPosition.z = cameraDistance; // Add Z camera distance back

            // Set camera position
            transform.position = smoothTargetPosition;
        }
    }
}
