using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BallRoll : MonoBehaviour
{
    public Rigidbody2D rb;
    public float rotationMultiplier = 30f;

    [Header("Slow-move scale")]
    public float slowMin = 0.2f;    // minimum speed considered "slow" (m/s)
    public float slowMax = 1.2f;    // above this not considered slow
    public float minScale = 0.8f;   // smallest scale
    public float scaleLerpSpeed = 3f;

    Vector3 originalScale;

    void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        originalScale = transform.localScale;
    }

    void Update()
    {
        // Visual rotation based on velocity (works for 2D visually)
        float rot = -rb.linearVelocity.x * rotationMultiplier * Time.deltaTime;
        transform.Rotate(0f, 0f, rot);

        // Determine forward speed along the ball->goal direction.
        // We'll use magnitude to judge "slow forward motion"
        float speed = rb.linearVelocity.magnitude;

        // If speed in [slowMin, slowMax], scale toward minScale; otherwise back to original
        float targetScaleFactor = 1f;
        if (speed > slowMin && speed <= slowMax)
            targetScaleFactor = minScale;
        else
            targetScaleFactor = 1f;

        Vector3 targetScale = originalScale * targetScaleFactor;
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * scaleLerpSpeed);
    }
}
