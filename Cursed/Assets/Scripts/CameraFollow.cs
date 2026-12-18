
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(0, 0, -10);

    [Header("Camera Look Ahead")]
    public float lookAheadDistance = 2f;

    private float currentLookAhead = 0f;
    private float lastPlayerX;

    void Start()
    {
        lastPlayerX = target.position.x;
    }

    void LateUpdate()
    {
        float movement = target.position.x - lastPlayerX;

        if (movement > 0.01f)
            currentLookAhead = lookAheadDistance;
        else if (movement < -0.01f)
            currentLookAhead = -lookAheadDistance;

        lastPlayerX = target.position.x;

        Vector3 desiredPosition = target.position + offset;
        desiredPosition.x += currentLookAhead;

        Vector3 smoothedPosition = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );

        transform.position = smoothedPosition;
    }
}
