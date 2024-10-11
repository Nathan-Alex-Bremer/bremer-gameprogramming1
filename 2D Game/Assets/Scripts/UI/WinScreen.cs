using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class WinScreen : MonoBehaviour
{
    private VisualElement root;
    private VisualElement menuContainer;
    private Button nextLevelButton;
    private Button quitButton;

    private void Start()
    {
        root = GetComponent<UIDocument>().rootVisualElement;
        menuContainer = root.Q<VisualElement>("menu-container");
        nextLevelButton = root.Q<Button>("next-level-button");
        quitButton = root.Q<Button>("quit-button");

        // nextLevelButton.clicked += NextLevelButtonPressed;
        quitButton.clicked += QuitButtonPressed;

        Debug.Log("Adding listeners to WinScreen!");
        GameState.Instance.onPlayerWon.AddListener(ReceivedOnPlayerWon);
        GameState.Instance.onGameResumed.AddListener(ReceivedOnGameResumed);

    }

    private void OnDestroy()
    {
        // nextLevelButton.clicked -= NextLevelButtonPressed;
        quitButton.clicked -= QuitButtonPressed;

        GameState.Instance.onPlayerWon.RemoveListener(ReceivedOnPlayerWon);
        GameState.Instance.onGameResumed.RemoveListener(ReceivedOnGameResumed);
    }

    private void NextLevelButtonPressed()
    {
        // TODO: How to go to next level in sequence
        GameManager.Instance.GoToNextLevel();
    }

    private void QuitButtonPressed()
    {
        // The same as just directly changing the scene here, but nicer
        GameManager.Instance.ReturnToMainMenu();
    }

    private void ReceivedOnPlayerWon()
    {
        menuContainer.style.visibility = Visibility.Visible;
    }

    private void ReceivedOnGameResumed()
    {
        Debug.Log("WinScreen received OnGameResumed!");
        menuContainer.style.visibility = Visibility.Hidden;
    }
}
