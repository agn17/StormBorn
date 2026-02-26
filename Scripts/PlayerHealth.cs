using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 3;
    private int currentHealth;

    [Header("Respawn")]
    public Vector3 respawnPoint;
    public float respawnDelay = 1f;

    [Header("Invincibility")]
    public float invincibilityDuration = 1f;
    private bool isInvincible = false;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        respawnPoint = transform.position;
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Update HUD on start
        if (HUDManager.Instance != null)
        {
            HUDManager.Instance.UpdateHealth(currentHealth, maxHealth);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || isInvincible) return;

        currentHealth -= damage;

        // Update HUD
        if (HUDManager.Instance != null)
        {
            HUDManager.Instance.UpdateHealth(currentHealth, maxHealth);
        }

        // Shake camera on damage
        if (CameraShake.Instance != null)
            CameraShake.Instance.ShakeCamera(3f, 0.3f);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            // Start invincibility frames
            StartCoroutine(InvincibilityFlash());
        }
    }

    IEnumerator InvincibilityFlash()
    {
        isInvincible = true;
        float elapsed = 0f;

        while (elapsed < invincibilityDuration)
        {
            // Flash the sprite
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }

        spriteRenderer.enabled = true;
        isInvincible = false;
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;

        // Shake camera harder on death
        if (CameraShake.Instance != null)
            CameraShake.Instance.ShakeCamera(5f, 0.5f);

        StartCoroutine(Respawn());
    }

    IEnumerator Respawn()
    {
        // Disable player controls
        GetComponent<PlayerMovement>().enabled = false;

        // Fade player sprite
        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = 0.3f;
            spriteRenderer.color = color;
        }

        yield return new WaitForSeconds(respawnDelay);

        // Reset position
        transform.position = respawnPoint;
        rb.velocity = Vector2.zero;

        // Reset health
        currentHealth = maxHealth;
        isDead = false;

        // Update HUD
        if (HUDManager.Instance != null)
        {
            HUDManager.Instance.UpdateHealth(currentHealth, maxHealth);
        }

        // Re-enable controls
        GetComponent<PlayerMovement>().enabled = true;

        // Restore sprite
        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = 1f;
            spriteRenderer.color = color;
        }
    }

    public void SetRespawnPoint(Vector3 newRespawnPoint)
    {
        respawnPoint = newRespawnPoint;
    }

    // For testing - remove later
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage(1); // Press H to test damage
        }
    }
}