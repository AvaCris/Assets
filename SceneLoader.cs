using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void GoToMainScreen(string sceneName)
    {
        Time.timeScale = 1f; // Ensures the game unpauses if you paused it on game over
        SceneManager.LoadScene(sceneName);
    }
}

