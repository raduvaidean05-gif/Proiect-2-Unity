using System.Collections;
using UnityEngine;

public class PlayerController2D : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 7f;

    [Header("Jump")]
    public float jumpForce = 12f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private float moveInput;
    private bool isGrounded;

    private Coroutine speedBoostCoroutine;

    public bool IsDead { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (IsDead) return;

        moveInput = Input.GetAxisRaw("Horizontal");

        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(
                groundCheck.position,
                groundCheckRadius,
                groundLayer
            );
        }

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayJump();
        }
    }

    void FixedUpdate()
    {
        if (IsDead) return;
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    // ===== MOARTE =====
    public void Die()
    {
        if (IsDead) return;

        IsDead = true;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayDeath();

        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;

        if (GameManager.Instance != null)
            GameManager.Instance.TriggerGameOver();
    }

    // ===== SPEED POWER-UP =====
    public void AddSpeedBoost(float extraSpeed, float duration)
    {
        if (IsDead) return;

        if (speedBoostCoroutine != null)
            StopCoroutine(speedBoostCoroutine);

        speedBoostCoroutine = StartCoroutine(SpeedBoostCoroutine(extraSpeed, duration));
    }

    private IEnumerator SpeedBoostCoroutine(float extraSpeed, float duration)
    {
        moveSpeed += extraSpeed;
        yield return new WaitForSeconds(duration);
        moveSpeed -= extraSpeed;
        speedBoostCoroutine = null;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}





