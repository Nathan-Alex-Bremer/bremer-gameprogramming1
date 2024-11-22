using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class MainMenu : MonoBehaviour
{
    private VisualElement root;
    private Button playButton;
    private Button creditsButton;
    private Button quitButton;
    private VisualElement creditsContainer;

    private bool creditsVisible = false;

    private void Start()
    {
        root = GetComponent<UIDocument>().rootVisualElement;

        playButton = root.Q<Button>("play-button");
        creditsButton = root.Q<Button>("credits-button");
        quitButton = root.Q<Button>("quit-button");
        creditsContainer = root.Q<VisualElement>("credits-container");

        playButton.clicked += PlayButtonPressed;
        creditsButton.clicked += CreditsButtonPressed;
        quitButton.clicked += QuitButtonPressed;
    }

    private void OnDestroy()
    {
        playButton.clicked -= PlayButtonPressed;
        creditsButton.clicked -= CreditsButtonPressed;
        quitButton.clicked -= QuitButtonPressed;
    }

    private void PlayButtonPressed()
    {
        // Sends the player to the first level (automatically queued up)
        GameManager.Instance.GoToNextLevel();
    }

    private void CreditsButtonPressed()
    {
        // TODO: Edit main menu to have credits we can show/hide
        if (creditsVisible)
        {
            creditsContainer.style.visibility = Visibility.Hidden;
            creditsVisible = false;
        }
        else
        {
            creditsContainer.style.visibility = Visibility.Visible;
            creditsVisible = true;
        }
        
    }

    private void QuitButtonPressed()
    {
        Application.Quit(0);
    }
}
