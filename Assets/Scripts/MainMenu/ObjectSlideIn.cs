using UnityEngine;

// This script moves the attached GameObject from an 'off' position
// to an 'on' position when the Activate() method is called.
public class SlideIn : MonoBehaviour
{
    // The position the object starts at (e.g., off-screen left/right)
    public Vector3 offPos;
    // The target position (e.g., centered on the screen)
    public Vector3 onPos;
    // Speed multiplier for the lerp movement.
    public float speed = 5f;

    private bool active = false;

    void Start()
    {
        // Set the initial position to the off-position
        transform.localPosition = offPos;
    }

    void Update()
    {
        if (active)
        {
            // Smoothly move towards the target position
            transform.localPosition = Vector3.Lerp(transform.localPosition, onPos, Time.deltaTime * speed);
        }
    }

    // Public method to start the slide-in animation
    public void Activate()
    {
        active = true;
    }
}