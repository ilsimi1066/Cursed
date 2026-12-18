
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Transform player;
    public CurseManager curseManager;
    public float fallLimit = -10f;

    private Vector3 respawnPosition;
    private Vector3 startPosition;

    private bool damageHandled = false;

    void Start()
    {
        startPosition = player.position;
        respawnPosition = player.position;
    }

    void Update()
    {
        if (player.position.y < fallLimit && !damageHandled)
        {
            HandleDamage();
        }
    }

    public void HandleDamage()
{
    if (damageHandled || curseManager.IsWaitingForChoice)
        return;

    damageHandled = true;

    bool playerDied = curseManager.TakeDamage();

    if (playerDied)
    {
        Die();
    }
    else
    {
        RespawnPlayer();
    }
}

    public void RespawnPlayer()
    {
        player.position = respawnPosition;

        ResetPlayerPhysics();
        StartCoroutine(UnlockDamage());
    }

    public void Die()
    {
        curseManager.ResetCurses();

        respawnPosition = startPosition;
        player.position = startPosition;

        ResetPlayerPhysics();
        StartCoroutine(UnlockDamage());
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Debug.Log("Morte! Livello completamente resettato.");
    }

    void ResetPlayerPhysics()
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }

    IEnumerator UnlockDamage()
    {
        yield return new WaitForSeconds(0.5f);
        damageHandled = false;
    }

    public void SetCheckpoint(Vector3 newPosition)
    {
        respawnPosition = newPosition;
    }
}
