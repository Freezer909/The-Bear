using System.Collections.Generic;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    [Header("Room Prefabs")]
    public GameObject startRoomPrefab;
    public GameObject masterRoomPrefab;

    [Header("Bridge Prefabs")]
    public GameObject bridgeHorizontalPrefab;
    public GameObject bridgeVerticalPrefab;

    [Header("Dimensions (MUST MATCH ART EXACTLY)")]
    public float roomWidth = 23f;  // Visual width of your room
    public float roomHeight = 17f; // Visual height of your room
    public float corridorLength = 6f; // EXACT length of your bridge sprite

    [Header("Generation")]
    public int totalRooms = 10;

    private HashSet<Vector2Int> occupiedCoords = new HashSet<Vector2Int>();

    void Start()
    {
        GenerateDungeon();
    }

    void GenerateDungeon()
    {
        // 1. Clear old data to prevent "Ghost" rooms if you restart
        occupiedCoords.Clear();

        Vector2Int currentPos = Vector2Int.zero;
        occupiedCoords.Add(currentPos);

        while (occupiedCoords.Count < totalRooms)
        {
            Vector2Int nextDir = GetRandomDirection();
            Vector2Int newPos = currentPos + nextDir;

            // Standard Random Walk
            if (!occupiedCoords.Contains(newPos))
            {
                occupiedCoords.Add(newPos);
                currentPos = newPos;
            }
        }

        foreach (Vector2Int coord in occupiedCoords)
        {
            SpawnRoom(coord);
        }
    }

    void SpawnRoom(Vector2Int coord)
    {
        // STEP CALCULATION: Room Size + Bridge Size = Distance to next center
        float xStep = roomWidth + corridorLength;
        float yStep = roomHeight + corridorLength;

        // Calculate exact world position based on these steps
        float xPos = coord.x * xStep;
        float yPos = coord.y * yStep;
        Vector3 worldPos = new Vector3(xPos, yPos, 0);

        // Decide which room to spawn
        GameObject prefabToUse = (coord == Vector2Int.zero) ? startRoomPrefab : masterRoomPrefab;
        GameObject newRoom = Instantiate(prefabToUse, worldPos, Quaternion.identity);

        // Name it for easier debugging in Hierarchy
        newRoom.name = $"Room_{coord.x}_{coord.y}";

        // Handle Neighbors and Bridges
        RoomController rc = newRoom.GetComponent<RoomController>();
        if (rc != null)
        {
            bool hasUp = occupiedCoords.Contains(coord + Vector2Int.up);
            bool hasDown = occupiedCoords.Contains(coord + Vector2Int.down);
            bool hasLeft = occupiedCoords.Contains(coord + Vector2Int.left);
            bool hasRight = occupiedCoords.Contains(coord + Vector2Int.right);

            rc.SetupDoors(hasUp, hasDown, hasLeft, hasRight);

            // ONLY spawn bridges for Up and Right to avoid duplicates
            // Pass the FULL step distance to the bridge spawner
            if (hasRight) SpawnBridge(worldPos, "Horizontal", xStep);
            if (hasUp) SpawnBridge(worldPos, "Vertical", yStep);
        }
    }

    void SpawnBridge(Vector3 roomPos, string direction, float fullStepSize)
    {
        Vector3 bridgePos = roomPos;

        if (direction == "Horizontal")
        {
            // Position is RoomCenter + Half the total step
            bridgePos.x += fullStepSize / 2f;
            Instantiate(bridgeHorizontalPrefab, bridgePos, Quaternion.identity);
        }
        else
        {
            bridgePos.y += fullStepSize / 2f;
            Instantiate(bridgeVerticalPrefab, bridgePos, Quaternion.identity);
        }
    }

   

    Vector2Int GetRandomDirection()
    {
        int choice = Random.Range(0, 4);
        switch (choice)
        {
            case 0: return Vector2Int.up;
            case 1: return Vector2Int.down;
            case 2: return Vector2Int.left;
            case 3: return Vector2Int.right;
            default: return Vector2Int.zero;
        }
    }
}