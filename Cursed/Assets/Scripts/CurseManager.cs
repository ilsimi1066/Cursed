
using UnityEngine;
using System.Collections.Generic;

public class CurseManager : MonoBehaviour
{
    public PlayerMovement player;
    public CardUI cardUI;

    public int maxCurses = 3;

    private List<int> activeCurses = new List<int>();

    private bool waitingForChoice = false;

    public void TakeDamage()
    {
        if (activeCurses.Count >= maxCurses)
            return;

        if (waitingForChoice)
            return;

        if (activeCurses.Count == 0)
        {
            waitingForChoice = true;
            cardUI.ShowChoice();
        }
        else
        {
            DrawRandomCurse();
        }
    }

    public void ChooseCurse(int curseID)
    {
        if (!waitingForChoice)
            return;

        waitingForChoice = false;
        ApplyCurse(curseID);
        cardUI.HideCard();
    }

    void DrawRandomCurse()
    {
        List<int> availableCurses = new List<int>();

        for (int i = 0; i < 3; i++)
        {
            if (!activeCurses.Contains(i))
                availableCurses.Add(i);
        }

        if (availableCurses.Count == 0)
            return;

        int randomIndex = Random.Range(0, availableCurses.Count);
        int selectedCurse = availableCurses[randomIndex];

        ApplyCurse(selectedCurse);
    }

    void ApplyCurse(int curseID)
    {
        if (activeCurses.Count >= maxCurses || activeCurses.Contains(curseID))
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
