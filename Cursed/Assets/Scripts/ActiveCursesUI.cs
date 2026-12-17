
using UnityEngine;
using UnityEngine.UI;

public class ActiveCursesUI : MonoBehaviour
{
    public Image[] curseSlots;

    void Start()
    {
        ResetSlots();
    }

    public void ShowCurse(int curseID)
    {
        if (curseID < 0 || curseID >= curseSlots.Length)
            return;

        curseSlots[curseID].gameObject.SetActive(true);
    }

    public void ResetSlots()
    {
        foreach (Image slot in curseSlots)
        {
            slot.gameObject.SetActive(false);
        }
    }
}
