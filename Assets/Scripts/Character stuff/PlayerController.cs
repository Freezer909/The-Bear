using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed; // This will be overwritten by PlayerStatsManager
    public Rigidbody2D rb;

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal"); // GetAxisRaw is snappier for pixel art
        float vertical = Input.GetAxisRaw("Vertical");

        // Move the character using the speed provided by the Menu
        rb.linearVelocity = new Vector2(horizontal, vertical).normalized * speed;
    }
}