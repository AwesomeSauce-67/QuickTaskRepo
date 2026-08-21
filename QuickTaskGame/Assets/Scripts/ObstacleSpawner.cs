using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public Transform spawnPoint;
    public float spawnInterval = 3f;

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnObstacle();
            timer = 0f;
        }
    }

    void SpawnObstacle()
    {
        if (obstaclePrefab == null || spawnPoint == null)
        {
            Debug.LogWarning("Obstacle Prefab or Spawn Point is missing!");
            return;
        }

        Instantiate(
            obstaclePrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );
    }
}