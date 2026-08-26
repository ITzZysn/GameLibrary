using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuPac : MonoBehaviour
{
    public void NewGame()
    {
        SceneManager.LoadScene("Pacman");
        Time.timeScale = 1.0f;
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
