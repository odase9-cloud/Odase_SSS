using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public PlayerController playerController;
    public AudioSource audioSource;

    public GameObject winPanel;
    public GameObject losePanel;

    private bool gameEnded;
    private float elapsedTime = 0f;
    public float endTime;
    public TMP_Text timerText;

    public void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        gameEnded = false;
    }

    void Start()
    {
        if (winPanel != null)
            winPanel.SetActive(false);

        if (losePanel != null)
            losePanel.SetActive(false);

        Time.timeScale = 1f;

        UpdateTimerDisplay();
    }

    void Update()
    {
        if (gameEnded)
            return;

        if (playerController != null &&
            playerController.pawn == null)
        {
            EndGame(false);
            return;
        }

        elapsedTime += Time.deltaTime;

        UpdateTimerDisplay();
        CheckForWin();
    }

    private void CheckForWin()
    {
        if (elapsedTime >= endTime)
        {
            EndGame(true);
        }
    }

    public void EndGame(bool won)
    {
        if (gameEnded)
            return;

        gameEnded = true;

        if (winPanel != null)
            winPanel.SetActive(won);

        if (losePanel != null)
            losePanel.SetActive(!won);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }


    private void UpdateTimerDisplay()
    {
        if (timerText == null)
            return;

        float timeRemaining = Mathf.Max(0f, endTime - elapsedTime);

        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}

