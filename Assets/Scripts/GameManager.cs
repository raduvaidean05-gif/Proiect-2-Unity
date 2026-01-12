using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int Score { get; private set; }
    public bool GameOver { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddScore(int value)
    {
        if (GameOver) return;
        Score += value;
    }

    public void TriggerGameOver()
    {
        if (GameOver) return;
        GameOver = true;
        Debug.Log("GAME OVER");
    }

    public bool GameWon { get; private set; }

    public void TriggerWin()
    {
        if (GameOver || GameWon) return;
        GameWon = true;
        Debug.Log("YOU WIN");
    }

    public void ResetGame()
    {
        Score = 0;
        GameOver = false;
        GameWon = false;
    }
}




