using UnityEngine;

public class Hazard : MonoBehaviour
{
    [Header("Damage Settings")]
    public int damageAmount = 1;
    public bool instantKill = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                if (instantKill)
                {
                    playerHealth.TakeDamage(999); // Instant death
                }
                else
                {
                    playerHealth.TakeDamage(damageAmount);
                }
            }
        }
    }
}