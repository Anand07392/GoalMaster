using UnityEngine;
using System.Collections;

public class GoalStopper : MonoBehaviour
{
    public Transform restingPoint;   // final position inside goal (optional)
    public float slowDuration = 1.2f;    // how quickly linear velocity dampens
    public float minRollSpeed = 0.05f;   // when to fully stop
    public float finalAngular = 10f;     // small spin to keep rolling look before stop

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // stop collisions affecting the ball while damping (optional)
                StartCoroutine(DampIntoRest(rb, other.transform));
            }
        }
    }

    IEnumerator DampIntoRest(Rigidbody2D rb, Transform ballTransform)
    {
        float t = 0f;
        Vector2 initialVel = rb.linearVelocity;
        float initialAng = rb.angularVelocity;

        // If user provided a resting point, we'll move the ball toward it while damping
        Vector3 startPos = ballTransform.position;
        Vector3 targetPos = restingPoint != null ? restingPoint.position : startPos;

        while (t < slowDuration)
        {
            t += Time.deltaTime;
            float alpha = t / slowDuration;

            // Linearly reduce velocity (keeps some rotation)
            rb.linearVelocity = Vector2.Lerp(initialVel, Vector2.zero, alpha);
            rb.angularVelocity = Mathf.Lerp(initialAng, finalAngular, alpha);

            // optionally move ball gently toward resting point so it rests inside goal
            ballTransform.position = Vector3.Lerp(startPos, targetPos, alpha);

            yield return null;
        }

        // Final snap: keep a tiny angular velocity to "roll in place" for a short moment
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = finalAngular;

        // wait until angular slows due to angular drag or timeout
        float wait = 0.6f;
        yield return new WaitForSeconds(wait);

        // fully stop rotation
        rb.angularVelocity = 0f;

        // optional: pin ball so it does not jitter: set body to kinematic to avoid tiny physics pushes
        rb.bodyType = RigidbodyType2D.Kinematic;
    }
}
