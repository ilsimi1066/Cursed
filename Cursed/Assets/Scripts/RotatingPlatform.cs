
using UnityEngine;
using System.Collections;

public class RotatingPlatform : MonoBehaviour
{
    public float rotationAngle = 90f;
    public float rotationSpeed = 90f;
    public float waitTime = 1.5f;

    private Rigidbody2D rb;
    private float startAngle;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startAngle = rb.rotation;

        StartCoroutine(RotatePlatform());
    }

    IEnumerator RotatePlatform()
    {
        while (true)
        {
            yield return RotateTo(startAngle + rotationAngle);

            yield return new WaitForSeconds(waitTime);

            yield return RotateTo(startAngle);

            yield return new WaitForSeconds(waitTime);
        }
    }

    IEnumerator RotateTo(float targetAngle)
    {
        while (Mathf.Abs(Mathf.DeltaAngle(rb.rotation, targetAngle)) > 0.5f)
        {
            float newAngle = Mathf.MoveTowardsAngle(
                rb.rotation,
                targetAngle,
                rotationSpeed * Time.fixedDeltaTime
            );

            rb.MoveRotation(newAngle);

            yield return new WaitForFixedUpdate();
        }

        rb.MoveRotation(targetAngle);
    }
}

