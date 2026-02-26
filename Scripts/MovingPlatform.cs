using UnityEngine;
using System.Collections.Generic;

public class MovingPlatform : MonoBehaviour
{
    [Header("Movement Settings")]
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;
    public float waitTime = 0.5f;

    private Vector3 targetPosition;
    private float waitCounter = 0f;
    private bool movingToB = true;
    private Vector3 lastPosition;

    // Track objects on platform without parenting
    private List<Transform> objectsOnPlatform = new List<Transform>();

    void Start()
    {
        if (pointA != null)
        {
            transform.position = pointA.position;
            targetPosition = pointB.position;
        }
        lastPosition = transform.position;
    }

    void FixedUpdate()
    {
        if (pointA == null || pointB == null) return;

        // Store position before moving
        Vector3 previousPosition = transform.position;

        // Move platform
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.fixedDeltaTime);

        // Calculate movement delta
        Vector3 movementDelta = transform.position - previousPosition;

        // Move all objects on platform by the same amount
        foreach (Transform obj in objectsOnPlatform)
        {
            if (obj != null)
            {
                obj.position += movementDelta;
            }
        }

        // Check if reached target
        if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
        {
            waitCounter += Time.fixedDeltaTime;

            if (waitCounter >= waitTime)
            {
                movingToB = !movingToB;
                targetPosition = movingToB ? pointB.position : pointA.position;
                waitCounter = 0f;
            }
        }

        lastPosition = transform.position;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Add to list instead of parenting
            if (!objectsOnPlatform.Contains(collision.transform))
            {
                objectsOnPlatform.Add(collision.transform);
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Remove from list
            if (objectsOnPlatform.Contains(collision.transform))
            {
                objectsOnPlatform.Remove(collision.transform);
            }
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        // Make sure player stays in list
        if (collision.gameObject.CompareTag("Player"))
        {
            if (!objectsOnPlatform.Contains(collision.transform))
            {
                objectsOnPlatform.Add(collision.transform);
            }
        }
    }
}