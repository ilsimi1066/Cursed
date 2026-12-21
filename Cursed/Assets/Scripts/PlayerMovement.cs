
using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float airMoveSpeed = 3f;

    [Header("Jump")]
    public float jumpForce = 10f;
    public float jumpCutMultiplier = 0.5f;

    [Header("Dash")]
    public float dashSpeed = 15f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 0.8f;

    private bool isDashing = false;
    private float dashDirection;
    private float dashCooldownTimer;
    private float facingDirection = 1f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public Vector2 groundCheckSize = new Vector2(0.8f, 0.1f);
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private float moveInput;

    [Header("Curses")]
    public bool controlsInverted = false;
    public bool alteredGravity = false;
    public float alteredGravityScale = 4;
    public bool increasedJump = false;
    public float increasedJumpMultiplier = 1.5f;
    public bool movementLocked = false;

    private float normalJumpForce;
    private float normalGravityScale;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        normalGravityScale = rb.gravityScale;
        normalJumpForce = jumpForce;
    }

    void Update()
    {
        if (movementLocked)
        {
            moveInput = 0;
            return;
        }

        // Movimento orizzontale
        moveInput = Input.GetAxisRaw("Horizontal");

        if (controlsInverted)
            moveInput *= -1;

        // Memorizza la direzione effettiva del movimento
        if (moveInput != 0)
        {
            facingDirection = Mathf.Sign(moveInput);
        }

        // Salto aumentato
        if (increasedJump)
            jumpForce = normalJumpForce * increasedJumpMultiplier;
        else
            jumpForce = normalJumpForce;

        // Tasto del salto
        KeyCode jumpKey = controlsInverted
            ? KeyCode.S
            : KeyCode.Space;

        // Inizio del salto
        if (Input.GetKeyDown(jumpKey) && IsGrounded() && !isDashing)
        {
            Jump();
        }

        // Salto ad altezza variabile
        if (Input.GetKeyUp(jumpKey) && rb.linearVelocity.y > 0 && !isDashing)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                rb.linearVelocity.y * jumpCutMultiplier
            );
        }

        // Ricarica del dash
        if (dashCooldownTimer > 0)
        {
            dashCooldownTimer -= Time.deltaTime;
        }

        // Attivazione dash con Q
        if (Input.GetKeyDown(KeyCode.Q) &&
            !isDashing &&
            dashCooldownTimer <= 0)
        {
            StartCoroutine(Dash());
        }
    }

   void FixedUpdate()
{
    if (movementLocked)
    {
        rb.linearVelocity = Vector2.zero;
        return;
    }

    if (isDashing)
        return;

    // Gravità modificata
    if (alteredGravity)
    {
        if (rb.linearVelocity.y < 0)
            rb.gravityScale = alteredGravityScale;
        else
            rb.gravityScale = normalGravityScale;
    }
    else
    {
        rb.gravityScale = normalGravityScale;
    }

    bool grounded = IsGrounded();

    float currentSpeed = grounded
        ? moveSpeed
        : airMoveSpeed;

    rb.linearVelocity = new Vector2(
        moveInput * currentSpeed,
        rb.linearVelocity.y
    );
}

    void Jump()
    {
        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            jumpForce
        );
    }

    IEnumerator Dash()
    {
        isDashing = true;
        dashCooldownTimer = dashCooldown;

        dashDirection = facingDirection;

        float originalGravity = rb.gravityScale;

        rb.gravityScale = 0f;

        rb.linearVelocity = new Vector2(
            dashDirection * dashSpeed,
            0f
        );

        yield return new WaitForSeconds(dashDuration);

        rb.gravityScale = originalGravity;
        isDashing = false;
    }

    bool IsGrounded()
    {
        return Physics2D.OverlapBox(
            groundCheck.position,
            groundCheckSize,
            0f,
            groundLayer
        );
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;

            Gizmos.DrawWireCube(
                groundCheck.position,
                groundCheckSize
            );
        }
    }
}
