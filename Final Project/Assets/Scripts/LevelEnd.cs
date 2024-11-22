using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelEnd : MonoBehaviour
{
    [SerializeField] private string nextLevelName;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                // Update the variable that holds the next level's name
                GameManager.Instance.SetNextLevel(nextLevelName);
                // Tell the GameManager the player has won the level
                GameManager.Instance.PlayerWon();
            }
        }
    }
}
