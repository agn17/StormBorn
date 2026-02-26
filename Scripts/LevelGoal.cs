using UnityEngine;
using System.Collections;

public class LevelGoal : MonoBehaviour
{
    [Header("Settings")]
    public string nextSceneName = "Scene2";
    public float delayBeforeLoad = 1f;

    private bool hasTriggered = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !hasTriggered)
        {
            Debug.Log("Player reached the goal!"); // Debug
            hasTriggered = true;

            // IMPORTANT: Disable all death zones immediately
            DeathZone[] deathZones = FindObjectsOfType<DeathZone>();
            foreach (DeathZone zone in deathZones)
            {
                zone.enabled = false;
            }

            StartCoroutine(CompleteLevel());
        }
    }

    IEnumerator CompleteLevel()
    {
        PlayerMovement playerMovement = FindObjectOfType<PlayerMovement>();
        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }

        yield return new WaitForSeconds(delayBeforeLoad);

        // Use this instead:
        if (SceneController.Instance != null)
        {
            SceneController.Instance.LoadNextScene(); // Loads next scene in build settings
        }
    }
}