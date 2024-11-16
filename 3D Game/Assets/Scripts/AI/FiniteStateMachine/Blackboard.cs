using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Blackboard
{
    public StateController owningController;

    public float stateTimeElapsed;

    #region State Time Tracking

    public void IncrementStateTime(float passedTime)
    {
        stateTimeElapsed += passedTime;
    }

    public void ResetStateTime()
    {
        stateTimeElapsed = 0f;
    }

    public bool CheckIfStateTimeElapsed(float duration)
    {
        return stateTimeElapsed >= duration;
    }
    #endregion
}
