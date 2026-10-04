using UnityEngine;
using TMPro;
using System;

public class GameManager : MonoBehaviour
{

    [SerializeField] int pointsPerBrick = 500;
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text livesText;
    [SerializeField] TMP_Text gameOverText;
    [SerializeField] Transform levelRoot;
    [SerializeField] int startingLives = 3;
    [SerializeField] Ball ball;

    private int currentScore;
    private int currentLives;
    private int remainingBricks;

    void Start()
    {
        remainingBricks = levelRoot.childCount;
        currentLives = startingLives;

        gameOverText.enabled = false;

        scoreText.text = currentScore.ToString();
        livesText.text = currentLives.ToString();
        ball.ResetBall();
    }

    void OnEnable()
    {
        Brick.BrickDestroyed += OnBrickDestroyed;
        DeathZone.BallLost += OnBallLost;
    }


    private void OnBallLost()
    {
        currentLives -= 1;
        livesText.text = currentLives.ToString();

        if (currentLives <= 0)
        {
            EndGame();
        }
        else
        {
            ball.ResetBall();
        }
    }

    void EndGame()
    {
        gameOverText.enabled = true;
        Time.timeScale = 0f;
    }

    void OnDisable()
    {
        Brick.BrickDestroyed -= OnBrickDestroyed;
    }

    private void OnBrickDestroyed()
    {
        currentScore += pointsPerBrick;
        remainingBricks -= 1;
        scoreText.text = currentScore.ToString();

        if (remainingBricks == 0)
        {
            Debug.Log("Congrats, you win!");
        }
    }
}
