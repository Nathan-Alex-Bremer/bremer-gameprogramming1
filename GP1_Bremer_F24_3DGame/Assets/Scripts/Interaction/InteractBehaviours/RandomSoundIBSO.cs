using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "InteractBehaviours/RandomSound", fileName = "RandomSoundIBSO")]
public class RandomSoundIBSO : InteractBehaviourSO
{
    // The audio clips that we choose to play from at random
    [SerializeField] private List<AudioClip> audioClips = new List<AudioClip>();

    public override void Interact(CharacterInteractManager characterInteractManager, CharacterMovement character)
    {
        // Don't play a sound if there aren't any to play
        if (audioClips.Count ==  0)
        {
            Debug.LogWarning("No audio clips given in RandomSoundIBSO!");
            return;
        }

        // Pick a random audio clip to play
        int randomIndex = Random.Range(0, audioClips.Count);

        // Play our audio clip
        // Use the character's AudioSource to play our random clip, since our scriptable object doesn't exist in the scene
        // and thus needs a reference to some other object in the scene as a "jumping-off point"
        character.GetComponent<AudioSource>().PlayOneShot(audioClips[randomIndex]);
    }
}
