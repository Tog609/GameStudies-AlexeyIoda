using UnityEngine;

public class TriggerPlatform : MonoBehaviour
{
    public DoorController door; // ссылка на DoorTilemap DoorController

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Echo"))
        {
            door.OpenDoor(); // только визуально открываем дверь
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Echo"))
            door.CloseDoor();
    }
}
