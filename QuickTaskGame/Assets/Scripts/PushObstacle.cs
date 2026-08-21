using UnityEngine;

public class PushObstacle : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 5f;
    public float pushForce = 15f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody playerRb = collision.gameObject.GetComponent<Rigidbody>();

            if (playerRb != null)
            {
                Vector3 pushDirection = collision.transform.position - transform.position;
                pushDirection.y = 0f;
                pushDirection.Normalize();

                playerRb.AddForce(
                    pushDirection * pushForce,
                    ForceMode.Impulse
                );
            }
        }
    }
}