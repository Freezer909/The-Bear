using UnityEngine;

public class RoomData
{
    public Vector2Int gridPos;
    public  bool doorTop, doorBottom, doorLeft, doorRight;

    enum RoomType
    {
        Start,
        Combat,
        Boss,
        Item
    };
}
