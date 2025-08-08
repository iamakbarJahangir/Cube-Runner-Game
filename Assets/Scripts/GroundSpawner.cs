using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages endless road generation using object pooling.
/// Spawns and reuses road prefabs as the player moves forward.
/// </summary>
public class RoadManager : MonoBehaviour
{
    [Header("Player Reference")]
    public Transform player;

    [Header("Road Prefabs")]
    public GameObject roadPrefab;       // The road segment to instantiate
    public GameObject defRoad;          // The initial road in the scene

    [Header("Road Pooling Settings")]
    public int poolSize = 10;           // Number of road segments to pool
    public float roadLength = 45f;      // Length of each road segment

    // Internal variables
    private List<GameObject> roadPool = new();   // Object pool for road segments
    private float roadPositionZ;                 // Starting Z position for spawning roads
    private float spawnZ = 0f;                   // Z position for the next road spawn
    private int currentIndex = 0;                // Current index in the road pool

    /// <summary>
    /// Initializes the road pool and positions them in sequence.
    /// </summary>
    void Start()
    {
        // Start spawning after the default road
        roadPositionZ = defRoad.transform.position.z + roadLength;

        for (int i = 0; i < poolSize; i++)
        {
            Vector3 spawnPosition = new Vector3(0, 0, roadPositionZ + i * roadLength);
            GameObject road = Instantiate(roadPrefab, spawnPosition, Quaternion.identity);
            roadPool.Add(road);
            spawnZ = i * roadLength;
        }
    }

    /// <summary>
    /// Continuously checks if it's time to move a road piece forward.
    /// </summary>
    void Update()
    {
        if (player.position.z > spawnZ - (poolSize * roadLength / 2))
        {
            MoveRoad();
        }
    }

    /// <summary>
    /// Moves the oldest road piece to the front and reactivates its coins.
    /// </summary>
    void MoveRoad()
    {
        GameObject road = roadPool[currentIndex];

        // Move to new Z position
        spawnZ += roadLength;
        road.transform.position = new Vector3(0, 0, spawnZ);

        // Reactivate coin objects in the segment
        foreach (Transform child in road.transform)
        {
            if (child.CompareTag("Coin"))
                child.gameObject.SetActive(true);
        }

        // Move to next index, wrap if needed
        currentIndex++;
        if (currentIndex >= poolSize)
            currentIndex = 0;
    }
}
