
using UnityEngine;
using System.Collections.Generic;

public class CurseManager : MonoBehaviour
{
    public PlayerMovement player;
    public CardUI cardUI;
    public ActiveCursesUI activeCursesUI;
public CurseFlash curseFlash;
    public int maxCurses = 3;

    private List<int> activeCurses = new List<int>();

    private bool waitingForChoice = false;
    
    public bool IsWaitingForChoice
{
    get { return waitingForChoice; }
}
    public void ResetCurses()
{
    activeCurses.Clear();
activeCursesUI.ResetSlots();
    waitingForChoice = false;

    player.controlsInverted = false;
    player.alteredGravity = false;
    player.increasedJump = false;

    Debug.Log("Maledizioni azzerate!");
}
public bool HasMaxCurses()
{
    return activeCurses.Count >= maxCurses;
}
public bool TakeDamage()
{
    if (activeCurses.Count >= maxCurses)
    {
        Debug.Log("giocatore morto");
        return true;
    }

    if (waitingForChoice)
        return false;

    if (activeCurses.Count == 0)
    {
        waitingForChoice = true;
        cardUI.ShowChoice();
    }
    else
    {
        DrawRandomCurse();
    }

    return false;
}

    public void ChooseCurse(int curseID)
    {
        if (!waitingForChoice)
            return;

        waitingForChoice = false;
        ApplyCurse(curseID);
       cardUI.HideCard(curseID);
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
    curseFlash.PlayFlash();

    string curseName = "";
    string curseDescription = "";

    switch (curseID)
    {
        case 0:
            player.controlsInverted = true;
            curseName = "CONTROLLI INVERTITI";
            curseDescription = "I comandi destra e sinistra sono invertiti.";
            break;

        case 1:
            player.alteredGravity = true;
            curseName = "GRAVITA ALTERATA";
            curseDescription = "La caduta del personaggio è più lenta.";
            break;

        case 2:
            player.increasedJump = true;
            curseName = "SALTO AUMENTATO";
            curseDescription = "Il personaggio può saltare più in alto.";
            break;
    }

    activeCursesUI.ShowCurse(curseID);

    Debug.Log("Maledizione applicata! Totale: " + activeCurses.Count);
}

}
