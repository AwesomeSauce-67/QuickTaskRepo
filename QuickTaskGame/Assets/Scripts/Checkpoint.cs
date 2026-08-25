using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public Transform spawnPoint;

    [Header("Celebration Cubes")]
    public GameObject cubePrefab;
    public float explosionForce = 8f;
    public float cubeLifetime = 3f;

    private bool activated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !activated)
        {
            activated = true;

            // Save checkpoint
            PlayerRespawn player = other.GetComponent<PlayerRespawn>();

            if (player != null)
            {
                player.SetCheckpoint(spawnPoint);
            }

            // Spawn and explode the cubes
            SpawnExplosionCubes();
        }
    }

    void SpawnExplosionCubes()
    {
        for (int i = 0; i < 4; i++)
        {
            GameObject cube = Instantiate(
                cubePrefab,
                transform.position,
                Quaternion.identity
            );

            // Disable collisions
            Collider cubeCollider = cube.GetComponent<Collider>();

            if (cubeCollider != null)
            {
                cubeCollider.enabled = false;
            }

            // Add Rigidbody
            Rigidbody rb = cube.GetComponent<Rigidbody>();

            if (rb == null)
            {
                rb = cube.AddComponent<Rigidbody>();
            }

            rb.useGravity = false;

            // Random outward direction
            Vector3 direction = Random.onUnitSphere;

            // Make sure some of the explosion goes upward
            direction.y = Mathf.Abs(direction.y);

            rb.AddForce(direction * explosionForce, ForceMode.Impulse);

            // Delete after a few seconds
            Destroy(cube, cubeLifetime);
        }
    }
}