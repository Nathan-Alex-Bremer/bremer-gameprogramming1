using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioPauser : MonoBehaviour
{

    private void Start()
    {
        // Define an empty anonymous lambda function whose definition is to just call PauseAudio(true),
        // to get around the system not liking it when you bring information along as a listener
        GameState.Instance.OnGamePaused.AddListener(() => PauseAudio(true));
        GameState.Instance.OnGameResumed.AddListener(() => PauseAudio(false));
    }
    public void PauseAudio(bool pause)
    {
        // Note: This static boolean pauses ALL AudioSources
        AudioListener.pause = pause;

        // If you want an audio source to be able to play sounds when paused (like pause menu UI sounds),
        // you can use "AudioSource.ignoreListenerPause = true;" to bypass this pause value
    }
}
