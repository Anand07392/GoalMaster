using UnityEngine;
using UnityEngine.SceneManagement;

public class BallReset : MonoBehaviour
{
    Vector2 startPos;
    Rigidbody2D rb;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos= transform.position;
        rb= GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    public void ResetBall()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
