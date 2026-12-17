
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Transform player;
    public float fallLimit = -10f;

    private Vector3 respawnPosition;

    void Start()
    {
        respawnPosition = player.position;
    }

    void Update()
    {
        if (player.position.y < fallLimit)
        {
            RespawnPlayer();
        }
    }

    public void RespawnPlayer()
    {
        player.position = respawnPosition;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    public void SetCheckpoint(Vector3 newPosition)
    {
        respawnPosition = newPosition;
    }
}
