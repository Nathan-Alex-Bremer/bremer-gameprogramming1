using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class StateController : MonoBehaviour
{
    [Header("State Control")]
    public State currentState;

    [Header("Blackboard Variables")]
    public Blackboard blackboard;

    public void Awake()
    {
        InitializeStateController();
    }

    public void Update()
    {
        blackboard.IncrementStateTime(Time.deltaTime);
        currentState.UpdateState(blackboard);
        // Debug.Log("Beginning in state: " + currentState);
    }

    public virtual void InitializeStateController()
    {
        // For a child class to use to initialize context
    }

    public bool TransitionToState(State nextState)
    {
        if (nextState != null)
        {
            currentState.ExitState(blackboard);

            blackboard.ResetStateTime();

            Debug.Log("Transitioning to state: " + nextState);
            currentState = nextState;

            currentState.EnterState(blackboard);

            return true;
        }

        return false;
    }

    private void OnDrawGizmos()
    {
#if UNITY_EDITOR
        // Draw debug text in the scene to show what state our StateController is in
        GUIStyle handlesStyle = new GUIStyle();
        handlesStyle.normal.textColor = Color.red;
        handlesStyle.fontSize = 24;
        UnityEditor.Handles.Label(transform.position, currentState.name, handlesStyle);
#endif
    }
}
