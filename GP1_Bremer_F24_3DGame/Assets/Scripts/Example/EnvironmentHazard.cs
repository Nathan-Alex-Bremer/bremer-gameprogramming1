using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class EnvironmentHazard : MonoBehaviour
{
    // Component that sends a message to our Cinemachine Camera to apply camera shake
    [SerializeField] private CinemachineImpulseSource cinemachineImpulseSource;

    private void OnTriggerEnter(Collider other)
    {
        // If the character hit this environment hazard
        if (other.CompareTag("Player"))
        {
            // Activate our screen shake
            cinemachineImpulseSource.GenerateImpulse();

            // This would also be a good place to do things like:
            // - damage the player via GameManager
            // - play a sound on the environment hazard or character
            // - play a particle effect
            // - etc. More audiovisual feedback is better!
        }
    }
}
