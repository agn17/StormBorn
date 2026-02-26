using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance;

    [Header("Health Display")]
    public Image[] hearts;
    public Color fullHeartColor = Color.red;
    public Color emptyHeartColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);

    [Header("Score Display")]
    public TextMeshProUGUI scoreText;
    private int currentScore = 0;

    [Header("Dash Indicator")]
    public Image dashIndicator;
    public Color dashReadyColor = Color.cyan;
    public Color dashUsedColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateScore(0);
    }

    public void UpdateHealth(int currentHealth, int maxHealth)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < currentHealth)
            {
                hearts[i].color = fullHeartColor;
            }
            else
            {
                hearts[i].color = emptyHeartColor;
            }

            // Hide hearts that exceed max health
            if (i < maxHealth)
            {
                hearts[i].enabled = true;
            }
            else
            {
                hearts[i].enabled = false;
            }
        }
    }

    public void UpdateScore(int score)
    {
        currentScore = score;
        if (scoreText != null)
        {
            scoreText.text = "Score: " + currentScore.ToString();
        }
    }

    public void AddScore(int amount)
    {
        UpdateScore(currentScore + amount);
    }

    public void UpdateDashIndicator(bool canDash)
    {
        if (dashIndicator != null)
        {
            dashIndicator.color = canDash ? dashReadyColor : dashUsedColor;
        }
    }
}