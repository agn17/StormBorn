using UnityEngine;

public class FlyingEnemy : MonoBehaviour
{
    [Header("Movement")]
    public Transform[] waypoints; // Array of points to fly through
    public float moveSpeed = 3f;
    public float waypointReachDistance = 0.1f;

    [Header("Damage")]
    public int damageAmount = 1;

    private int currentWaypointIndex = 0;
    private Vector3 startScale;

    void Start()
    {
        startScale = transform.localScale;

        if (waypoints.Length > 0)
        {
            transform.position = waypoints[0].position;
        }
    }

    void Update()
    {
        if (waypoints.Length == 0) return;

        // Move towards current waypoint
        Transform targetWaypoint = waypoints[currentWaypointIndex];
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetWaypoint.position,
            moveSpeed * Time.deltaTime
        );

        // Flip sprite based on movement direction
        if (targetWaypoint.position.x < transform.position.x)
            transform.localScale = new Vector3(-Mathf.Abs(startScale.x), startScale.y, startScale.z);
        else
            transform.localScale = new Vector3(Mathf.Abs(startScale.x), startScale.y, startScale.z);

        // Check if reached waypoint
        if (Vector3.Distance(transform.position, targetWaypoint.position) < waypointReachDistance)
        {
            // Move to next waypoint
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damageAmount);
            }
        }
    }

    void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Gizmos.color = Color.yellow;
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] != null)
            {
                Gizmos.DrawWireSphere(waypoints[i].position, 0.3f);

                // Draw line to next waypoint
                int nextIndex = (i + 1) % waypoints.Length;
                if (waypoints[nextIndex] != null)
                {
                    Gizmos.DrawLine(waypoints[i].position, waypoints[nextIndex].position);
                }
            }
        }
    }
}