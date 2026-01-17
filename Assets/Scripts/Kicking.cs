using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Kicking : MonoBehaviour
{
    public float kickPower = 400f;
    public AimMover aimMover;            // drag AimCursor here
    public Collider2D goalAreaCollider;  // drag GoalArea collider here
    public bool isKicked { get; private set; } = false;

    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (isKicked) return;

        // Press space to kick
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // get aim position
            Vector2 aimPos = aimMover.GetPosition();

            // check if aim is inside goal area using OverlapPoint
            if (goalAreaCollider.OverlapPoint(aimPos))
            {
                Vector2 dir = (aimPos - (Vector2)transform.position).normalized;
                rb.AddForce(dir * kickPower, ForceMode2D.Impulse);
                isKicked = true;
            }
            else
            {
                // optional: feedback - not inside goal
                Debug.Log("Aim not inside goal area. Can't kick.");
            }
        }
    }

    // optional helper to reset ball from other scripts/UI
    public void ResetBall(Vector2 startPos)
    {
        isKicked = false;
        transform.position = startPos;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        transform.localScale = Vector3.one;
    }
}
