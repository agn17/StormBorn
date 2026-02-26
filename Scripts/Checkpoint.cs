using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Visual Feedback")]
    public Color inactiveColor = Color.gray;
    public Color activeColor = Color.green;

    private SpriteRenderer spriteRenderer;
    private bool isActivated = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.color = inactiveColor;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isActivated)
        {
            ActivateCheckpoint(other.gameObject);
        }
    }

    void ActivateCheckpoint(GameObject player)
    {
        isActivated = true;
        spriteRenderer.color = activeColor;

        // Set as respawn point
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.SetRespawnPoint(transform.position + Vector3.up);
        }

        // Optional: Play activation sound
        // AudioSource.PlayClipAtPoint(activateSound, transform.position);
    }
}