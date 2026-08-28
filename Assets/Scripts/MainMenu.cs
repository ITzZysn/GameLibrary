using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartTetris()
    {
        SceneManager.LoadScene("Tetris");
        Time.timeScale = 1.0f;
    }

    public void StartSnake()
    {
        SceneManager.LoadScene("Snake");
        Time.timeScale = 1.0f;
    }

    public void StartFlappyBird()
    {
        SceneManager.LoadScene("FlappyBird");
        Time.timeScale = 1.0f;
    }

    public void StartPacman()
    {
        SceneManager.LoadScene("Pacman");
        Time.timeScale = 1.0f;
    }

    public void ExitLibrary()
    {
        Application.Quit();
        EditorApplication.isPlaying = false;
    }
}
