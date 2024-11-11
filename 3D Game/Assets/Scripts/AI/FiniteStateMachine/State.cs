using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "FSM/State", fileName = "State")]
public class State : ScriptableObject
{
    #region Variables

    [SerializeField] private Action[] enterActions;
    [SerializeField] private Action[] updateActions;
    [SerializeField] private Action[] exitActions;

    [SerializeField] private Transition[] transitions;

    #endregion

    #region State Changes

    public void EnterState(Blackboard blackboard)
    {
        foreach (Action enterAction in enterActions)
        {
            enterAction.Act(blackboard);
        }
    }

    public void UpdateState(Blackboard blackboard)
    {
        foreach (Action updateAction in updateActions)
        {
            // Debug.Log("UpdateState");
            updateAction.Act(blackboard);
        }
        CheckTransitions(blackboard);
    }

    public void ExitState(Blackboard blackboard)
    {
        foreach (Action exitAction in exitActions)
        {
            exitAction.Act(blackboard);
        }
    }

    #endregion

    private void CheckTransitions(Blackboard blackboard)
    {
        foreach (Transition transition in transitions)
        {
            bool conditionSucceeded = transition.condition.Evaluate(blackboard);

            if (conditionSucceeded)
            {
                Debug.Log("Condition succeeded");
                blackboard.owningController.TransitionToState(transition.nextState);
                break;
            }
        }
    }
}
