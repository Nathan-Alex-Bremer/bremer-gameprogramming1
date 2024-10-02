using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameState : MonoBehaviour
{
    #region Variables

    #region Singleton Variables

    // Static (global) reference to the single extant copy of this class that everything uses
    private static GameState _instance;

    public static GameState Instance
    {
        get { return _instance; }
    }
    #endregion

    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private string creditsSceneName = "Credits";

    public GameStatus currentGameStatus {  get; private set; }

    public UnityEvent onGamePaused;
    public UnityEvent onGameResumed;
    public UnityEvent onPlayerWon;
    public UnityEvent onPlayerLost;

    #region Player Data

    private int playerLives = 3;

    #endregion

    #endregion

    #region Unity Functions
    private void Awake()
    {
        #region Singleton

        // If we don't have a Singleton instance for the GameManager yet then it's this one now, otherwise this one is unnecessary and must be destroyed
        if (_instance == null)
        {
            // We want this object to persist between scenes
            DontDestroyOnLoad(gameObject);
            _instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        #endregion

        ResetGameState();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    #endregion

    #region Custom Functions

    public bool IsPaused => currentGameStatus == GameStatus.Paused;

    public bool UpdateGameStatus(GameStatus newStatus)
    {
        // If we haven't actually changed our status, don't do anything and tell the GameManager nothing changed
        if (currentGameStatus == newStatus) { return false; }

        currentGameStatus = newStatus;

        // Otherwise we go through what to do on a case-by-case basis
        switch(newStatus)
        {
            case GameStatus.Playing:
                onGameResumed.Invoke();
                break;

            case GameStatus.Paused:
                onGamePaused.Invoke();
                break;

            case GameStatus.PlayerWon:
                onPlayerWon.Invoke();
                break;

            case GameStatus.PlayerLost:
                onPlayerLost.Invoke();
                PlayerLoseLife(); // TODO: Maybe this belongs somewhere else
                break;

            default:
                Debug.Log("Error: Unhandled GameStatus case in UpdateGameStatus. This should not happen!");
                break;
        }
        return true;
    }

    public void ResetGameState()
    {
        Debug.Log("Resetting GameState!");
        currentGameStatus = GameStatus.Paused;

        // Clear listeners to prevent null references
        onGameResumed.RemoveAllListeners();
        onGamePaused.RemoveAllListeners();
        onPlayerWon.RemoveAllListeners();
        onPlayerLost.RemoveAllListeners();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == mainMenuSceneName)
        {
            ResetGameState();
        }

    }

    public void PlayerLoseLife()
    {
        playerLives -= 1;
        // TODO: Reset player position
        // TODO: Do something if the player runs out of lives
    }

    #endregion
}

#region Data Structures
public enum GameStatus
{
    Playing,    // The game is in progress
    Paused,     // The game is paused
    PlayerWon,  // The player has won the game
    PlayerLost  // The player has lost the game
}
#endregion
