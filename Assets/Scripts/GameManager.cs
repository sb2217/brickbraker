using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int currentLevel = 1;
    public int lives = 3;

    public LevelGenerator levelGenerator;

    public GameObject levelCompletePanel;
    public GameObject gameOverPanel;

    private bool levelFinished = false;
    private bool gameOver = false;

    void Start()
    {
        currentLevel = Mathf.Max(1, PlayerPrefs.GetInt("SelectedLevel", 1));

        levelCompletePanel.transform.localScale = Vector3.one;
        gameOverPanel.transform.localScale = Vector3.one;

        levelCompletePanel.SetActive(false);
        gameOverPanel.SetActive(false);

        levelGenerator.GenerateLevel(currentLevel);
    }

    void Update()
    {
        if (!levelFinished && !gameOver)
        {
            CheckLevelComplete();
        }
    }

    void CheckLevelComplete()
    {
        int bricksLeft =
            GameObject.FindGameObjectsWithTag("Red").Length +
            GameObject.FindGameObjectsWithTag("Blue").Length;

        if (bricksLeft == 0)
        {
            WinLevel();
        }
    }

    void WinLevel()
    {
        levelFinished = true;

        StopAllBalls();

        levelCompletePanel.SetActive(true);
    }

    public void NextLevel()
    {
        currentLevel++;

        PlayerPrefs.SetInt("SelectedLevel", currentLevel);

        SceneManager.LoadScene("game");
    }

    public void LoseLife(Ball lostBall)
    {
        if (gameOver || levelFinished)
        {
            return;
        }

        lives--;

        if (lives <= 0)
        {
            GameOver();
        }
        else
        {
            lostBall.ResetBall();
        }
    }

    void GameOver()
    {
        gameOver = true;

        StopAllBalls();

        gameOverPanel.SetActive(true);
    }

    void StopAllBalls()
    {
        GameObject[] balls = GameObject.FindGameObjectsWithTag("Ball");

        foreach (GameObject currentBall in balls)
        {
            Rigidbody2D ballRB = currentBall.GetComponent<Rigidbody2D>();

            if (ballRB != null)
            {
                ballRB.linearVelocity = Vector2.zero;
            }
        }
    }

    public void RetryLevel()
    {
        SceneManager.LoadScene("game");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

}