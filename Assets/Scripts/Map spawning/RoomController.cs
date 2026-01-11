using UnityEngine;

public class RoomController : MonoBehaviour
{
    [Header("Door GameObjects")]
    public GameObject doorUp;
    public GameObject doorDown;
    public GameObject doorLeft;
    public GameObject doorRight;

    [Header("Wall GameObjects")] // If no neighbor, show these instead
    public GameObject wallUp;
    public GameObject wallDown;
    public GameObject wallLeft;
    public GameObject wallRight;

    public void SetupDoors(bool up, bool down, bool left, bool right)
    {
        // If neighbor exists, enable the door. If not, enable the tree wall.
        doorUp.SetActive(up);
        wallUp.SetActive(!up);

        doorDown.SetActive(down);
        wallDown.SetActive(!down);

        doorLeft.SetActive(left);
        wallLeft.SetActive(!left);

        doorRight.SetActive(right);
        wallRight.SetActive(!right);
    }

    private bool roomActive = false;

    // This is called by Unity's physics engine
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Check if the object entering is the Player
        if (other.CompareTag("Player") && !roomActive)
        {
            LockRoom();
        }
    }

    public void LockRoom()
    {
        roomActive = true;

        // 2. Loop through all doors that are currently active
        if (doorUp.activeSelf) ToggleDoor(doorUp, true);
        if (doorDown.activeSelf) ToggleDoor(doorDown, true);
        if (doorLeft.activeSelf) ToggleDoor(doorLeft, true);
        if (doorRight.activeSelf) ToggleDoor(doorRight, true);

        Debug.Log("Room Locked! Battle Start!");
    }

    void ToggleDoor(GameObject doorObj, bool shouldLock)
    {
        Animator anim = doorObj.GetComponent<Animator>();
        if (anim != null)
        {
            anim.SetBool("isLocked", shouldLock); // Plays the closing animation
        }

        BoxCollider2D col = doorObj.GetComponent<BoxCollider2D>();
        if (col != null)
        {
            col.enabled = shouldLock; // Becomes a solid wall
        }
    }

}