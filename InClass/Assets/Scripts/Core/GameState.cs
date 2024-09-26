using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameState : MonoBehaviour
{
    // Static (global) reference to the single extant instance of the object
    // Belongs to the class rather than any instance of our class
    private static GameState _instance;

    // Public property to access our Singleton _instance
    // Properties are like wrappers around variables that control how we get and set them
    // Allow us to easily write custom getters and setters
    // This allows us to get the Singleton instance but not change it
    // Reference with GameState.Instance.DoThing();
    public static GameState Instance
    {
        get { return _instance; }
    }


    private void Awake()
    {
        #region Singleton

        // If an instance of the object doesn't already exist...
        if (_instance == null)
        {
            // Make this object the one that _instance points to
            _instance = this;

            // Marks an object as something Unity should keep separately from our scenes
            // We want it to persist between scenes, so don't destroy it when we load a new scene please
            DontDestroyOnLoad(gameObject);
        }
        else // Otherwise, if an instance of the object DOES already exist, and it's not this one...
        {
            // Destroy this object, it should not exist (there can only be one)
            Destroy(gameObject);
        }
        #endregion
    }
}
