using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void OnPlayerCaught()
    {
        Debug.Log("Caught!");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnGoalReached()
    {
        Debug.Log("Goal!");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
