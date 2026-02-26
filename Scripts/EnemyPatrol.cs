using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Patrol Settings")]
    public Transform pointA;
    public Transform pointB;
    public float moveSpeed = 2f;

    [Header("Detection")]
    public float detectionRadius = 0.3f;
    public LayerMask groundLayer;

    [Header("Damage")]
    public int damageAmount = 1;
    
    [Header("Defeat")]
    public bool canBeStomped = true;
    public float stompForce = 10f;

    private Vector2 targetPosition;
    private bool movingToB = true;
    private Rigidbody2D rb;
    private bool isFacingRight = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (pointA != null && pointB != null)
        {
            // Start moving towards point B
            targetPosition = pointB.position;
        }
    }

    void Update()
    {
        if (pointA == null || pointB == null) return;

        // Move towards target
        float direction = movingToB ? 1f : -1f;
        rb.velocity = new Vector2(direction * moveSpeed, rb.velocity.y);

        // Check if reached waypoint
        float distanceToTarget = movingToB ?
            transform.position.x - pointB.position.x :
            transform.position.x - pointA.position.x;

        if (movingToB && distanceToTarget >= 0)
        {
            // Reached point B, turn around
            movingToB = false;
            Flip();
        }
        else if (!movingToB && distanceToTarget <= 0)
        {
            // Reached point A, turn around
            movingToB = true;
            Flip();
        }

        // Alternative: Check for ledges (prevents falling off)
        CheckForLedge();
    }

    void CheckForLedge()
    {
        // Cast a ray downward slightly ahead of the enemy
        Vector2 rayOrigin = new Vector2(
            transform.position.x + (isFacingRight ? 0.5f : -0.5f),
            transform.position.y - 0.5f
        );

        RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.down, 0.5f, groundLayer);

        // If no ground detected ahead, turn around
        if (hit.collider == null)
        {
            movingToB = !movingToB;
            Flip();
        }
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Check if player is stomping (coming from above)
            Vector2 contactPoint = collision.GetContact(0).normal;

            if (canBeStomped && contactPoint.y > 0.5f) // Player is above enemy
            {
                // Enemy is defeated
                DefeatEnemy(collision.gameObject);
            }
            else
            {
                // Damage the player
                PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damageAmount);

                    // Knockback
                    Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
                    if (playerRb != null)
                    {
                        Vector2 knockbackDirection = (collision.transform.position - transform.position).normalized;
                        playerRb.AddForce(knockbackDirection * 300f);
                    }
                }
            }
        }
    }

    void DefeatEnemy(GameObject player)
    {
        // Give player a bounce
        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
        if (playerRb != null)
        {
            playerRb.velocity = new Vector2(playerRb.velocity.x, stompForce);
        }

        // Add score
        if (HUDManager.Instance != null)
        {
            HUDManager.Instance.AddScore(20); // Worth more than collectibles
        }

        // Destroy enemy
        Destroy(gameObject);
    }

    // Visualize waypoints in editor
    void OnDrawGizmos()
    {
        if (pointA != null && pointB != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(pointA.position, pointB.position);
            Gizmos.DrawWireSphere(pointA.position, 0.3f);
            Gizmos.DrawWireSphere(pointB.position, 0.3f);
        }
    }

}