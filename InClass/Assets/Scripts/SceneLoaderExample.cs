using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // This allows us to call functions from SceneManager

public class SceneLoaderExample : MonoBehaviour
{
    // The scene that should be loaded
    [SerializeField] private string sceneToLoad = "TestScene";

    public void OnTriggerEnter2D(Collider2D collision)
    {
        // If the character entered the trigger
        if (collision.CompareTag("Player"))
        {
            // Load the target scene
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}
