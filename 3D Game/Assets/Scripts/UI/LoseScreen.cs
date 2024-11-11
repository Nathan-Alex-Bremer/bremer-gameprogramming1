using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class LoseScreen : MonoBehaviour
{
    private VisualElement root;
    private VisualElement menuContainer;
    private Button retryButton;
    private Button quitButton;

    private void Start()
    {
        root = GetComponent<UIDocument>().rootVisualElement;
        menuContainer = root.Q<VisualElement>("menu-container");
        retryButton = root.Q<Button>("retry-button");
        quitButton = root.Q<Button>("quit-button");

        retryButton.clicked += RetryButtonPressed;
        quitButton.clicked += QuitButtonPressed;

        GameState.Instance.onPlayerLost.AddListener(ReceivedOnPlayerLost);
        GameState.Instance.onGameResumed.AddListener(ReceivedOnGameResumed);

    }

    private void OnDestroy()
    {
        retryButton.clicked -= RetryButtonPressed;
        quitButton.clicked -= QuitButtonPressed;

        GameState.Instance.onPlayerLost.RemoveListener(ReceivedOnPlayerLost);
        GameState.Instance.onGameResumed.RemoveListener(ReceivedOnGameResumed);
    }

    private void RetryButtonPressed()
    {
        GameManager.Instance.RestartLevel();
    }

    private void QuitButtonPressed()
    {
        // The same as just directly changing the scene here, but nicer
        GameManager.Instance.ReturnToMainMenu();
    }

    private void ReceivedOnPlayerLost()
    {
        menuContainer.style.visibility = Visibility.Visible;
    }

    private void ReceivedOnGameResumed()
    {
        menuContainer.style.visibility = Visibility.Hidden;
    }
}
