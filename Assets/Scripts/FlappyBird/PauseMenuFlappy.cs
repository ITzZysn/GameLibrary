using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuFlappy : MonoBehaviour
{
    public Action ActionNewGame;

    public void NewGame()
    {
        SceneManager.LoadScene("FlappyBird");
        Time.timeScale = 1.0f;
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}

