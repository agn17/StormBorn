using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance;

    public GameObject pausePanel;
    private bool isPaused = false;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        // Toggle pause with Escape key
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f; // Freezes game time
    }

    public void ResumeGame()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f; // Resumes normal time
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f; // Important: reset time before loading
        SceneController.Instance.RestartScene();
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneController.Instance.LoadScene("Mainmenu");
    }
}