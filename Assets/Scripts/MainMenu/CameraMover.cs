using UnityEngine;

// Smoothly moves the camera towards a target position.
public class CameraMover : MonoBehaviour
{
    // The speed of the camera movement (can be adjusted by MenuFlow)
    public float speed = 3f;
    private Vector3 targetPos;

    void Start()
    {
        // Initialize target position to current position
        targetPos = transform.position;
    }

    void Update()
    {
        // Smooth interpolation towards the target position
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * speed);
    }

    // Public method to set a new target position
    public void MoveTo(Vector3 pos)
    {
        targetPos = pos;
    }
}