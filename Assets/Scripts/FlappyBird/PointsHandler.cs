using System;
using TMPro;
using UnityEngine;

public class PointsHandler : MonoBehaviour
{
    public GameObject Bird;
    public GameObject Score;
    public GameObject TotalScoreObject;
    public GameObject HighScoreObject;
    public GameObject PauseMenu;

    private TextMeshProUGUI scoreText;

    private int scoreCount = 0;

    private void Start()
    {
        if (this.Bird.TryGetComponent(out BirdMovement birdMovement))
        {
            birdMovement.PointGainAction += this.pointGain;
            birdMovement.CollisionAction += this.Collision;
        }

        this.Score.TryGetComponent(out this.scoreText);
    }

    private void pointGain()
    {
        this.scoreCount++;

        if (this.scoreText != null)
        {
            this.scoreText.text = $"Score: {this.scoreCount}";
        }
    }

    private void Collision()
    {
        this.PauseMenu.SetActive(true);

        if (this.TotalScoreObject.TryGetComponent(out TextMeshProUGUI TotalScoreTextUI))
            TotalScoreTextUI.text = $"Total Score: {this.scoreCount}";

        if (this.HighScoreObject.TryGetComponent(out TextMeshProUGUI highScoreObjectText))
            if (!PlayerPrefs.HasKey("HighScoreFlappy"))
                highScoreObjectText.text = $"High Score: 0";
            else
                highScoreObjectText.text = $"High Score: {PlayerPrefs.GetInt("HighScoreFlappy")}";

        if (this.scoreCount > PlayerPrefs.GetInt("HighScoreFlappy"))
            PlayerPrefs.SetInt("HighScoreFlappy", this.scoreCount);

        Time.timeScale = 0f;
    }
}
