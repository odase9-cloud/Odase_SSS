
using UnityEngine;
using System.Collections;

public class PokeSpawner : MonoBehaviour
{
    public GameObject[] pokePrefabs;
    public Transform[] spawnPoints;

    public float startDelay;
    public float spawnInterval;
    public float spawnDuration;

    void Start()
    {
        StartCoroutine(SpawnEnemies());
    }

    IEnumerator SpawnEnemies()
    {
        // Wait before spawning begins.
        yield return new WaitForSeconds(startDelay);

        float elapsedTime = 0f;

        while (elapsedTime < spawnDuration)
        {
            // Choose a random Pokémon prefab.
            int randomIndex = Random.Range(0, pokePrefabs.Length);
            GameObject pokeToSpawn = pokePrefabs[randomIndex];

            // Choose a random spawn point.
            int randomSpawnIndex = Random.Range(0, spawnPoints.Length);
            Transform spawnPoint = spawnPoints[randomSpawnIndex];

            Instantiate(
                pokeToSpawn,
                spawnPoint.position,
                spawnPoint.rotation
            );

            // Wait until the next spawn.
            yield return new WaitForSeconds(spawnInterval);

            elapsedTime += spawnInterval;
        }

        Debug.Log("Pokémon spawning has finished!");
    }
}
