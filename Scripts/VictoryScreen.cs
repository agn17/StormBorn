using UnityEngine;
using TMPro;

public class VictoryScreen : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    void Start()
    {
        // TODO: Display actual final score from game
        // For now just show placeholder
        if (scoreText != null)
        {
            scoreText.text = "Final Score: " + PlayerPrefs.GetInt("FinalScore", 0);
        }
    }

    public void PlayAgain()
    {
        PlayerPrefs.SetInt("FinalScore", 0); // Reset score
        SceneController.Instance.LoadScene("Scene1");
    }

    public void ReturnToMenu()
    {
        PlayerPrefs.SetInt("FinalScore", 0);
        SceneController.Instance.LoadScene("Mainmenu");
    }
}