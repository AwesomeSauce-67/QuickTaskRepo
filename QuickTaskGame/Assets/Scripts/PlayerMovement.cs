using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    [Header("Jump Sound")]
    public AudioClip jumpSound;
    public float jumpVolume = 1f;

    private Rigidbody rb;
    private AudioSource audioSource;

    private int groundContacts = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        // Movement
        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.sKey.isPressed)
            horizontal = -1f;

        if (Keyboard.current.wKey.isPressed)
            horizontal = 1f;

        if (Keyboard.current.aKey.isPressed)
            vertical = 1f;

        if (Keyboard.current.dKey.isPressed)
            vertical = -1f;

        Vector3 movement =
            transform.right * horizontal +
            transform.forward * vertical;

        movement.Normalize();

        transform.position += movement * moveSpeed * Time.deltaTime;

        // Jump
        if (Keyboard.current.spaceKey.wasPressedThisFrame && groundContacts > 0)
        {
            // Clear downward velocity before jumping
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                0f,
                rb.linearVelocity.z
            );

            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            // Play jump sound
            if (jumpSound != null)
            {
                audioSource.PlayOneShot(jumpSound, jumpVolume);
            }

            groundContacts = 0;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            foreach (ContactPoint contact in collision.contacts)
            {
                // Make sure we're touching the top of the ground
                if (contact.normal.y > 0.5f)
                {
                    groundContacts++;
                    break;
                }
            }
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            foreach (ContactPoint contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    groundContacts = Mathf.Max(0, groundContacts - 1);
                    break;
                }
            }
        }
    }
}