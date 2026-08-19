using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    private Rigidbody rb;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        // Get keyboard input
        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.sKey.isPressed)
            horizontal = -1f;

        if (Keyboard.current.wKey.isPressed)
            horizontal = 1f;

        if (Keyboard.current.dKey.isPressed)
            vertical = 1f;

        if (Keyboard.current.aKey.isPressed)
            vertical = -1f;

        // Movement relative to the player's rotation
        Vector3 movement =
            transform.right * horizontal +
            transform.forward * vertical;

        movement.Normalize();

        transform.position += movement * moveSpeed * Time.deltaTime;

        // Jump
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}