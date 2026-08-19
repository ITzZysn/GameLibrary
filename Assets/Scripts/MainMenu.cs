using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartTetris()
    {
        SceneManager.LoadScene("Tetris");
    }

    public void StartSnake()
    {
        SceneManager.LoadScene("Snake");
    }

    public void ExitLibrary()
    {
        Application.Quit();
        EditorApplication.isPlaying = false;
    }
}
