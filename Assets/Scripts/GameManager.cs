using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public void RestartGame()
    {
        Debug.Log("Game restarted");
        
        // restart current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        // reset time
        Time.timeScale = 1f;
    }
}
