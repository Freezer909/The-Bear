using UnityEngine;

public class CameraMover : MonoBehaviour
{
    public float speed = 3f;
    private Vector3 targetPos;

    void Start()
    {
        targetPos = transform.position;
    }

    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * speed);
    }

    public void MoveTo(Vector3 pos)
    {
        targetPos = pos;
    }
}
