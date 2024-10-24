using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExampleCharacter : MonoBehaviour
{
    // Reference to an existing SO data asset in our object
    [SerializeField] private ExampleCharacterDataSO characterDataSO;

    // For holding our copy of the data to freely change
    private ExampleCharacterDataSO dataInstance;

    // Printing and changing the data in our referenced SO
    private void Start()
    {
        // Print the data in the referenced SO
        characterDataSO.printCharacterData();

        // Make an instance (clone) of our SO data asset so we don't modify the original
        dataInstance = ScriptableObject.CreateInstance<ExampleCharacterDataSO>();
        // Initialize the object with the data we want
        dataInstance.Init(characterDataSO.characterName, characterDataSO.numLives);

        // Call the new instance's functions
        dataInstance.printCharacterData();
        dataInstance.takeDamage();
        dataInstance.printCharacterData();

        // The data of the reference should not have changed!
        characterDataSO.printCharacterData();
    }
}
