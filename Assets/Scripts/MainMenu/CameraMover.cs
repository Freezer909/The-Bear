using UnityEngine;

// Smoothly moves the camera towards a target position, BUT locks the Z-axis.
public class CameraMover : MonoBehaviour
{
    public float speed = 3f;
    private Vector3 targetPos;
    private float fixedZ; // Variable to store the camera's correct Z depth

    void Start()
    {
        // 1. Remember the Z position the camera starts at (usually -10)
        fixedZ = transform.position.z;

        targetPos = transform.position;
    }

    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * speed);
    }

    public void MoveTo(Vector3 pos)
    {
        // 2. When setting the target, use the passed X and Y, 
        // but force the Z to be the original fixedZ.
        targetPos = new Vector3(pos.x, pos.y, fixedZ);
    }
}