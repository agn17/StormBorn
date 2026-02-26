using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneController.Instance.LoadScene("Scene1");
    }

    public void QuitGame()
    {
        SceneController.Instance.QuitGame();
    }
}