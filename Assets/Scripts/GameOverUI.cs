using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public GameObject gameOverPanel;

    void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (GameManager.Instance == null) return;

        if (GameManager.Instance.GameOver && gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    public void Restart()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayClick();

        if (GameManager.Instance != null)
            GameManager.Instance.ResetGame();

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}


