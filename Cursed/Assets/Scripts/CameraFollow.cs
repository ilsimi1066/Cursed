
using UnityEngine;
using System.Collections;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(0, 0, -10);

    [Header("Camera Look Ahead")]
    public float lookAheadDistance = 2f;

    [Header("Camera Limits")]
    public float minY = 2f;

    private float currentLookAhead = 0f;
    private float lastPlayerX;

    private bool focusingOnDoor = false;
    private Coroutine focusCoroutine;

    void Start()
    {
        lastPlayerX = target.position.x;
    }

    void LateUpdate()
    {
        if (focusingOnDoor)
            return;

        float movement = target.position.x - lastPlayerX;

        if (movement > 0.01f)
            currentLookAhead = lookAheadDistance;
        else if (movement < -0.01f)
            currentLookAhead = -lookAheadDistance;

        lastPlayerX = target.position.x;

        Vector3 desiredPosition = target.position + offset;

        desiredPosition.x += currentLookAhead;

        // Limite verticale dinamico
        desiredPosition.y = target.position.y + offset.y + 2f;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );
    }

    public void FocusOnDoor(Transform doorPoint, float duration)
    {
        if (focusCoroutine != null)
            StopCoroutine(focusCoroutine);

        focusCoroutine = StartCoroutine(
            ShowDoor(doorPoint, duration)
        );
    }

    IEnumerator ShowDoor(Transform doorPoint, float duration)
    {
        focusingOnDoor = true;

        Vector3 destination = doorPoint.position + offset;

        while (Vector3.Distance(transform.position, destination) > 0.05f)
        {
            transform.position = Vector3.Lerp(
                transform.position,
                destination,
                smoothSpeed * Time.unscaledDeltaTime
            );

            yield return null;
        }

        transform.position = destination;

        yield return new WaitForSecondsRealtime(duration);

        focusingOnDoor = false;
        currentLookAhead = 0f;
        lastPlayerX = target.position.x;

        focusCoroutine = null;
        Time.timeScale = 1f;
    }
}
