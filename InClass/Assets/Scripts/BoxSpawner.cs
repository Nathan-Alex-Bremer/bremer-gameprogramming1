using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxSpawner : MonoBehaviour
{
    [SerializeField] private GameObject boxPrefab = null; // The box prefab, set in the editor
    [SerializeField] private int numBoxes = 3; // How many boxes to spawn
    [SerializeField] private float spawnTime = 1f; // How much time to wait between each spawn

    private IEnumerator spawnerCoroutine; // A reference to our coroutine

    private List<GameObject> spawnedBoxes; // A list containing references to all of our spawned boxes

    private void Start()
    {
        // Start the coroutine when the game begins
        spawnerCoroutine = SpawnBoxes(numBoxes, spawnTime);
        StartCoroutine(spawnerCoroutine);
    }

    // Spawns boxCount boxes in random positions from (-5, -5) to (5, 5), spawnInterval seconds apart
    private IEnumerator SpawnBoxes(int boxCount, float spawnInterval)
    {
        // Initialize our list of box references
        spawnedBoxes = new List<GameObject>();

        // For each box we want to spawn
        for (int i = 0; i < boxCount; i++)
        {
            // Pick a random location to spawn the box in
            Vector3 randomPosition = new Vector3(Random.Range(-5f, 5f), Random.Range(-5f, 5f), 0);

            // Generate the box
            GameObject spawnedBox = Instantiate(boxPrefab, randomPosition, Quaternion.identity); // Quaternion.identity is the equivalent of no rotation
            spawnedBoxes.Add(spawnedBox); // Save a reference to the new box

            // Wait spawnInterval seconds before spawning the next box
            yield return new WaitForSeconds(spawnInterval);
        }

        Debug.Log("All boxes spawned!");

        // For each box we spawned
        for (int i = 0; i < spawnedBoxes.Count; i++) {
            // Destroy this box
            Destroy(spawnedBoxes[i]);
        }

        spawnedBoxes.Clear(); // Clear the list of references

        // This coroutine is done executing
        spawnerCoroutine = null;

    }
}
