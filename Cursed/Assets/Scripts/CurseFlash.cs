
using UnityEngine;
using System.Collections;

public class CurseFlash : MonoBehaviour
{
    public GameObject flashPanel;
    public float duration = 0.2f;

    public void PlayFlash()
    {
        StopAllCoroutines();
        StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        flashPanel.SetActive(true);

        yield return new WaitForSeconds(duration);

        flashPanel.SetActive(false);
    }
}
