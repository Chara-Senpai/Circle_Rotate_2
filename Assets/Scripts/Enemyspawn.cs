using UnityEngine;

public class Enemyspawn : MonoBehaviour
{
   [Header("Spawnable Objects")]
    public GameObject[] spawnObjects;

    [Header("Spawn Settings")]
    public float spawnRadius = 5f;  
    public float spawnInterval = 1.5f;   
    public bool alternateSides = true;   

    private bool spawnLeft = true;
    

    void Start()
    {
        InvokeRepeating(nameof(SpawnFromSide), 0f, spawnInterval);
    }

    void SpawnFromSide()
    {
        if (spawnObjects.Length == 0) return;

        // Choose random prefab
        int randomIndex = Random.Range(0, spawnObjects.Length);
        GameObject prefab = spawnObjects[randomIndex];

        // Decide spawn side: left (-1) or right (+1)
        int side = alternateSides ? (spawnLeft ? -1 : 1) : (Random.value < 0.5f ? -1 : 1);
        spawnLeft = !spawnLeft;

        // Random vertical position inside the circle’s height range
        float randomY = Random.Range(-spawnRadius * 0.8f, spawnRadius * 0.8f);

        // Compute spawn position (left or right side)
        Vector3 spawnPos = new Vector3(side * spawnRadius, randomY, 0f) + transform.position;

        Instantiate(prefab, spawnPos, Quaternion.identity);
    }
}
