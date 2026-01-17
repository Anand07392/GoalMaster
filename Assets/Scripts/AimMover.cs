using UnityEngine;

public class AimMover : MonoBehaviour
{
    public float speed = 3f;
    public float leftLimit = -3f;
    public float rightLimit = 3f;
    private int dir = 1;

    void Start()
    {
        // random initial direction
        dir = Random.value > 0.5f ? 1 : -1;
    }

    void Update()
    {
        // move
        transform.Translate(Vector2.right * dir * speed * Time.deltaTime);

        // flip at limits
        if (transform.position.x >= rightLimit) dir = -1;
        if (transform.position.x <= leftLimit) dir = 1;
    }

    // Helper to check if this aim point is inside a collider (we'll use this in Kicker)
    public Vector2 GetPosition() => transform.position;
}
