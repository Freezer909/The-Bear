using UnityEngine;

// Handles the "Press Any Key" blinking prompt and initiates the menu transition.
public class PressAnyKey : MonoBehaviour
{
    // Assign your "Press Any Key" SpriteRenderer here
    public SpriteRenderer sr;
    public float blinkSpeed = 2f;

    private bool hasStarted = false;

    void Update()
    {
        // Blink sprite alpha using a sine wave
        float a = (Mathf.Sin(Time.time * blinkSpeed) + 1f) / 2f; // Creates a smooth loop from 0 to 1
        Color c = sr.color;
        c.a = a;
        sr.color = c;

        // Detect key press
        if (!hasStarted && Input.anyKeyDown)
        {
            hasStarted = true;
            // Hide the "Press Any Key" prompt
            sr.gameObject.SetActive(false);

            // Tell MenuFlow to start the transition to the next menu screen
            MenuFlow menu = FindObjectOfType<MenuFlow>();
            if (menu != null)
            {
                // Calls the updated transition method
                menu.StartMenuTransition();
            }
            else
            {
                Debug.LogWarning("No MenuFlow found in scene! Please ensure a GameObject has the MenuFlow script attached.");
            }
        }
    }
}