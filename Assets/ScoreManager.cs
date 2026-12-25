using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public GameObject startPanel;
    public GameObject winPanel;
    public GameObject losePanel;
    public AppleSpawner appleSpawner;

    private int score = 0;

    void Start()
    {
        Time.timeScale = 0f;

        startPanel.SetActive(true);
        winPanel.SetActive(false);
        losePanel.SetActive(false);
    }

    public void StartGame()
    {
        startPanel.SetActive(false);
        Time.timeScale = 1f;
        appleSpawner.StartSpawning();
    }

    public void AddScore()
    {
        score++;
        scoreText.text = "Score: " + score;

        if (score >= 10)
        {
            winPanel.SetActive(true);
            appleSpawner.StopSpawning();
            Time.timeScale = 0f;
        }
    }

    public void RestartGame()
    {
        score = 0;
        scoreText.text = "Score: 0";

        winPanel.SetActive(false);
        losePanel.SetActive(false);

        Time.timeScale = 1f;
        appleSpawner.StartSpawning();
    }
}