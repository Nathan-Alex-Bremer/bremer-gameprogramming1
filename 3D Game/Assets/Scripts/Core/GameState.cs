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
    [SerializeField] private string firstLevelName = "Level1";
    [SerializeField] private string creditsSceneName = "Credits";
    private string nextLevelName;
    private string currentSceneName = string.Empty;

    public GameStatus currentGameStatus {  get; private set; }

    public UnityEvent onGamePaused;
    public UnityEvent onGameResumed;
    public UnityEvent onPlayerWon;
    public UnityEvent onPlayerLost;

    public UnityEvent onPlayerLostLife;
    public UnityEvent onPlayerRestoreLives;

    public UnityEvent onPlayerReceiveCollectible;
    public UnityEvent onPlayerReceivedAllCollectibles;

    #region Player Data

    private int playerLives = 9;
    private bool playerDead = false;
    private float deathInvincibilityTime = 1f;
    private IEnumerator postDeathCoroutine;

    private int playerCollectibles = 0;
    private int collectiblesNeeded = 3;
    private bool playerCanWinLevel = false;

    private bool playerInvincible = false;
    private float powerupInvincibilityTime = 10f;
    private IEnumerator powerupCoroutine;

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
        onPlayerLostLife.RemoveAllListeners();
        onPlayerRestoreLives.RemoveAllListeners();
        onPlayerReceiveCollectible.RemoveAllListeners();
        onPlayerReceivedAllCollectibles.RemoveAllListeners();

        // Resetting next level to level 1
        nextLevelName = firstLevelName;

        PlayerRestoreLives();
    }

    // Goes here so the reset can be taken care of all at once
    public void RestartLevel()
    {
        // Reload the scene
        Debug.Log("Reloading scene!");
        SceneManager.LoadScene(currentSceneName);
        // Restore lives
        Debug.Log("Restoring lives!");
        PlayerRestoreLives();

        // Resume the game
        // TODO: Does this make sense
        Debug.Log("Resuming game!");
        GameManager.Instance.ResumeGame();

        
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == mainMenuSceneName)
        {
            ResetGameState();
        }

        // Updating the name of the current scene
        currentSceneName = scene.name;

        // Resetting player collectible count
        playerCollectibles = 0;
        playerCanWinLevel = false;

    }

    public void PlayerLoseLife()
    {
        Debug.Log("GameState PlayerLoseLife");
        playerLives -= 1;
        onPlayerLostLife.Invoke();
        Debug.Log("Lives remaining: " + playerLives);
        // TODO: Reset player position
        // TODO: Do something if the player runs out of lives

        if (playerLives == 0)
        {
            GameManager.Instance.PlayerLost();
        }
        else
        {
            postDeathCoroutine = PostDeathInvincibility(deathInvincibilityTime);
            StartCoroutine(postDeathCoroutine);
        }
    }

    public void PlayerRestoreLives()
    {
        Debug.Log("Restoring lives!");
        playerLives = 9;
        onPlayerRestoreLives.Invoke();
    }

    // Getter to allow the Lose Screen to reset the player's scene properly
    public string GetCurrentSceneName()
    {
        return currentSceneName;
    }

    public void SetPlayerDead(bool dead)
    {
        playerDead = dead;
    }

    public bool GetPlayerDead()
    {
        return playerDead;
    }

    private IEnumerator PostDeathInvincibility(float invincibilityTime)
    {
        float invinTimeLeft = invincibilityTime;
        // Marks player as dead, so they can't take damage
        playerDead = true;

        yield return new WaitForSeconds(invinTimeLeft);

        // Marks player as alive, so they can take damage again
        playerDead = false;
        postDeathCoroutine = null;
    }

    public int GetPlayerLives()
    {
        return playerLives;
    }

    // Collectible

    public void PlayerGetCollectible()
    {
        Debug.Log("GameState PlayerGetCollectible");
        playerCollectibles += 1;
        onPlayerReceiveCollectible.Invoke();
        Debug.Log("Collectibles remaining: " + (collectiblesNeeded - playerCollectibles));
        // TODO: Reset player position
        // TODO: Do something if the player runs out of lives

        if (playerCollectibles == collectiblesNeeded)
        {
            onPlayerReceivedAllCollectibles.Invoke();
        }
    }

    // Powerup

    public void PlayerPowerup()
    {
        powerupCoroutine = PowerupInvincibility(powerupInvincibilityTime);
        StartCoroutine(powerupCoroutine);
    }

    private IEnumerator PowerupInvincibility(float invincibilityTime)
    {
        float invinTimeLeft = invincibilityTime;
        // Marks player as invincible, so they can't take damage
        playerInvincible = true;

        yield return new WaitForSeconds(invinTimeLeft);

        // Marks player as no longer invincible, so they can take damage again
        playerInvincible = false;
        powerupCoroutine = null;
    }

    public bool GetPlayerInvincible()
    {
        return playerInvincible;
    }

    // Level Transitions
    public string GetNextLevel()
    {
        return nextLevelName;
    }

    public void SetNextLevel(string newNextLevel)
    {
        nextLevelName = newNextLevel;
    }

    public string GetMainMenuSceneName()
    {
        return mainMenuSceneName;
    }

    public string GetFirstLevelName()
    {
        return firstLevelName;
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
