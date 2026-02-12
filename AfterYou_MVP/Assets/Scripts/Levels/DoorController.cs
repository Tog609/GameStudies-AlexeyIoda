using UnityEngine;
using UnityEngine.Tilemaps;

public class DoorController : MonoBehaviour
{
    public Tilemap doorTilemap;
    public TileBase closedDoorTile;
    public TileBase openDoorTile;
    public Vector3Int doorPosition;

    [HideInInspector] public bool isOpen = false;

    private TilemapCollider2D tilemapCollider;

    void Awake()
    {
        tilemapCollider = GetComponent<TilemapCollider2D>();
        if (tilemapCollider != null)
            tilemapCollider.isTrigger = true; // важно для OnTriggerEnter2D
    }

    public void OpenDoor()
    {
        doorTilemap.SetTile(doorPosition, openDoorTile);
        isOpen = true;
    }

    public void CloseDoor()
    {
        doorTilemap.SetTile(doorPosition, closedDoorTile);
        isOpen = false;
    }
}
