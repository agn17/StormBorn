using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private bool goalReached = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Check if goal was reached
            LevelGoal goal = FindObjectOfType<LevelGoal>();
            if (goal != null && goal.enabled == false)
            {
                // Goal was reached, don't kill player
                return;
            }

            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(999);
            }
        }
    }

    public void DisableDeathZone()
    {
        goalReached = true;
        this.enabled = false;
    }
}