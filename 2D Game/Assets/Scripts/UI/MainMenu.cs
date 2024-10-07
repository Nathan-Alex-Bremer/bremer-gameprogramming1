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
        
    }

    private void PlayButtonPressed()
    {
        // TODO: How to load in next level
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
