using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    [Header("Ball Movement Settings")]
    public float moveForce = 10f;

    private Rigidbody rb;

    private void Awake()
    {
        // Cache the Rigidbody component
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        // Get input from keyboard (WASD or Arrow Keys)
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Create a movement vector
        Vector3 movement = new Vector3(horizontal, 0f, vertical);

        // Apply force to move the ball
        rb.AddForce(movement * moveForce, ForceMode.Force);
    }
}