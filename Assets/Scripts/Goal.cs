using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Goal : MonoBehaviour
{
    [SerializeField]public TextMeshProUGUI scoreText;
    [SerializeField]public TextMeshProUGUI goalText;

    public AudioSource goalSound;
    public AudioSource cheerSound;

    public AudioClip goalClip;  
    public AudioClip cheerClip;

    public GameObject WinParticle;
    void Awake()
    {
        cheerSound.playOnAwake = true;
        WinParticle.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball"))
        {
            goalText.text = "GOAL!!";
            goalSound.PlayOneShot(goalClip);
            Invoke("Particle", 2f);
            GameManager.instance.AddGoal();
            Destroy(scoreText, 2f);
        }
    }
    void Particle()
    {
        WinParticle.SetActive(true);
    }

    void Update()
    {
        scoreText.text = GameManager.instance.goalCount.ToString();
    }
}