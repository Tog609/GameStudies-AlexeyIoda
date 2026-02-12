using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorToLevelSelect : MonoBehaviour
{
    public DoorController door; // ссылка на DoorController на этом же объекте
    public string levelSelectSceneName = "LevelSelect";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && door != null && door.isOpen)
        {
            SceneManager.LoadScene(levelSelectSceneName);
        }
    }
}
