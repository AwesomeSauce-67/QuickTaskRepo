using UnityEngine;

public class MoveBackAndForth : MonoBehaviour
{
    public float distance = 5f;
    public float speed = 2f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float x = Mathf.Sin(Time.time * speed) * distance;

        transform.position = new Vector3(
            startPosition.x + x,
            startPosition.y,
            startPosition.z
        );
    }
}