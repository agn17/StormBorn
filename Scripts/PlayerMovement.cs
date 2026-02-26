using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 7f;
    public float jumpForce = 15f;

    [Header("Dash Settings")]
    public float dashSpeed = 20f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 0.1f;

    [Header("Ground Detection")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    
    [Header("UI")]
    public Image dashIndicator;
    
    // Private variables
    private TrailRenderer trailRenderer;
    private Rigidbody2D rb;
    private bool isGrounded;
    private bool wasGrounded; // Track previous frame's grounded state
    private float horizontalInput;

    // Dash variables
    private bool canDash = true;
    private bool isDashing = false;
    private float dashTimeLeft;
    private float dashCooldownTimeLeft;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        trailRenderer = GetComponent<TrailRenderer>();
        trailRenderer.emitting = false;
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Store previous grounded state
        wasGrounded = isGrounded;

        // Get input
        horizontalInput = Input.GetAxisRaw("Horizontal");

        // Check if grounded
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Reset dash when landing
        // Reset dash when landing
        if (isGrounded && !wasGrounded)
        {
            canDash = true;

            // Update HUD
            if (HUDManager.Instance != null)
            {
                HUDManager.Instance.UpdateDashIndicator(canDash);
            }
        }

        // Jump input
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }

        // Dash input (LeftShift or RightShift)
        if (Input.GetKeyDown(KeyCode.LeftShift) && canDash && !isGrounded && !isDashing)
        {
            StartDash();
        }

        // Handle dash cooldown
        if (dashCooldownTimeLeft > 0)
        {
            dashCooldownTimeLeft -= Time.deltaTime;
        }

        if (dashIndicator != null)
        {
            if (canDash)
                dashIndicator.color = Color.cyan;
            else
                dashIndicator.color = new Color(0.3f, 0.3f, 0.3f, 0.5f); // Dark grey, semi-transparent
        }
        // Flip sprite based on movement direction
        if (horizontalInput > 0)
            transform.localScale = new Vector3(0.5f, 1f, 1f);
        else if (horizontalInput < 0)
            transform.localScale = new Vector3(-0.5f, 1f, 1f);
    }

    void FixedUpdate()
    {
        if (isDashing)
        {
            // During dash, maintain dash velocity
            dashTimeLeft -= Time.fixedDeltaTime;

            if (dashTimeLeft <= 0)
            {
                isDashing = false;
                dashCooldownTimeLeft = dashCooldown;
                trailRenderer.emitting = false;
            }
        }
        else
        {
            // Normal movement when not dashing
            rb.velocity = new Vector2(horizontalInput * moveSpeed, rb.velocity.y);
        }
    }

    void StartDash()
    {
        isDashing = true;
        canDash = false;
        dashTimeLeft = dashDuration;
        trailRenderer.emitting = true;

        // Update HUD
        if (HUDManager.Instance != null)
        {
            HUDManager.Instance.UpdateDashIndicator(canDash);
        }

        // Play dash sound (we'll add this on Day 9)
        // AudioSource.PlayClipAtPoint(dashSound, transform.position);


        // Get dash direction based on which way the player is facing
        float dashDirection = Mathf.Sign(transform.localScale.x);

        // Apply dash velocity (mostly horizontal, slight upward component)
        rb.velocity = new Vector2(dashDirection * dashSpeed, 2f);
    }

    // Visualize ground check in editor
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}