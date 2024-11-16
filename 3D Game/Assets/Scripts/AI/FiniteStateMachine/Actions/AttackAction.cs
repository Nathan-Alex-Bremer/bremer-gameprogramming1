using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "FSM/AI/Actions/Attack", fileName = "A_Attack")]
public class AttackAction : Action
{

    [SerializeField] private AudioClip attackSound;

    public override void Act(Blackboard blackboard)
    {
        if (blackboard.owningController is not AIStateController) { return; }
        Attack(blackboard);
    }

    public void Attack(Blackboard blackboard)
    {
        if (blackboard is AIBlackboard aiBlackboard)
        {
            // Play animation
            aiBlackboard.animator.SetTrigger("Attack");
            // Damage player
            GameManager.Instance.PlayerLoseLife();
            // Play sound
            aiBlackboard.audioSource.clip = attackSound;
            aiBlackboard.audioSource.Play();
        }
    }
}
