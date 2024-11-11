using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelEnd : MonoBehaviour
{
    [SerializeField] private string nextLevelName;
    private bool playerCanCompleteLevel = false;

    private void Start()
    {
        GameState.Instance.onPlayerReceivedAllCollectibles.AddListener(ReceivedOnPlayerReceivedAllCollectibles);
    }

    private void OnDestroy()
    {
        GameState.Instance.onPlayerReceivedAllCollectibles.RemoveListener(ReceivedOnPlayerReceivedAllCollectibles);
    }

    private void ReceivedOnPlayerReceivedAllCollectibles()
    {
        playerCanCompleteLevel = true;
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                if (playerCanCompleteLevel)
                {
                    // Update the variable that holds the next level's name
                    GameManager.Instance.SetNextLevel(nextLevelName);
                    // Tell the GameManager the player has won the level
                    GameManager.Instance.PlayerWon();
                }
                
            }
        }
    }
}
