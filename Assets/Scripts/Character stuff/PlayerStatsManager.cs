using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class PlayerStatsManager : MonoBehaviour
{
    public float currentSpeed;
    public float currentDamage;
    public int currentHealth;

    [Header("In-Game Heart UI")]
    public GameObject heartPrefab;
    public Transform heartContainer; // You'll need a Canvas in the Forest for this

    void Start()
    {
        // 1. Pull the stats from the Bridge
        currentSpeed = CharacterDataBridge.Speed;
        currentDamage = CharacterDataBridge.Damage;
        currentHealth = CharacterDataBridge.Health;

        // 2. Apply Speed to your Movement Script
        GetComponent<PlayerController>().speed = currentSpeed;

        // 3. Setup the Heart UI in the Forest
        UpdateHeartUI();
    }

    void UpdateHeartUI()
    {
        if (heartContainer == null) return;

        foreach (Transform child in heartContainer) Destroy(child.gameObject);

        for (int i = 0; i < currentHealth; i++)
        {
            Instantiate(heartPrefab, heartContainer);
        }
    }
}