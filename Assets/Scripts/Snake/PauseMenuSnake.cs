using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuSnake : MonoBehaviour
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
