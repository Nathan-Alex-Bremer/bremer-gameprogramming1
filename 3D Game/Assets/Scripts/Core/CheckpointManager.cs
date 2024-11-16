using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    #region Singleton Variables

    // Static (global) reference to the single extant copy of this class that everything uses
    private static CheckpointManager _instance;

    public static CheckpointManager Instance
    {
        get { return _instance; }
    }
    #endregion

    // To store current checkpoint
    private Vector3 currentCheckpoint;
    [SerializeField] private Vector3 startingCheckpoint;

    private void Awake()
    {
        #region Singleton

        // If we don't have a Singleton instance for the GameManager yet then it's this one now, otherwise this one is unnecessary and must be destroyed
        if (_instance == null)
        {
            _instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        #endregion

        currentCheckpoint = startingCheckpoint;
    }

    public Vector3 getCurrentCheckpoint() { return currentCheckpoint; }

    public void UpdateCheckpoint(Vector3 newCheckpoint)
    {
        currentCheckpoint = newCheckpoint;
    }
}
