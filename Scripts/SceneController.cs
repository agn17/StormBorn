using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public static SceneController Instance;
public static SceneController Controller;
    [Header("Fade Settings")]
    public CanvasGroup fadeCanvasGroup;
    public float fadeDuration = 0.5f;

    void Awake()
    {
        // Singleton pattern - only one SceneController exists
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LoadScene(string Scene1)
    {
        StartCoroutine(LoadSceneAsync(Scene1));
    }

    public void LoadNextScene()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        // Check if next scene exists
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            StartCoroutine(LoadSceneAsync(nextSceneIndex));
        }
        else
        {
            Debug.Log("No more scenes! This was the last level.");
        }
    }

    public void RestartScene()
    {
        StartCoroutine(LoadSceneAsync(SceneManager.GetActiveScene().buildIndex));
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();

        // This only works in builds, not in editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    IEnumerator LoadSceneAsync(string Scene1)
    {
        // Fade out
        if (fadeCanvasGroup != null)
            yield return StartCoroutine(Fade(1f));

        // Load scene
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("Scene1");
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        // Fade in
        if (fadeCanvasGroup != null)
            yield return StartCoroutine(Fade(0f));
    }

    IEnumerator LoadSceneAsync(int sceneIndex)
    {
        if (fadeCanvasGroup != null)
            yield return StartCoroutine(Fade(1f));

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneIndex);
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        if (fadeCanvasGroup != null)
            yield return StartCoroutine(Fade(0f));
    }

    IEnumerator Fade(float targetAlpha)
    {
        float startAlpha = fadeCanvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / fadeDuration);
            yield return null;
        }

        fadeCanvasGroup.alpha = targetAlpha;
    }
}