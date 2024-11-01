using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(menuName = "FSM/State", fileName = "State")] // Lets us create a State in the editor
public class State : ScriptableObject
{
    #region Variables

    [SerializeField] private Action[] enterActions; // Actions to execute when the state is entered
    [SerializeField] private Action[] updateActions; // Actions to execute in Update() while we're in the state
    [SerializeField] private Action[] exitActions; // Actions to execute just before the state is exited

    [SerializeField] private Transition[] transitions; // All possible transitions out of this state
    #endregion

    #region State Changes

    // When we enter the state, execute our enter actions
    public void EnterState(Blackboard blackboard)
    {
        foreach (Action enterAction in enterActions)
        {
            enterAction.Act(blackboard);
        }
    }

    // Every time Update() is called while in this state, execute our update actions
    public void UpdateState(Blackboard blackboard)
    {
        foreach (Action updateAction in updateActions)
        {
            updateAction.Act(blackboard);
        }

        // Check our transitions to see if we should change states
        CheckTransitions(blackboard);
    }

    // Just as we're exiting the state, execute our exit actions
    public void ExitState(Blackboard blackboard)
    {
        foreach (Action exitAction in exitActions)
        {
            exitAction.Act(blackboard);
        }
    }

    #endregion

    // Evaluate all of our transitions to see if we should transition to another state
    private void CheckTransitions(Blackboard blackboard)
    {
        foreach(Transition transition in transitions)
        {
            // Evaluate the condition associated with this transition
            bool conditionSucceeded = transition.condition.Evaluate(blackboard);

            // If we should perform this transition
            if (conditionSucceeded)
            {
                // Tell the StateController to transition to the target state
                blackboard.owningController.TransitionToState(transition.nextState);
                break;
            }
        }
    }

}
