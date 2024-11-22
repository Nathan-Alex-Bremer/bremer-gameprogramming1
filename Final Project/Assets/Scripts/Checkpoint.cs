using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Transform checkpointPosition;
    private bool checkpointHasTriggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!checkpointHasTriggered) { 
            if (collision.gameObject.CompareTag("Player"))
            {
                if (GameManager.Instance != null)
                {
                    // Update checkpoint to the position of the checkpointPosition Transform
                    GameManager.Instance.UpdateCheckpoint(checkpointPosition.position);
                    // Marks the checkpoint as having been triggered, so it can't be activated again
                    checkpointHasTriggered = true;
                }
            }
        }
    }
}
