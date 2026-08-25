using UnityEngine;
using UnityEngine.InputSystem;

public class PairSwitcher : MonoBehaviour
{
    [Header("Pair 1 - 4 Objects")]
    public GameObject pair1Object1;
    public GameObject pair1Object2;
    public GameObject pair1Object3;
    public GameObject pair1Object4;

    [Header("Pair 2 - 4 Objects")]
    public GameObject pair2Object1;
    public GameObject pair2Object2;
    public GameObject pair2Object3;
    public GameObject pair2Object4;

    void Start()
    {
        // Start with Pair 1 active
        SetPair1Active();
    }

    void Update()
    {
        // Space activates Pair 2
        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            SetPair2Active();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // Touching Ground activates Pair 1
        if (collision.gameObject.CompareTag("Ground"))
        {
            SetPair1Active();
        }
    }

    void SetPair1Active()
    {
        pair1Object1.SetActive(true);
        pair1Object2.SetActive(true);
        pair1Object3.SetActive(true);
        pair1Object4.SetActive(true);

        pair2Object1.SetActive(false);
        pair2Object2.SetActive(false);
        pair2Object3.SetActive(false);
        pair2Object4.SetActive(false);
    }

    void SetPair2Active()
    {
        pair1Object1.SetActive(false);
        pair1Object2.SetActive(false);
        pair1Object3.SetActive(false);
        pair1Object4.SetActive(false);

        pair2Object1.SetActive(true);
        pair2Object2.SetActive(true);
        pair2Object3.SetActive(true);
        pair2Object4.SetActive(true);
    }
}