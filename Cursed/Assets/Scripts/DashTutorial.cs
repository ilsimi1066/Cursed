
using UnityEngine;

public class DashTutorial : MonoBehaviour
{
    public GameObject tutorialText;

    private void Start()
    {
        tutorialText.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            tutorialText.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            tutorialText.SetActive(false);
        }
    }
}
