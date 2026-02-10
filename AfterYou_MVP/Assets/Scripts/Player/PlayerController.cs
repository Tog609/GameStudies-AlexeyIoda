using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 8f;
    public LayerMask groundLayer;
    public Transform groundCheck;

    private Rigidbody2D rb;
    private bool isGrounded;
    private bool wasGrounded;
    private bool canJump = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // движение
        float moveX = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(moveX * moveSpeed, rb.velocity.y);

        // проверка земли
        CheckGround();

        if (!wasGrounded && isGrounded)
            canJump = true;

        // прыжок
        if (Input.GetKeyDown(KeyCode.Space) && canJump && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            canJump = false;
        }

        wasGrounded = isGrounded;
    }

    void CheckGround()
    {
        float radius = 0.2f;
        Vector2 pos = (Vector2)groundCheck.position + Vector2.down * 0.1f;
        isGrounded = Physics2D.OverlapCircle(pos, radius, groundLayer);
    }
}
