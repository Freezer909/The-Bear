using UnityEngine;

public class SlideIn : MonoBehaviour
{
    public Vector3 offPos;
    public Vector3 onPos;
    public float speed = 5f;

    bool active = false;

    void Start()
    {
        transform.localPosition = offPos;
    }

    void Update()
    {
        if (active)
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, onPos, Time.deltaTime * speed);
        }
    }

    public void Activate()
    {
        active = true;
    }
}
