
using UnityEngine;

public abstract class LevelResettable : MonoBehaviour
{
    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private Vector3 initialScale;
    private bool initialActiveState;

    public virtual void SaveInitialState()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;
        initialScale = transform.localScale;
        initialActiveState = gameObject.activeSelf;
    }

    public virtual void ResetState()
    {
        transform.position = initialPosition;
        transform.rotation = initialRotation;
        transform.localScale = initialScale;

        OnReset();

        gameObject.SetActive(initialActiveState);
    }

    protected virtual void OnReset()
    {
    }
}

