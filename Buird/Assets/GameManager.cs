using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public bool IsGameOver { get; private set; }

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text gameOverText;

    private int score;

    public int Score => score;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        score = 0;
        UpdateScore();
        gameOverText.gameObject.SetActive(false);
    }

    public void AddScore(int amount)
    {
        if (IsGameOver) return;

        score += amount;
        UpdateScore();
    }

    public void SetScore(int value)
    {
        score = value;
        UpdateScore();
    }

    public void ResetGameState()
    {
        IsGameOver = false;
        gameOverText.gameObject.SetActive(false);
        score = 0;
        UpdateScore();
    }

    private void UpdateScore()
    {
        scoreText.text = "Score: " + score;
    }

    public void GameOver()
    {
        if (IsGameOver) return;

        IsGameOver = true;
        gameOverText.gameObject.SetActive(true);
        gameOverText.text = "GAME OVER\nPress Space to Restart";
    }

    public void SetGameOverState(bool value)
    {
        IsGameOver = value;
        gameOverText.gameObject.SetActive(value);

        if (value)
            gameOverText.text = "GAME OVER\nPress Space to Restart";
    }

    private void Update()
    {
        if (IsGameOver && Input.GetKeyDown(KeyCode.Space))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
            );
        }
    }
}