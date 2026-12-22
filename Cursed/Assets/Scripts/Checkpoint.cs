
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public GameManager gameManager;

    private bool activated = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated)
            return;

        if (other.CompareTag("Player"))
        {
            gameManager.SetCheckpoint(transform.position);

            activated = true;

            Debug.Log("Checkpoint raggiunto!");
        }
    }
}
