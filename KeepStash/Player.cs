using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public Rigidbody2D rb; 
    public int JumpSpeed = 5; 
    public LogicScript logic; 
    public bool playerIsAlive = true;
    
    // Ground check variables
    public Transform groundCheck; // Empty GameObject at player's feet
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer; // Set to "Ground" layer
    private bool isGrounded;

    void Start()
    {
        gameObject.name = "Not Jeff";   
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    void Update()
    {
        // Check if player is touching ground
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        
        // Only jump if grounded and alive
        if (Input.GetKeyDown(KeyCode.Space) && playerIsAlive && isGrounded) 
        {
            rb.velocity = Vector2.up * JumpSpeed; 
        }
    }
    
    // Visualize ground check in editor
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}