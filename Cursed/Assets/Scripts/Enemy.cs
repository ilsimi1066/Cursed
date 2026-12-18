
using UnityEngine;

public class Enemy : MonoBehaviour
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

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // Controllo della distanza percorsa
        if (transform.position.x >= startPosition.x + moveDistance)
        {
            direction = -1;
        }
        else if (transform.position.x <= startPosition.x - moveDistance)
        {
            direction = 1;
        }

        // Controllo del terreno davanti al nemico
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

        // Movimento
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
            Destroy(gameObject);

            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 6f);
        }
        else
        {
            GameManager gameManager = FindFirstObjectByType<GameManager>();
            gameManager.HandleDamage();
        }
    }
}
