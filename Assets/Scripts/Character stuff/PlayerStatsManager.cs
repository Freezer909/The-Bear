using UnityEngine;
using System.Collections.Generic;

public class PlayerStatsManager : MonoBehaviour
{
    [Header("Current Run Stats")]
    public float currentSpeed;
    public float currentDamage;
    public int currentHealth;

    [Header("In-Game Heart UI")]
    public GameObject heartPrefab;
    public Transform heartContainer;

    void Awake() // Awake is more reliable for initialization than Start
    {
        // 1. Pull the data that was saved in the Menu
        currentSpeed = CharacterDataBridge.Speed;
        currentDamage = CharacterDataBridge.Damage;
        currentHealth = CharacterDataBridge.Health;

        // 2. Find the PlayerController and force the speed to match
        PlayerController pc = GetComponent<PlayerController>();
        if (pc != null)
        {
            pc.speed = currentSpeed;
        }

        // 3. Draw the hearts in the HUD
        UpdateHeartUI();
    }

    void UpdateHeartUI()
    {
        // Search for the HUD container if it wasn't assigned (needed for Prefabs)
        if (heartContainer == null)
        {
            GameObject foundContainer = GameObject.Find("InGameHeartContainer");
            if (foundContainer != null) heartContainer = foundContainer.transform;
        }

        if (heartContainer == null) return;

        // Clear and redraw hearts
        foreach (Transform child in heartContainer) Destroy(child.gameObject);

        for (int i = 0; i < currentHealth; i++)
        {
            Instantiate(heartPrefab, heartContainer);
        }
    }
}