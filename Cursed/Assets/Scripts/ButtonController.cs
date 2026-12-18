
using UnityEngine;
using System.Collections;
public class ButtonController : MonoBehaviour
{
    public GameObject buttonUp;
    public GameObject buttonDown;
    public DoorController linkedDoor;

    [Header("Camera")]
    public CameraFollow cameraFollow;
    public Transform doorCameraPoint;
    public float cameraDuration = 2.5f;

    private bool pressed = false;

    private void OnTriggerEnter2D(Collider2D collision)
{
    if (pressed) return;

    if (collision.CompareTag("Player"))
    {
        pressed = true;

        buttonUp.SetActive(false);
        buttonDown.SetActive(true);

        Time.timeScale = 0f;

        cameraFollow.FocusOnDoor(doorCameraPoint, cameraDuration);

        StartCoroutine(OpenDoorDelayed());
    }
}

private IEnumerator OpenDoorDelayed()
{
    yield return new WaitForSecondsRealtime(1f);
    linkedDoor.OpenDoor();
}
}
