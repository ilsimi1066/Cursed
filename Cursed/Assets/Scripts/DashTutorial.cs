
using UnityEngine;
using System.Collections;

public class DashTutorial : MonoBehaviour
{
    public GameObject tutorialText;
    public float pauseDuration = 3f;

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            triggered = true;

            tutorialText.SetActive(true);

            Time.timeScale = 0f;

            StartCoroutine(ResumeGame());
        }
    }

    private IEnumerator ResumeGame()
    {
        yield return new WaitForSecondsRealtime(pauseDuration);

        Time.timeScale = 1f;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            tutorialText.SetActive(false);
        }
    }
}
