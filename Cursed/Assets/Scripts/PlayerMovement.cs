
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
public float airMoveSpeed = 3f;
    [Header("Jump")]
    public float jumpForce = 10f;
    public float jumpCutMultiplier = 0.5f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public Vector2 groundCheckSize = new Vector2(0.8f, 0.1f);
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private float moveInput;
    public bool controlsInverted = false;
    public bool alteredGravity = false;
public float alteredGravityScale = 1.5f;
public bool increasedJump = false;
public float increasedJumpMultiplier = 1f;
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
        moveInput = Input.GetAxisRaw("Horizontal");
        if (increasedJump)
{
    jumpForce = normalJumpForce * increasedJumpMultiplier;
}
else
{
    jumpForce = normalJumpForce;
}

if (controlsInverted)
{
    moveInput *= -1;
}
if (alteredGravity)
{
    rb.gravityScale = alteredGravityScale;
}
else
{
    rb.gravityScale = normalGravityScale;
}
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
{
    Jump();
}

if (Input.GetKeyUp(KeyCode.Space) && rb.linearVelocity.y > 0)
{
    rb.linearVelocity = new Vector2(
        rb.linearVelocity.x,
        rb.linearVelocity.y * jumpCutMultiplier
    );
}
    }

    void FixedUpdate()
{
    if (movementLocked)
    {
        rb.linearVelocity = Vector2.zero;
        return;
    }

    bool grounded = IsGrounded();

    float currentSpeed = grounded ? moveSpeed : airMoveSpeed;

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
