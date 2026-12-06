using UnityEngine;

public class Orc : MonoBehaviour
{
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.rotation = Quaternion.Euler(0, 90, 0); // Set the initial rotation to face the player
    }
}
