using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int goalCount = 0;   // This will never reset on retry

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // stays between scenes
        }
        else
        {
            Destroy(gameObject); // prevents duplicates
        }
    }

    public void AddGoal()
    {
        goalCount++;
        Debug.Log(goalCount);
    }

    public void Restart()
    {
        SceneManager.LoadScene(1);
        Time.timeScale = 1f;
    }
}
