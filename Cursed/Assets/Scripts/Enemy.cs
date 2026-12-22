
using UnityEngine;

public class Enemy : LevelResettable
{
    [Header("Movement")]
    public float moveSpeed = 2f;
    public float moveDistance = 2f;

    [Header("Edge Check")]
    public Transform edgeCheck;
    public LayerMask groundLayer;
    public float checkDistance = 0.6f;

    private Vector3 startPosition;
    private int direction = 1;

    public override void SaveInitialState()
    {
        base.SaveInitialState();

        startPosition = transform.position;
        direction = 1;
    }

    protected override void OnReset()
    {
        direction = 1;
    }

    void Update()
    {
        if (transform.position.x >= startPosition.x + moveDistance)
        {
            direction = -1;
        }
        else if (transform.position.x <= startPosition.x - moveDistance)
        {
            direction = 1;
        }

        Vector2 checkPosition = new Vector2(
            transform.position.x + direction * 0.5f,
            transform.position.y - 0.45f
        );

        RaycastHit2D hit = Physics2D.Raycast(
            checkPosition,
            Vector2.down,
            checkDistance,
            groundLayer
        );

        if (hit.collider == null)
        {
            direction *= -1;
        }

        transform.Translate(
            Vector2.right * direction * moveSpeed * Time.deltaTime
        );
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        bool hitFromAbove = false;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y < -0.5f)
            {
                hitFromAbove = true;
                break;
            }
        }

        if (hitFromAbove)
        {
            // Disattiva il nemico invece di distruggerlo
            gameObject.SetActive(false);

            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x,
                    6f
                );
            }
        }
        else
        {
            GameManager gameManager = FindFirstObjectByType<GameManager>();
            gameManager.HandleDamage();
        }
    }
}
