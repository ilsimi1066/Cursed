
using UnityEngine;
using System.Collections.Generic;

public class CurseManager : MonoBehaviour
{
    public PlayerMovement player;

    public int maxCurses = 3;

    private List<int> activeCurses = new List<int>();

 void Update()
 {
    if (Input.GetKeyDown(KeyCode.S))
{
    DrawCurse();
}
 }
public void DrawCurse()
{
    if (activeCurses.Count >= maxCurses)
        return;

    List<int> availableCurses = new List<int>();

    for (int i = 0; i < 3; i++)
    {
        if (!activeCurses.Contains(i))
        {
            availableCurses.Add(i);
        }
    }

    int randomIndex = Random.Range(0, availableCurses.Count);
    int selectedCurse = availableCurses[randomIndex];

    ApplyCurse(selectedCurse);

    Debug.Log("Carta pescata: " + selectedCurse);
}

    public void ApplyCurse(int curseID)
    {
        if (activeCurses.Count >= maxCurses)
            return;

        if (activeCurses.Contains(curseID))
            return;

        activeCurses.Add(curseID);

        switch (curseID)
        {
            case 0:
                player.controlsInverted = true;
                break;

            case 1:
                player.alteredGravity = true;
                break;

            case 2:
                player.increasedJump = true;
                break;
        }

        Debug.Log("Maledizione applicata! Totale: " + activeCurses.Count);
    }
}
