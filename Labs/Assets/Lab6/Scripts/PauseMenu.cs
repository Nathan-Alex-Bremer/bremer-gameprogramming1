using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PauseMenu : MonoBehaviour
{
    private VisualElement root;
    private Button resumeButton;
    private Button quitButton;

    private Lab6InputActions lab6InputActions;
    [SerializeField] private HUD hud;

    private bool isPaused = true; // Just here so the initial ResumeGame() fires properly

    private void Awake()
    {
        lab6InputActions = new Lab6InputActions();
    }

    private void OnEnable()
    {
        SubscribeInputActions();
        SwitchActionMap("Playing");
    }

    private void OnDisable()
    {
        UnsubscribeInputActions();
        SwitchActionMap();
    }

    private void Start()
    {
        root = GetComponent<UIDocument>().rootVisualElement;

        resumeButton = root.Q<Button>("resume-button");
        quitButton = root.Q<Button>("quit-button");

        resumeButton.clicked += ResumeButtonPressed;
        quitButton.clicked += QuitButtonPressed;

        ResumeGame();
    }

    private void OnDestroy()
    {
        resumeButton.clicked -= ResumeButtonPressed;
        quitButton.clicked -= QuitButtonPressed;
    }

    private void SubscribeInputActions()
    {
        lab6InputActions.Playing.TogglePause.performed += TogglePausePerformed;
        lab6InputActions.Paused.TogglePause.performed += TogglePausePerformed;

        lab6InputActions.Playing.AddHeart.performed += AddHeartActionPerformed;
        lab6InputActions.Playing.RemoveHeart.performed += RemoveHeartActionPerformed;

    }
    private void UnsubscribeInputActions()
    {
        lab6InputActions.Playing.TogglePause.performed -= TogglePausePerformed;
        lab6InputActions.Paused.TogglePause.performed -= TogglePausePerformed;

        lab6InputActions.Playing.AddHeart.performed -= AddHeartActionPerformed;
        lab6InputActions.Playing.RemoveHeart.performed -= RemoveHeartActionPerformed;

    }

    private void SwitchActionMap(string mapName = "")
    {
        // Disable all action maps
        lab6InputActions.Playing.Disable();
        lab6InputActions.Paused.Disable();

        // Enable only the action map we want
        switch (mapName)
        {
            case "Playing":
                // Enable the corresponding action map
                lab6InputActions.Playing.Enable();

                // Hide and lock the cursor
                UnityEngine.Cursor.visible = false;
                UnityEngine.Cursor.lockState = CursorLockMode.Locked;
                break;

            case "Paused":
                // Enable the corresponding action map
                lab6InputActions.Paused.Enable();

                // Show and unlock the cursor
                UnityEngine.Cursor.visible = true;
                UnityEngine.Cursor.lockState = CursorLockMode.None;
                break;

            default:

                // Show and unlock the cursor
                UnityEngine.Cursor.visible = true;
                UnityEngine.Cursor.lockState = CursorLockMode.None;
                break;
        }
    }

    private void ResumeButtonPressed()
    {
        SwitchActionMap("Playing");
        ResumeGame();
    }

    private void QuitButtonPressed()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private void TogglePausePerformed(InputAction.CallbackContext context)
    {
        if (isPaused)
        {
            SwitchActionMap("Playing");
            ResumeGame();
        }
        else
        {
            SwitchActionMap("Paused");
            PauseGame();
        }
    }

    private void PauseGame()
    {
        if (!isPaused)
        {
            Time.timeScale = 0f;
            root.style.visibility = Visibility.Visible;
            isPaused = true;
        }
        
    }

    private void ResumeGame()
    {
        if (isPaused)
        {
            Time.timeScale = 1f;
            root.style.visibility = Visibility.Hidden;
            isPaused = false;
        }
        
    }

    // HUD Functions

    private void AddHeartActionPerformed(InputAction.CallbackContext context)
    {
        hud.AddHeart();
    }

    private void RemoveHeartActionPerformed(InputAction.CallbackContext context)
    {
        hud.RemoveHeart();
    }
}
