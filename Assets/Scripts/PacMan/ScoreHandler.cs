using TMPro;
using UnityEngine;

public class ScoreHandler
{
    private int totalScore = 0;
    private GameObject scoreObject;
    private GameObject totalScoreObject;
    private GameObject highScoreObject;

    private TextMeshProUGUI scoreText;
    private TextMeshProUGUI totalScoreText;
    private TextMeshProUGUI highScoreText;

    public ScoreHandler (GameObject scoreObject, GameObject totalScoreObject, GameObject highScoreObject)
    {
        this.scoreObject = scoreObject;
        this.totalScoreObject = totalScoreObject;
        this.highScoreObject = highScoreObject;

        this.scoreObject.TryGetComponent(out this.scoreText);
        this.highScoreObject.TryGetComponent(out this.highScoreText);
        this.totalScoreObject.TryGetComponent(out this.totalScoreText);

        this.UpdateScore(0);
    }
    
    public void UpdateScore(int ammount)
    {
        this.totalScore += ammount;

        this.scoreText.text = $"Score: {this.totalScore}";
        this.totalScoreText.text = $"Total Score: {this.totalScore}";

        if(this.totalScore > PlayerPrefs.GetInt("PacmanHighScore", 0))
        {
            PlayerPrefs.SetInt("PacmanHighScore", this.totalScore);
        }

        this.highScoreText.text = $"High Score: {PlayerPrefs.GetInt("PacmanHighScore", 0)}";
        
    }
}
