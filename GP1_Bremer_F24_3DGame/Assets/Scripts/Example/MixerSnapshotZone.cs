using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor.Audio;
using UnityEngine.Audio;

public class MixerSnapshotZone : MonoBehaviour
{
    // The snapshot to switch to when we enter the zone
    [SerializeField] private AudioMixerSnapshot enterZoneSnapshot;

    // The snapshot to switch to when we exit the zone
    [SerializeField] private AudioMixerSnapshot exitZoneSnapshot;

    // The time to spend transitioning to the new snapshot
    [SerializeField] private float transitionTime = 0.25f;

    // The mixer whose parameter we'll be changing
    [SerializeField] private AudioMixer masterMixer;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SwitchAudioMixerSnapshot(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SwitchAudioMixerSnapshot(false);
        }
    }

    private void SwitchAudioMixerSnapshot(bool didEnter)
    {
        // If we entered the zone
        if (didEnter)
        {
            enterZoneSnapshot.TransitionTo(transitionTime);
            masterMixer.SetFloat("BGMVolume", -3f); // Logarithmic - 0 is playing at full volume, -3 is about -25%
        }
        else // If we exited the zone
        {
            exitZoneSnapshot.TransitionTo(transitionTime);
            masterMixer.SetFloat("BGMVolume", 0f); // Logarithmic - 0 is playing at full volume, -3 is about -25%
        }

        // Note: You can also use AudioMixer.TransitionToSnapshots() to transition to more than one snapshot
        // and blend between them with a given set of weights!
    }
}
