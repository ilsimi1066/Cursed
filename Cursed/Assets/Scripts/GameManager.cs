
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Transform player;
    public CurseManager curseManager;
    public LevelResetManager levelResetManager;
    public float fallLimit = -10f;

    private Vector3 respawnPosition;
    private Vector3 startPosition;
    private Vector3 divineCheckpointPosition;

    private bool hasDivineCheckpoint = false;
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

        if (hasDivineCheckpoint)
        {
            // Ripristina il mondo di gioco
            levelResetManager.ResetLevel();

            // Riporta il giocatore al Divine Checkpoint
            player.position = divineCheckpointPosition;

            ResetPlayerPhysics();
            StartCoroutine(UnlockDamage());

            Debug.Log("Morte definitiva: mondo resettato!");
        }
        else
        {
            respawnPosition = startPosition;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );

            Debug.Log("Morte! Livello completamente resettato.");
        }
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
        Debug.Log("Checkpoint normale raggiunto!");
    }

    public void SetDivineCheckpoint(Vector3 newPosition)
    {
        if (hasDivineCheckpoint)
            return;

        hasDivineCheckpoint = true;

        divineCheckpointPosition = newPosition;
        respawnPosition = newPosition;

        curseManager.ResetCurses();

        Debug.Log("Divine Checkpoint attivato!");
    }
}
