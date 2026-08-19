using UnityEngine;

public class DeathPlane : MonoBehaviour
{
    public Transform respawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            RespawnPlayer(other.gameObject);
        }
    }

    void RespawnPlayer(GameObject player)
    {
        // Move player to the respawn point
        player.transform.position = respawnPoint.position;

        // Make the player right-side up
        player.transform.rotation = Quaternion.Euler(0f, respawnPoint.eulerAngles.y, 0f);

        // Reset Rigidbody velocity
        Rigidbody rb = player.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}