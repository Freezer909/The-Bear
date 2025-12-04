using UnityEngine;
using System.Collections; // Needed for Coroutines

// Manages the flow of the menu by controlling which UI elements are active
// and where the camera is positioned.
public class MenuFlow : MonoBehaviour
{
    [Header("Camera Control")]
    public CameraMover cam;
    public float cameraTransitionSpeed = 5f;
    // How long to wait for the camera to finish moving before allowing the next input (e.g., 0.5 seconds)
    public float transitionTime = 0.5f;

    // Flag to prevent input while the camera is moving
    private bool isTransitioning = false;

    [Header("Menu Positions (Transform References)")]
    // The initial screen position (Bears, Press Any Key)
    public Transform startScreenPos;
    // The screen showing Save Slot 1, 2, 3 (slide up from start screen)
    public Transform saveSelectPos;
    // The screen with the Main Options buttons (Start Game, Challenges, Options)
    public Transform mainOptionsPos;
    // The actual Options/Settings panel position
    public Transform optionsPanelPos;

    [Header("UI Canvas References")]
    // The canvas holding the "Press Any Key" prompt (or logo screen UI)
    public GameObject startUICanvas;
    // The canvas holding the save slot buttons
    public GameObject saveSelectUICanvas;
    // The canvas holding the Start Game, Challenges, and Options buttons
    public GameObject mainOptionsUICanvas;
    // The canvas for the detailed settings/options panel
    public GameObject optionsPanelUICanvas;


    [Header("Character Animation")]
    // The main character (e.g., sliding from left)
    public SlideIn mainBearSlider;
    // The normal bear (e.g., sliding from right)
    public SlideIn normalBearSlider;


    void Start()
    {
        // 1. Initialize Camera and start position
        if (cam != null)
        {
            cam.speed = cameraTransitionSpeed;
            cam.MoveTo(startScreenPos.position);
        }

        // 2. Start character slide-in animations
        if (mainBearSlider != null)
        {
            mainBearSlider.Activate();
        }
        if (normalBearSlider != null)
        {
            normalBearSlider.Activate();
        }

        // 3. Set initial canvas state (Only the Start Screen UI should be active)
        SwitchCanvas(startUICanvas);
    }

    // --- CANVAS MANAGEMENT HELPER ---
    // Deactivates all canvases except the one specified as the target.
    private void SwitchCanvas(GameObject targetCanvas)
    {
        GameObject[] allCanvases = {
            startUICanvas,
            saveSelectUICanvas,
            mainOptionsUICanvas,
            optionsPanelUICanvas
        };

        foreach (GameObject canvas in allCanvases)
        {
            if (canvas != null)
            {
                // Only activate the target canvas
                canvas.SetActive(canvas == targetCanvas);
            }
        }
    }

    // Coroutine to handle the movement and the lockout period
    IEnumerator TransitionToScreen(Transform targetPosition, GameObject targetCanvas)
    {
        isTransitioning = true;

        // 1. Start Camera Movement
        cam.MoveTo(targetPosition.position);

        // 2. Immediately switch the active canvas to the new one
        SwitchCanvas(targetCanvas);

        // 3. Wait for the transition time (allows camera movement to visually occur)
        yield return new WaitForSeconds(transitionTime);

        // 4. Unlock input
        isTransitioning = false;
    }


    // Called by PressAnyKey when the player presses a key 
    // Transition: Start Screen -> Save Select Screen (Sliding UP)
    public void StartMenuTransition()
    {
        if (isTransitioning) return;

        if (cam != null && saveSelectPos != null)
        {
            Debug.Log("Transitioning from Start Screen to Save Select Menu...");
            StartCoroutine(TransitionToScreen(saveSelectPos, saveSelectUICanvas));
        }
    }

    // Called after a save slot is selected (or Continue/New Game is pressed on Save Select)
    // Transition: Save Select Screen -> Main Options Menu (Sliding UP or RIGHT)
    public void SelectSaveFile()
    {
        if (isTransitioning) return;

        if (cam != null && mainOptionsPos != null)
        {
            Debug.Log("Save file selected. Moving to Main Options Menu...");
            StartCoroutine(TransitionToScreen(mainOptionsPos, mainOptionsUICanvas));
        }
    }

    // Example navigation method to open the settings panel from Main Options
    // Transition: Main Options -> Options Panel (e.g., sliding to the right)
    public void OpenOptionsPanel()
    {
        if (isTransitioning) return;

        if (cam != null && optionsPanelPos != null)
        {
            Debug.Log("Moving to Options/Settings Panel...");
            StartCoroutine(TransitionToScreen(optionsPanelPos, optionsPanelUICanvas));
        }
    }

    // New method to go back from the Options Panel to the Main Options
    // Transition: Options Panel -> Main Options (Sliding LEFT/Down)
    public void CloseOptionsPanel()
    {
        if (isTransitioning) return;

        if (cam != null && mainOptionsPos != null)
        {
            Debug.Log("Closing Options Panel, returning to Main Options Menu...");
            StartCoroutine(TransitionToScreen(mainOptionsPos, mainOptionsUICanvas));
        }
    }
}