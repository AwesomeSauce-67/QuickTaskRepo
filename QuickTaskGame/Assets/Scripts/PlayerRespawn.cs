using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public Transform startingSpawnPoint;

    private Vector3 checkpointPosition;
    private Quaternion checkpointRotation;

    void Start()
    {
        checkpointPosition = startingSpawnPoint.position;
        checkpointRotation = startingSpawnPoint.rotation;
    }

    public void SetCheckpoint(Transform newCheckpoint)
    {
        checkpointPosition = newCheckpoint.position;
        checkpointRotation = newCheckpoint.rotation;

        Debug.Log("Checkpoint saved!");
    }

    public void Respawn()
    {
        transform.position = checkpointPosition;
        transform.rotation = checkpointRotation;

        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}