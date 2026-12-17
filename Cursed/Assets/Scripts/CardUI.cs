
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CardUI : MonoBehaviour
{
    public GameObject cardPanel;
    public TMP_Text cardName;
    public TMP_Text cardDescription;
    public PlayerMovement player;

    public Button[] cardButtons;

    private CurseManager curseManager;

    void Start()
    {
        curseManager = FindFirstObjectByType<CurseManager>();

        cardPanel.SetActive(false);

        for (int i = 0; i < cardButtons.Length; i++)
        {
            int curseID = i;
            cardButtons[i].onClick.AddListener(() =>
            {
                curseManager.ChooseCurse(curseID);
            });
        }
    }

    public void ShowChoice()
{
    cardPanel.SetActive(true);
    player.movementLocked = true;

    Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
    rb.constraints = RigidbodyConstraints2D.FreezeAll;

    cardName.gameObject.SetActive(false);
    cardDescription.gameObject.SetActive(false);

    for (int i = 0; i < cardButtons.Length; i++)
    {
        cardButtons[i].gameObject.SetActive(true);
    }
}

    public void HideCard()
    {
        cardPanel.SetActive(false);
        player.movementLocked = false;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }
}


