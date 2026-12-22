
using UnityEngine;

public class DivineCheckpoint : MonoBehaviour
{
    public GameManager gameManager;

    private bool activated = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (activated)
            return;

        if (collision.CompareTag("Player"))
        {
            activated = true;

            gameManager.SetDivineCheckpoint(transform.position);

            // Il Divine Checkpoint scompare
            gameObject.SetActive(false);

            Debug.Log("Divine Checkpoint raccolto!");
        }
    }
}
