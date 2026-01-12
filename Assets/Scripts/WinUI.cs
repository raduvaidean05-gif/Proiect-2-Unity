using UnityEngine;
using UnityEngine.SceneManagement;

public class WinUI : MonoBehaviour
{
    public GameObject winPanel;

    void Start()
    {
        if (winPanel != null)
            winPanel.SetActive(false);
    }

    void Update()
    {
        if (GameManager.Instance == null) return;

        if (GameManager.Instance.GameWon && winPanel != null)
            winPanel.SetActive(true);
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


