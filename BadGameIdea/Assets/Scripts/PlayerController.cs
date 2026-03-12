using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class CharacterController : MonoBehaviour
{
    public Rigidbody rb; 
    public float  moveSpeed = 12.0f;
    public float gravity = -9.81f; 
    Vector3 velocity;


    public float ogSpeed;  


    [Header("GroundCheck")]
    public Transform groundCheck;
    public float groundDistance = 0.4f; 
    public LayerMask groundMask; 
    bool isGrounded;


    void Start()
    {
        ogSpeed = moveSpeed; 
    }

    void Update()
    {
        
    }

    void FixedUpdate()
    {
        GroundCheck();
        MovePlayer();
        Gravity();
    }

    public void MovePlayer()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;  
        rb.MovePosition(rb.position + move * moveSpeed * Time.deltaTime);
    }

    public void Gravity()
    {
        velocity.y += gravity * Time.deltaTime; 
        // rb.Move(velocity * Time.deltaTime);
    }

    public void GroundCheck()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2.0f;
        }
    }

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.red;  
        Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
    }
}