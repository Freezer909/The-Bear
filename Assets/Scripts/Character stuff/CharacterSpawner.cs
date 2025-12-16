using UnityEngine;

public class CharacterSpawner : MonoBehaviour
{
    [Header("Character Prefabs")]
    public GameObject bearPrefab;
    public GameObject knightPrefab;

    [Header("Spawn Point")]
    public Transform spawnPoint; // Create an empty GameObject where player should appear

    void Start()
    {
        // Check the Bridge to see who was picked in the menu
        string selectedID = CharacterDataBridge.SelectedCharacterID;

        GameObject prefabToSpawn = null;

        // Compare the ID to your character names
        if (selectedID == "Bear")
        {
            prefabToSpawn = bearPrefab;
        }
        else if (selectedID == "Knight")
        {
            prefabToSpawn = knightPrefab;
        }

        // Spawn the character at the start of the level
        if (prefabToSpawn != null)
        {
            Instantiate(prefabToSpawn, spawnPoint.position, Quaternion.identity);
        }
        else
        {
            Debug.LogError("No character found for ID: " + selectedID);
        }
    }
}