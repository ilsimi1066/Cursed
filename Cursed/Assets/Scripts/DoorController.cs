
using UnityEngine;

public class DoorController : LevelResettable
{
    private Collider2D doorCollider;
    private SpriteRenderer spriteRenderer;

    private bool initialColliderState;
    private bool initialSpriteState;

    void Awake()
    {
        doorCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public override void SaveInitialState()
    {
        base.SaveInitialState();

        initialColliderState = doorCollider.enabled;
        initialSpriteState = spriteRenderer.enabled;
    }

    protected override void OnReset()
    {
        doorCollider.enabled = initialColliderState;
        spriteRenderer.enabled = initialSpriteState;
    }

    public void OpenDoor()
    {
        doorCollider.enabled = false;
        spriteRenderer.enabled = false;
    }
}
