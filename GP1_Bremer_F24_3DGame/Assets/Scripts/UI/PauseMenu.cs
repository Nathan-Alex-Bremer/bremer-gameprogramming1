using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    #region Variables

    private VisualElement root;  // Root visual element of the UI Document
    private Button resumeButton;
    private Button quitButton;

    #endregion

    #region Unity Functions

    void Start()
    {
        // We first get the root visual element from the UIDocument component.
        root = GetComponent<UIDocument>().rootVisualElement;

        // Then we get our buttons by querying (that's what the Q() stands for) the root.
        resumeButton = root.Q<Button>("resume-button");
        quitButton = root.Q<Button>("quit-button");

        // Once we have references to our buttons, we subscribe functions to their clicked events.
        resumeButton.clicked += ResumeButtonPressed;
        quitButton.clicked += QuitButtonPressed;

        // Here we can subscribe to game state changes in the GameState.
        // It's important that we do this here and not in Awake() to ensure that the GameState has already been initialized.
        GameState.Instance.OnGamePaused.AddListener(ReceivedOnGamePaused);
        GameState.Instance.OnGameResumed.AddListener(ReceivedOnGameResumed);

        // Initialize our pause menu to not be visible, since the game is not paused when a level loads
        ReceivedOnGameResumed();
    }

    private void OnDestroy()
    {
        // As always, when we subscribe to events we must also remember to unsubscribe
        resumeButton.clicked -= ResumeButtonPressed;
        quitButton.clicked -= QuitButtonPressed;

        GameState.Instance.OnGamePaused.RemoveListener(ReceivedOnGamePaused);
        GameState.Instance.OnGameResumed.RemoveListener(ReceivedOnGameResumed);
    }

    #endregion

    #region Custom Functions

    private void ResumeButtonPressed()
    {
        // This function is called when the resume button is pressed.
        // We can access the GameManager through its singleton instance and tell the game to resume.
        GameManager.Instance.ResumeGame();
    }

    private void QuitButtonPressed()
    {
        // This function is called when the quit button is pressed.
        // Here we can simply use Unity SceneManagement to swap to a scene named "MainMenu".
        SceneManager.LoadScene("MainMenu");
    }

    private void ReceivedOnGamePaused()
    {
        // Contains the functionality to execute when the game is paused.
        // Show the Pause UI by changing the visibility of the root component
        root.style.visibility = Visibility.Visible;
    }

    private void ReceivedOnGameResumed()
    {
        // Contains the functionality to execute when the game is resumed.
        // Hide the Pause UI by changing the visibility of the root component
        root.style.visibility = Visibility.Hidden;
    }

    #endregion
}