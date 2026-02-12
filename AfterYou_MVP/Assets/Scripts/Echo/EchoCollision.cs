using UnityEngine;

public class EchoCollision : MonoBehaviour
{
    void Start()
    {
        // Находим игрока по тегу
        GameObject player = GameObject.FindWithTag("Player");
        Collider2D echoCollider = GetComponent<Collider2D>();

        if (echoCollider == null)
        {
            Debug.LogError("Echo has no 2D Collider! Please add a BoxCollider2D or CircleCollider2D.");
            return;
        }

        if (player != null)
        {
            Collider2D playerCollider = player.GetComponent<Collider2D>();
            if (playerCollider != null)
            {
                Physics2D.IgnoreCollision(echoCollider, playerCollider);
            }
            else
            {
                Debug.LogWarning("Player has no 2D Collider!");
            }
        }
        else
        {
            Debug.LogWarning("Player not found in the scene!");
        }
    }
}
