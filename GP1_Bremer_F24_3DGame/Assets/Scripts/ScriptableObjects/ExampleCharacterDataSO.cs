using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Allows us to create the scriptable object as an asset
[CreateAssetMenu(fileName = "ExampleCharacterData", menuName = "Character/CharacterData", order = 0)]
public class ExampleCharacterDataSO : ScriptableObject
{
    // The data for this character
    public string characterName = "DefaultName";
    public int numLives = 3;

    // Used to initialize an instance of this type
    public void Init(string name, int lives)
    {
        characterName = name;
        numLives = lives;
    }

    // Basically a copy constructor
    public void Init(ExampleCharacterDataSO data)
    {
        characterName = data.characterName;
        numLives = data.numLives;
    }

    public void takeDamage()
    {
        numLives -= 1;
        if (numLives <= 0)
        {
            Debug.Log($"{characterName} has died!");
        }
    }

    public void printCharacterData()
    {
        Debug.Log($"Character's name is {characterName} and they have {numLives} lives");
    }


}
