using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuTetris : MonoBehaviour
{
    public Action ActionNewGame;

    public void NewGame()
    {
        this.gameObject.SetActive(false);
        this.ActionNewGame.Invoke();
        Time.timeScale = 1.0f;
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
