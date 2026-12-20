
using UnityEngine;
using System.Collections;

public class InvertedControlsUI : MonoBehaviour
{
    public GameObject invertedControlsPanel;
    public PlayerMovement player;
    public float displayDuration = 3f;

    private bool previousState;
    private Coroutine hideCoroutine;

    void Start()
    {
        invertedControlsPanel.SetActive(false);
        previousState = player.controlsInverted;
    }

    void Update()
    {
        if (player.controlsInverted && !previousState)
        {
            ShowMessage();
        }

        previousState = player.controlsInverted;
    }

    void ShowMessage()
    {
        invertedControlsPanel.SetActive(true);

        if (hideCoroutine != null)
            StopCoroutine(hideCoroutine);

        hideCoroutine = StartCoroutine(HideMessage());
    }

    IEnumerator HideMessage()
    {
        yield return new WaitForSeconds(displayDuration);

        invertedControlsPanel.SetActive(false);
        hideCoroutine = null;
    }
}
