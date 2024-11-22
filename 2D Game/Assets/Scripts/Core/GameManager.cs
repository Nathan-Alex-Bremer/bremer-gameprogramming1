using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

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
    [SerializeField] private GameObject player;
    private Rigidbody2D playerRigidbody;
    private CharacterMovement characterMovement; // I don't like that I need to have this reference but I think I need it for powerup code
    [SerializeField] private SpriteRenderer spriteRenderer;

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
        playerRigidbody = player.GetComponent<Rigidbody2D>();
        characterMovement = player.GetComponent<CharacterMovement>();
        spriteRenderer = player.GetComponent<SpriteRenderer>();

        Debug.Log("Starting game - game resumed!");
        ResumeGame();
        GameState.Instance.PlayerRestoreLives(); // Give player three lives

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
        Debug.Log("Running ResumeGame!");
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
        else if (GameState.Instance.currentGameStatus == GameStatus.Playing) // TODO: Make this less ugly, but this should hopefully prevent pausing in win/loss state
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

    public void PlayerLoseLife()
    {
        // PlayerDead was my attempt to prevent the function from running twice at once,
        // didn't work because the function evidently runs to completion before running again
        if (gameState.GetPlayerDead() == false)
        {
            GameState.Instance.PlayerLoseLife();

            // Sending player back to their last checkpoint
            Vector2 lastCheckpoint = CheckpointManager.Instance.getCurrentCheckpoint();
            Debug.Log("Player lost life, moving back to previous checkpoint!");
            // playerRigidbody.MovePosition(lastCheckpoint); // TODO: Does this work
            player.transform.position = lastCheckpoint;
        }

    }

    // Calls GameState's UpdateCheckpoint
    public void UpdateCheckpoint(Vector2 newCheckpoint)
    {
        CheckpointManager.Instance.UpdateCheckpoint(newCheckpoint);
    }

    public void SetNextLevel(string nextLevelName)
    {
        gameState.SetNextLevel(nextLevelName);
    }

    public void GoToNextLevel()
    {
        Debug.Log("Going to next level!");
        SceneManager.LoadScene(gameState.GetNextLevel());
    }

    public void RestartLevel()
    {
        gameState.RestartLevel();
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene(gameState.GetMainMenuSceneName());
        // This also resets the next level automatically, since GameState updates that itself when it resets the game state!
    }

    // Player object alteration
    public void SetPlayerGravityScale(float gravityScale)
    {
        playerRigidbody.gravityScale = gravityScale;
    }

    public void PlayerApplyForce(Vector2 direction, float force)
    {
        playerRigidbody.AddForce(direction * force, ForceMode2D.Impulse);
    }


    // Powerups

    public void PlayerGetDashPowerup()
    {
        gameState.PlayerGetDashPowerup();
    }

    public void SetPlayerHasDashPowerup(bool hasDashPowerup)
    {
        characterMovement.SetHasDashPowerup(hasDashPowerup);

        if (hasDashPowerup)
        {
            spriteRenderer.color = Color.cyan;
        }
        else
        {
            spriteRenderer.color = Color.white;
        }
    }
    #endregion

}
