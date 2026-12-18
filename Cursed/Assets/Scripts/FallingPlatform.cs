
using UnityEngine;
using System.Collections;

public class FallingPlatform : MonoBehaviour
{
    public float fallDelay = 1f;
    public float disappearDelay = 3f;
    public float respawnDelay = 2f;

    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Collider2D platformCollider;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private bool activated = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        platformCollider = GetComponent<Collider2D>();

        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !activated)
        {
            activated = true;
            StartCoroutine(Fall());
        }
    }

    IEnumerator Fall()
    {
        yield return new WaitForSeconds(fallDelay);

        rb.bodyType = RigidbodyType2D.Dynamic;

        yield return new WaitForSeconds(disappearDelay);

        sprite.enabled = false;
        platformCollider.enabled = false;

        yield return new WaitForSeconds(respawnDelay);

        transform.position = startPosition;
        transform.rotation = startRotation;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;

        sprite.enabled = true;
        platformCollider.enabled = true;

        activated = false;
    }
}
