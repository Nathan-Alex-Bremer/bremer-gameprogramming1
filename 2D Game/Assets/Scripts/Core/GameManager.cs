using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    #region Variables

    #region Singleton Variables

    // Static (global) reference to the single extant copy of this class that everything uses
    private static GameManager _instance;

    public static GameManager Instance
    {
        get { return _instance; }
    }
    #endregion

    private GameState gameState;

    #endregion

    #region Unity Functions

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
    }

    private void Start()
    {
        gameState = GameState.Instance;

        ResumeGame();

    }

    #endregion

    #region Custom Functions

    public void PauseGame()
    {
        bool didPause = gameState.UpdateGameStatus(GameStatus.Paused);

        if (didPause)
        {
            Time.timeScale = 0f;
        }
    }

    public void ResumeGame()
    {
        bool didResume = gameState.UpdateGameStatus(GameStatus.Playing);

        if (didResume)
        {
            Time.timeScale = 1f;
        }
    }

    public void TogglePause()
    {
        if (gameState.IsPaused)
        {
            ResumeGame();
        } 
        else
        {
            PauseGame();
        }
    }

    public void PlayerWon()
    {
        gameState.UpdateGameStatus(GameStatus.PlayerWon);
        Debug.Log("Player won!");
    }

    public void PlayerLost()
    {
        gameState.UpdateGameStatus(GameStatus.PlayerLost);
        Debug.Log("Player lost!");
    }

    #endregion

}
