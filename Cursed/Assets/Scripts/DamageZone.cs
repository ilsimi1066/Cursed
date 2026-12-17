
using UnityEngine;

public class DamageZone : MonoBehaviour
{
    public CurseManager curseManager;
    public GameManager gameManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        curseManager.TakeDamage();
        gameManager.RespawnPlayer();
    }
}

