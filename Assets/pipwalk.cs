using UnityEngine;

public class pipwalk : MonoBehaviour
{
    public float moveSpeed = 5f; // Adjust this to control the movement speed

    private Vector2 movement;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Get the movement input from the player
        movement.x = Input.GetAxisRaw("Horizontal"); // -1 for left, 1 for right
        movement.y = Input.GetAxisRaw("Vertical");   // -1 for down, 1 for up
    }

    void FixedUpdate()
    {
        // Move the player using Rigidbody2D for smooth movement
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
}
