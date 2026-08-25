using UnityEngine;

public class RandomCubeRotation : MonoBehaviour
{
    public float rotationSpeed = 180f;

    private Vector3 rotationDirection;

    void Start()
    {
        // Pick a random rotation direction for each axis
        rotationDirection = new Vector3(
            Random.Range(-1f, 1f),
            Random.Range(-1f, 1f),
            Random.Range(-1f, 1f)
        ).normalized;
    }

    void Update()
    {
        transform.Rotate(
            rotationDirection * rotationSpeed * Time.deltaTime,
            Space.Self
        );
    }
}