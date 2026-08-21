using UnityEngine;

public class MoveUpAndDown : MonoBehaviour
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
        float y = Mathf.Sin(Time.time * speed) * distance;

        transform.position = new Vector3(
            startPosition.x,
            startPosition.y + y,
            startPosition.z
        );
    }
}