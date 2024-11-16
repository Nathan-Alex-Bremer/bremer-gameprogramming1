using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PauseMenu : MonoBehaviour
{
    private VisualElement root;
    private VisualElement menuContainer;
    private Button resumeButton;
    private Button quitButton;

    private void Start()
    {
        root = GetComponent<UIDocument>().rootVisualElement;

        menuContainer = root.Q<VisualElement>("menu-container");
        resumeButton = root.Q<Button>("resume-button");
        quitButton = root.Q<Button>("quit-button");

        resumeButton.clicked += ResumeButtonPressed;
        quitButton.clicked += QuitButtonPressed;

        GameState.Instance.onGamePaused.AddListener(ReceivedOnGamePaused);
        GameState.Instance.onGameResumed.AddListener(ReceivedOnGameResumed);

        // Start with UI disabled
        Debug.Log("Adding listeners to PauseMenu!");
        ReceivedOnGameResumed();
    }

    private void OnDestroy()
    {
        resumeButton.clicked -= ResumeButtonPressed;
        quitButton.clicked -= QuitButtonPressed;

        GameState.Instance.onGamePaused.RemoveListener(ReceivedOnGamePaused);
        GameState.Instance.onGameResumed.RemoveListener(ReceivedOnGameResumed);
    }

    private void ResumeButtonPressed()
    {
        GameManager.Instance.ResumeGame();
    }

    private void QuitButtonPressed()
    {
        // The same as just directly changing the scene here, but nicer
        GameManager.Instance.ReturnToMainMenu();
    }

    private void ReceivedOnGamePaused()
    {
        Debug.Log("PauseMenu received game pause!");
        menuContainer.style.visibility = Visibility.Visible;
    }

    private void ReceivedOnGameResumed()
    {
        Debug.Log("PauseMenu received game resume!");
        menuContainer.style.visibility = Visibility.Hidden;
    }
}
