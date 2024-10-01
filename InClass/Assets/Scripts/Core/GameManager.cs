using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    #region Variables

    #region Singleton Variables
    // Static (global) reference to the single extant instance of the object
    // Belongs to the class rather than any instance of our class
    private static GameManager _instance;

    // Public property to access our Singleton _instance
    // Properties are like wrappers around variables that control how we get and set them
    // Allow us to easily write custom getters and setters
    // This allows us to get the Singleton instance but not change it
    // Reference with GameManager.Instance.DoThing();
    public static GameManager Instance
    {
        get { return _instance; }
    }
    #endregion

    private GameState gameState;

    #endregion


    private void Awake()
    {
        #region Singleton

        // If an instance of the object doesn't already exist...
        if (_instance == null)
        {
            // Make this object the one that _instance points to
            _instance = this;
        }
        else // Otherwise, if an instance of the object DOES already exist, and it's not this one...
        {
            // Destroy this object, it should not exist (there can only be one)
            Destroy(gameObject);
        }
        #endregion

        
    }

    private void Start()
    {
        // Cache variable to reduce the amount of time spent referencing it over and over
        // We do this in Start rather than Awake because Start always runs after Awake, so we're certain the reference will exist by the time we do this
        // (because the instance is initilized in Awake)
        gameState = GameState.Instance;

        // Start is called when the game starts
        // We'll have a GameManager object in each of our levels
        // So when we start a level, resume the game
        ResumeGame();
    }

    public void PauseGame()
    {
        // Update the game's status in our GameState
        // Could check for null here, but if it's null then we have bigger problems
        bool didPause = gameState.UpdateGameStatus(GameStatus.Paused);

        // If we paused the game
        if (didPause)
        {
            // Set TimeScale to 0
            // This means that anything time-based in our game (including physics, animation, Update(), etc) is paused
            Time.timeScale = 0f; 
        }

    }

    public void ResumeGame()
    {
        // Update the game's status in our GameState
        bool didResume = gameState.UpdateGameStatus(GameStatus.Playing);

        // If we resumed the game
        if (didResume)
        {
            // Set TimeScale to 1
            // This cases all time-based parts of our game will run at 100% normal speed again
            Time.timeScale = 1f;
        }

    }

    // If the game is paused resume it, otherwise pause it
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
        // Update the game's status in the GameState
        gameState.UpdateGameStatus(GameStatus.PlayerWon);
        Debug.Log("Player won!");
    }

    public void PlayerLost()
    {
        // Update the game's status in the GameState
        gameState.UpdateGameStatus(GameStatus.PlayerLost);
        Debug.Log("Player lost!");
    }


}
