using UnityEngine;

public class Collectible : MonoBehaviour
{
    [Header("Collectible Settings")]
    public int scoreValue = 10;
    public float rotationSpeed = 100f;
    public float bobSpeed = 2f;
    public float bobHeight = 0.3f;

    [Header("Effects")]
    public GameObject collectParticle; // Assign in Inspector

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
        float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }

    void Collect()
    {
        if (HUDManager.Instance != null)
        {
            HUDManager.Instance.AddScore(scoreValue);
        }

        // Spawn particle effect
        if (collectParticle != null)
        {
            Instantiate(collectParticle, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}