using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class CharacterPanelController : MonoBehaviour
{
    [Header("Manager References")]
    public MenuManager menuManager;

    [Header("Character Info & Stats")]
    public string charName;
    public string characterID;
    public int health; // Number of hearts to spawn
    public float speed;
    public float damage;
    public bool isUnlocked = true;

    [Header("Heart System UI")]
    public GameObject heartPrefab; // Heart image prefab
    public Transform heartContainer; // Empty GameObject with Horizontal Layout Group

    [Header("Numerical Stat UI")]
    public TextMeshProUGUI speedText; // Drag your Speed number text here
    public TextMeshProUGUI damageText; // Drag your Damage number text here
    public TextMeshProUGUI nameDisplay;

    [Header("UI Interaction Elements")]
    public GameObject lockedOverlay;
    public Button startRunButton;

    [Header("Scene Settings")]
    public int gameSceneIndex = 1;

    void OnEnable()
    {
        UpdateHeartDisplay();
        UpdateNumericalStats();
        UpdatePanelState();
    }

    private void UpdateHeartDisplay()
    {
        // Clear old hearts so they don't double up
        foreach (Transform child in heartContainer)
        {
            Destroy(child.gameObject);
        }

        // Spawn a heart image for every health point
        for (int i = 0; i < health; i++)
        {
            Instantiate(heartPrefab, heartContainer);
        }
    }

    private void UpdateNumericalStats()
    {
        if (nameDisplay != null) nameDisplay.text = charName;

        // Display stats as plain numbers (e.g., "Speed: 5.5")
        if (speedText != null) speedText.text = speed.ToString("F1");
        if (damageText != null) damageText.text = damage.ToString("F1");
    }

    private void UpdatePanelState()
    {
        // Check the Is Unlocked checkbox in Inspector
        if (lockedOverlay != null) lockedOverlay.SetActive(!isUnlocked);
        if (startRunButton != null) startRunButton.interactable = isUnlocked;
    }

    public void SelectCharacterAndStart()
    {
        if (startRunButton.interactable)
        {
            // Save data to the Bridge for the Forest scene
            CharacterDataBridge.SelectedCharacterID = characterID;
            CharacterDataBridge.Health = health;
            CharacterDataBridge.Speed = speed;
            CharacterDataBridge.Damage = damage;

            SceneManager.LoadScene(gameSceneIndex);
        }
    }
}