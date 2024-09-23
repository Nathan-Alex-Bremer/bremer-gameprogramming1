using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HazardExample : MonoBehaviour
{
    [Tooltip("How much damage to deal to the character.")]
    [SerializeField] private int damageAmount = 1;

    // Called when some other valid collider moves into the trigger collider
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Something entered the trigger!");

        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("The character entered the trigger!");

            // Get a reference to the CharacterMovement component on the character object
            CharacterMovement character = collision.gameObject.GetComponent<CharacterMovement>();
            if (character != null) // Just a nice safeguard
            {
                character.Damage(damageAmount); // TODO: write Damage() function
            }
            
        }
    }
}
