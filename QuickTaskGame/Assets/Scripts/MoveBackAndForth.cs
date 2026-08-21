using UnityEngine;

public class MoveSideToSide : MonoBehaviour
{
    public float distance = 5f;
    public float speed = 2f;

    private Vector3 startPosition;
    private Vector3 previousPosition;
    private Rigidbody rb;

    void Start()
    {
        startPosition = transform.position;
        previousPosition = transform.position;
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float x = Mathf.Sin(Time.time * speed) * distance;

        Vector3 newPosition = new Vector3(
            startPosition.x + x,
            startPosition.y,
            startPosition.z
        );

        rb.MovePosition(newPosition);
    }
}