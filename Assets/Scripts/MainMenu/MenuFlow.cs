using UnityEngine;

public class MenuFlow : MonoBehaviour
{
    public CameraMover cam;
    public Transform mainMenu;
    public Transform saveMenu;
    public Transform optionsMenu;

    // Called by PressAnyKeySprite when player presses a key
    public void StartMenu()
    {
        cam.MoveTo(saveMenu.position);
    }

    // Called when player selects a save slot
    public void SelectSaveFile()
    {
        cam.MoveTo(optionsMenu.position);
    }
}
