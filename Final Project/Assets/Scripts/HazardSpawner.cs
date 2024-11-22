using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HazardSpawner : MonoBehaviour
{
    [SerializeField] private GameObject dropPrefab = null; // The box prefab, set in the editor
    // [SerializeField] private int numBoxes = 3; // How many boxes to spawn
    // [SerializeField] private float spawnTime = 1f; // How much time to wait between each spawn
    [SerializeField] private float despawnDelayTime = 1f;
    [SerializeField] private float nextBoxWaitTime = 1f;

    private IEnumerator spawnerCoroutine; // A reference to our coroutine

    private List<GameObject> spawnedObjects; // A list containing references to all of our spawned boxes

    private void Start()
    {
        // Start the coroutine when the game begins
        spawnerCoroutine = SpawnDropObjects(despawnDelayTime, nextBoxWaitTime);
        StartCoroutine(spawnerCoroutine);
    }

    // Spawns boxCount boxes in random positions from (-5, -5) to (5, 5), spawnInterval seconds apart
    private IEnumerator SpawnDropObjects(float despawnDelayTime, float nextBoxWaitTime)
    {
        // Initialize our list of box references
        spawnedObjects = new List<GameObject>();

        while (true)
        {

            // Generate the box
            GameObject spawnedObject = Instantiate(dropPrefab, transform.position, Quaternion.identity); // Quaternion.identity is the equivalent of no rotation
            spawnedObjects.Add(spawnedObject); // Save a reference to the new box

            // Wait spawnInterval seconds before spawning the next box
            yield return new WaitForSeconds(despawnDelayTime);

            Debug.Log("All boxes spawned!");

            // For each box we spawned
            for (int i = 0; i < spawnedObjects.Count; i++)
            {
                // Destroy this box
                Destroy(spawnedObjects[i]);
            }

            spawnedObjects.Clear(); // Clear the list of references

            yield return new WaitForSeconds(nextBoxWaitTime);
        }

    }
}
