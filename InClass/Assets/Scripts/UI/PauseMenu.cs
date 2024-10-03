using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Lets us write scene loading code
using UnityEngine.UIElements; // Lets us write UIToolkit code

public class PauseMenu : MonoBehaviour
{
    private VisualElement root; // Root VisualElement of our UIDocument, used to query other elements
    private Button resumeButton;
    private Button quitButton;

    private void Start()
    {
        // Get the root visual element to we can query for our buttons
        root = GetComponent<UIDocument>().rootVisualElement;

        // Query references to our UI elements
        resumeButton = root.Q<Button>("resume-button");
        quitButton = root.Q<Button>("quit-button");

        // Subscribe functions to our button events
        // These are C# System.Actions
        resumeButton.clicked += ResumeButtonPressed;
        quitButton.clicked += QuitButtonPressed;

        // Listen for resume and pause events to know when to show/hide the menu
        // These are Unity UnityEvents, which work a bit nicer with the editor
        GameState.Instance.OnGamePaused.AddListener(ReceivedOnGamePaused);
        GameState.Instance.OnGameResumed.AddListener(ReceivedOnGameResumed);

        // Initialize our pause menu to not be visible, since the game is resumed on level load
        ReceivedOnGameResumed();
    }

    private void OnDestroy()
    {
        // Unsubscribe functions from our button events
        resumeButton.clicked -= ResumeButtonPressed;
        quitButton.clicked -= QuitButtonPressed;

        // Stop listening for resume and pause events to know when to show/hide the menu
        GameState.Instance.OnGamePaused.RemoveListener(ReceivedOnGamePaused);
        GameState.Instance.OnGameResumed.RemoveListener(ReceivedOnGameResumed);
    }

    private void ResumeButtonPressed()
    {
        // Ask GameManager to resume the game
        GameManager.Instance.ResumeGame();
    }

    private void QuitButtonPressed()
    {
        //// Quit the game entirely
        // Application.Quit(0);

        // Return to the main menu
        SceneManager.LoadScene("MainMenu");
    }

    private void ReceivedOnGamePaused()
    {
        // Show the pause UI by changing the visibility of the root component
        root.style.visibility = Visibility.Visible;

    }

    private void ReceivedOnGameResumed()
    {
        // Hide the pause UI
        root.style.visibility = Visibility.Hidden;
    }
    
}
