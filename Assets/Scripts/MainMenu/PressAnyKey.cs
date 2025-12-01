using UnityEngine;

public class PressAnyKey : MonoBehaviour
{
    public SpriteRenderer sr;   // Assign your "Press Any Key" sprite here
    public float blinkSpeed = 2f;

    private bool hasStarted = false;

    void Update()
    {
        // Blink sprite
        float a = (Mathf.Sin(Time.time * blinkSpeed) + 1f) / 2f; // 0 → 1
        Color c = sr.color;
        c.a = a;
        sr.color = c;

        // Detect key press
        if (!hasStarted && Input.anyKeyDown)
        {
            hasStarted = true;
            sr.gameObject.SetActive(false); // hide sprite

            // Tell MenuFlow to start menu
            MenuFlow menu = FindObjectOfType<MenuFlow>();
            if (menu != null)
                menu.StartMenu();
            else
                Debug.LogWarning("No MenuFlow found in scene!");
        }
    }
}
