using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatrolOverTime : MonoBehaviour
{
    #region Variables
    [SerializeField] private List<Vector2> targets = new List<Vector2>();
    [SerializeField] private float accelSpeed = 1.0f;
    private Vector3 currentTarget = new Vector3(0.0f, 0.0f, 0.0f);
    private int targetNum = 0;

    private IEnumerator patrolCoroutine;
    [SerializeField] private float pointWaitDelay = 1.0f;
    #endregion

    private void Start()
    {
        Vector2 new_position = new Vector2(0.0f, 0.0f); // Somehow this works fine

        if (targets.Count > 0)
        {
            new_position = targets[0];
            transform.position = new_position;

        }

        if (targets.Count > 1)
        {
            currentTarget = targets[1];
            targetNum = 1;
        }

        Debug.Log("The initial position is: " + transform.position);
        Debug.Log("The initial target is: " + currentTarget);
        Debug.Log("Target count is: " + targets.Count);

        patrolCoroutine = Patrol(targets, pointWaitDelay);
        StartCoroutine(patrolCoroutine);
    }

    private IEnumerator Patrol(List<Vector2> targets, float pointWaitDelay)
    {
        // TODO: This
        while (true)
        {
            for (int i = 0; i < targets.Count; i++)
            {
                Vector3 newPosition = Vector3.MoveTowards(transform.position, currentTarget, accelSpeed * Time.deltaTime);

                transform.position = newPosition;

                if (newPosition == currentTarget)
                {
                    if (targetNum == targets.Count - 1)
                    {
                        currentTarget = targets[0];
                        targetNum = 0;
                    }
                    else
                    {
                        targetNum += 1;
                        currentTarget = targets[targetNum];
                    }
                    yield return new WaitForSeconds(pointWaitDelay);

                }
                else
                {
                    yield return null;
                }
                
            }
        }
    }
}
