using UnityEngine;
using TMPro;

public class Keeper : MonoBehaviour
{
    public float speed = 3f;
    public float moveDistance = 4f;

    private bool isMoving = false;
    private Vector2 targetPosition;

    [SerializeField]public TextMeshProUGUI loseText;

    public GameObject Button;

    void Start()
    {
        Button.SetActive(false);
    }

    void Update()
    {
        // Press SPACE to move keeper randomly
        if (Input.GetKeyDown(KeyCode.Space) && !isMoving)
        {
            StartRandomMove();
        }

        // Move toward target position
        if (isMoving)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                targetPosition,
                speed * Time.deltaTime
            );

            if (Vector2.Distance(transform.position, targetPosition) < 0.01f)
            {
                isMoving = false;
            }
        }
    }

    void StartRandomMove()
    {
        int dir = Random.value > 0.5f ? 1 : -1;

        targetPosition = new Vector2(transform.position.x + (dir * moveDistance),transform.position.y);

        isMoving = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ball"))
        {
            Time.timeScale = 0f;
            loseText.text = "YOU LOSE!!";
            Button.SetActive(true);
        }
    }
}
