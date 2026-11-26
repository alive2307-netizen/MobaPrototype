using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject winPanel;
    public GameObject losePanel;

    public bool IsFinished { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    public void FinishMatch(bool playerWon)
    {
        if (IsFinished) return;
        IsFinished = true;

        GameObject panel = playerWon ? winPanel : losePanel;
        if (panel != null) panel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
