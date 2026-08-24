using System;
using TMPro;
using UnityEngine;

public class PointsHandler : MonoBehaviour
{
    public GameObject Bird;
    public GameObject Score;

    private TextMeshProUGUI scoreText;

    private float scoreCount = 0;

    private void Start()
    {
        if (this.Bird.TryGetComponent(out BirdMovement birdMovement))
            birdMovement.PointGainAction += pointGain;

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
}
