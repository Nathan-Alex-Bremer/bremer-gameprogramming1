using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlatformerCamera2D : MonoBehaviour
{
    #region Variables

    [SerializeField] private Transform followTarget;

    [SerializeField] private float cameraDistance = -10f;

    [SerializeField] private bool directFollow = true;

    [Range(0f, 1f)]
    [SerializeField] private float smoothFollowRate = 0.5f;

    [SerializeField] private bool onlyMoveRight = false;

    private float minimumXPosition = 0f;

    #endregion

    private void Start()
    {
        // Initializing most recent x position to starting x position
        minimumXPosition = followTarget.position.x;

        // Start camera at target position
        Vector3 targetPosition = followTarget.position;
        targetPosition.z = cameraDistance;

        // Set camera position
        transform.position = targetPosition;
    }

    private void LateUpdate()
    {
        if (followTarget.position.x > minimumXPosition) {
            minimumXPosition = followTarget.position.x;
        }

        if (directFollow)
        {

            // Create a vector at the target's position with the proper offset
            Vector3 directTargetPosition = followTarget.position;
            directTargetPosition.z = cameraDistance;

            // If we're only moving right, don't move to the left of our largest recorded x position

            if (onlyMoveRight)
            {
                directTargetPosition.x = Mathf.Max(directTargetPosition.x, minimumXPosition);
            }

            // Set transform value of the camera to our new vector
            transform.position = directTargetPosition;

        }
        else // If we're smoothly following the target
        {
            Vector3 currentPosition = transform.position;
            currentPosition.z = followTarget.position.z;

            float targetXPosition = followTarget.position.x;

            if (onlyMoveRight)
            {
                targetXPosition = Mathf.Max(followTarget.position.x, minimumXPosition);
            }

            Vector3 targetPosition = new Vector3(targetXPosition, followTarget.position.y, followTarget.position.z);

            // Lerp (linearly interpolate) between current and target positions at rate defined in smoothFollowRate
            Vector3 smoothTargetPosition = Vector3.Lerp(currentPosition, targetPosition, smoothFollowRate * Time.deltaTime);
            smoothTargetPosition.z = cameraDistance;

            // Update camera position
            transform.position = smoothTargetPosition;

        }
    }
}
