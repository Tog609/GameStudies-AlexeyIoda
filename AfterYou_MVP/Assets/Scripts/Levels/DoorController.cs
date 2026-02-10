using UnityEngine;
using UnityEngine.Tilemaps;

public class DoorController : MonoBehaviour
{
    public Tilemap doorTilemap;
    public TileBase closedDoorTile;
    public TileBase openDoorTile;
    public Vector3Int doorPosition;

    private TilemapCollider2D tilemapCollider;

    void Awake()
    {
        tilemapCollider = doorTilemap.GetComponent<TilemapCollider2D>();
    }

    public void OpenDoor()
    {
        doorTilemap.SetTile(doorPosition, openDoorTile);
        if (tilemapCollider != null) tilemapCollider.enabled = false;
    }

    public void CloseDoor()
    {
        doorTilemap.SetTile(doorPosition, closedDoorTile);
        if (tilemapCollider != null) tilemapCollider.enabled = true;
    }
}
