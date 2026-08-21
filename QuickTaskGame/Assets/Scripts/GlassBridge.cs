using UnityEngine;

public class GlassBridge : MonoBehaviour
{
    public GameObject[] leftPlatforms = new GameObject[5];
    public GameObject[] rightPlatforms = new GameObject[5];

    void Start()
    {
        for (int i = 0; i < 5; i++)
        {
            // Randomly choose the safe platform
            bool leftIsSafe = Random.value < 0.5f;

            BoxCollider leftCollider =
                leftPlatforms[i].GetComponent<BoxCollider>();

            BoxCollider rightCollider =
                rightPlatforms[i].GetComponent<BoxCollider>();

            if (leftIsSafe)
            {
                leftCollider.enabled = true;
                rightCollider.enabled = false;
            }
            else
            {
                leftCollider.enabled = false;
                rightCollider.enabled = true;
            }
        }
    }
}