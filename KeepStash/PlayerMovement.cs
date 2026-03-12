using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller; 
    public float  moveSpeed = 12.0f;
    public float gravity = -9.81f; 
    Vector3 velocity;


    public float ogSpeed;  


    [Header("GroundCheck")]
    public Transform groundCheck;
    public float groundDistance = 0.4f; 
    public LayerMask groundMask; 
    bool isGrounded;

    public bool isWeak = false; 
    public float weakSpeed = 6.0f; 

    [Header("Crouching")]
    public KeyCode crouchKey = KeyCode.LeftControl; 
    public float crouchHeight;
    private float standHeight; 
    private bool isCrouching = false;

    [Header("FunctionToggles")]
    public bool isMovePlayerEnabled = true; 
    public bool isCrouchEnabled = true; 


    void Start()
    {
        standHeight = transform.localScale.y;
        ogSpeed = moveSpeed; 
    }

    void Update()
    {
        GroundCheck();
        MovePlayer();
        Gravity();
        Crouch(); 
    }

    public void MovePlayer()
    {
        if (isMovePlayerEnabled)
        {
            float x = Input.GetAxis("Horizontal");
            float z = Input.GetAxis("Vertical");

            Vector3 move = transform.right * x + transform.forward * z;  
            controller.Move(move * moveSpeed * Time.deltaTime);            
        }

    }

    public void Gravity()
    {
        velocity.y += gravity * Time.deltaTime; 
        controller.Move(velocity * Time.deltaTime);
    }

    public void GroundCheck()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2.0f;
        }
    }

    public void Crouch()
    {
        
        if (Input.GetKeyDown(crouchKey) && isGrounded )
        {
            isCrouching = !isCrouching;
            float targetY = isCrouching ? crouchHeight : standHeight;
            transform.localScale = new Vector3(transform.localScale.x, targetY, transform.localScale.z);
        }
    }

    public void WeakenPlayer()
    {
        isWeak = true;
        moveSpeed = weakSpeed; 
    }

    public void RestoreSpeed()
    {
        isWeak = false; 
        moveSpeed = ogSpeed;
    }


    public void OnDrawGizmos()
    {
        Gizmos.color = Color.red;  
        Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
    }
}