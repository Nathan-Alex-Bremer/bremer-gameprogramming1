using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events; // This lets use define events other objects can listen to
using UnityEngine.SceneManagement; // This lets us do scene operations (loading, listening for scene loads, etc)

// The GameManager is the only object that should change values in our GameState
// Because the GameManager is the only thing that knows the rules of our game
public class GameState : MonoBehaviour
{
    #region Variables

    #region Singleton Variables
    // Static (global) reference to the single extant instance of the object
    // Belongs to the class rather than any instance of our class
    private static GameState _instance;

    // Public property to access our Singleton _instance
    // Properties are like wrappers around variables that control how we get and set them
    // Allow us to easily write custom getters and setters
    // This allows us to get the Singleton instance but not change it
    // Reference with GameState.Instance.DoThing();
    public static GameState Instance
    {
        get { return _instance; }
    }
    #endregion

    // Name of the main menu scene name we check for when the scene is loaded
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    // Represents the status of our game - other parts of the game can get the value but not set it outside GameState
    // TODO: Is this supposed to be private?

    public GameStatus CurrentGameStatus { get; private set; }

    // We'll invoke these UnityEvents whenever our GameStatus changes
    // Listeners can execute code when these events are invoked
    public UnityEvent OnGamePaused; // This event fires when the game is paused
    public UnityEvent OnGameResumed;
    public UnityEvent OnPlayerWon;
    public UnityEvent OnPlayerLost;

    #endregion

    private void Awake()
    {
        #region Singleton

        // If an instance of the object doesn't already exist...
        if (_instance == null)
        {
            // Make this object the one that _instance points to
            _instance = this;

            // Marks an object as something Unity should keep separately from our scenes
            // We want it to persist between scenes, so don't destroy it when we load a new scene please
            DontDestroyOnLoad(gameObject);
        }
        else // Otherwise, if an instance of the object DOES already exist, and it's not this one...
        {
            // Destroy this object, it should not exist (there can only be one)
            Destroy(gameObject);
        }
        #endregion

        // Reset the game state to its default values when it's created
        ResetGameState();

        // Any time we load into a new level, call the OnSceneLoaded function
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // Standard helper function that checks if the game is paused
    //public bool IsPaused()
    //{
    //    return CurrentGameStatus == GameStatus.Paused; // Works, but it uncool
    //}

    // Lambda expression - defines an expression without necessarily having to bind it to something
    // Returns the evaluated result of whatever is to the right of =>
    // Handy little shorthand, allows you to basically use IsPaused like a variable
    public bool IsPaused => CurrentGameStatus == GameStatus.Paused;

    // Public function to set the GameStatus, should only be called by the GameManager
    // Returns true only if the status was successfully updated
    public bool UpdateGameStatus(GameStatus newGameStatus)
    {
        // Return false if the status did not change
        if (newGameStatus == CurrentGameStatus) { return false; }

        // Update game status
        CurrentGameStatus = newGameStatus;

        // Give this some value, we can define some cases and it'll execute the code based on the case that matches the case
        // Invoke any matching events whenever our GameStatus changes
        // Listeners can execute code when these are invoked
        switch (newGameStatus)
        {
            case GameStatus.Playing:
                // Notify listeners 
                // Can write multiple lines of code in here!
                OnGameResumed.Invoke();
                break;

            case GameStatus.Paused:
                OnGamePaused.Invoke();
                break;

            case GameStatus.PlayerWon:
                OnPlayerWon.Invoke();
                break;

            case GameStatus.PlayerLost:
                OnPlayerLost.Invoke();
                break;

            default:
                Debug.LogError("Unhandled GameStatus! This shouldn't happen!");
                break;
        }

        return true;
    }

    // Reset all values that represent the GameState, for when we restart the game
    public void ResetGameState()
    {
        Debug.Log("Resetting the GameState!");
        CurrentGameStatus = GameStatus.Paused;

        // Clears all event listeners to prevent null references
        OnGameResumed.RemoveAllListeners();
        OnGamePaused.RemoveAllListeners();
        OnPlayerWon.RemoveAllListeners();
        OnPlayerLost.RemoveAllListeners();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // If the scene we're loading is the main menu
        if (scene.name == mainMenuSceneName)
        {
            ResetGameState();
        }
    }
}

#region Data Structures
// An enum is a data type where we use names to represent values
// We can track the state of our game like this
public enum GameStatus
{
    Playing,    // The game is in progress
    Paused,     // The game is paused
    PlayerWon,  // The player has won the game
    PlayerLost  // The player has lost the game
}
#endregion