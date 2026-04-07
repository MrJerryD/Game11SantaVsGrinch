using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    public static bool IsGameStarted = false;
    public void PlayGame()
    {
        IsGameStarted = true;
        SceneManager.LoadScene("Game");
        // Debug.Log("Start Game");
    }

    public void ExitGame()
    {
        Application.Quit();
        // Debug.Log("Exit Game");
    }

    public void loadMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
