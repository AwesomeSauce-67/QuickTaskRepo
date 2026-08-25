using UnityEngine;

public class EndGame : MonoBehaviour
{
    public GameObject objectToReveal;

    private bool activated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !activated)
        {
            activated = true;

            // Reveal the GameObject
            objectToReveal.SetActive(true);

            // Pause the game
            Time.timeScale = 0f;
        }
    }
}