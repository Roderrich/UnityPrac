using System;
using Unity.VisualScripting;
using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEditor.Timeline.TimelinePlaybackControls;

public class Momvement : MonoBehaviour
{
    Vector2 MoveVector = Vector2.zero;
    public float Speed = 5f; // float IS THE NUMBERS AFTER THE POINT
    public float JumpForce = 15f;
    public float JumpTime = 0.5f;

    bool isJumping;
    bool isFalling;
    float jumpTimer;

    InputActionMap MovemetInput; //MAKING OF VARIABLES
    Rigidbody2D RB; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MovemetInput = InputSystem.actions.FindActionMap("Player");  
        RB = GetComponent<Rigidbody2D>(); //SETTING OF VARIABLES 
    }

    // Update is called once per frame
    void Update()
    {
        movement();

        MovemetInput.actionTriggered +=
            context =>
            {
                if (context.started && context.action.name == "Move")
                {
                   // Debug.Log("Moveing");
                    //Debug.Log(context.ReadValue<Vector2>());
                    MoveVector = context.ReadValue<Vector2>(); //Read to get value while Get is to change a value 
                }
                /*if (context.started && context.action.WasPressedThisFrame() && context.action.name == "Jump")
                {
                    // Button was just pressed
                    Debug.Log("Jump");
                    isJumping = true;
                    RB.AddForce(new Vector2(MoveVector.x, JumpForce));
                }*/
                else if (context.canceled && context.action.name == "Move")
                {
                    Debug.Log("StoppedMoving");
                    MoveVector = Vector2.zero;
                }
                
            };
        if (MoveVector != Vector2.zero)
        {
            //Debug.Log("Runnin");
            //Debug.Log(MoveVector);
            RB.AddForce(new Vector2(MoveVector.x, 0) * Speed * Time.deltaTime);
        }

        /* if (MoveVector.y >= 1)
             {
             RB.AddForce(new Vector2(0, MoveVector.y) * 10);
         }*/
    }
    private void FixedUpdate()
    {
        Jump();
    }
    private void movement()
    {
       /* MovemetInput.actionTriggered +=
       context =>
       {
           if (context.started && context.action.name == "Move")
           {
               Debug.Log("Moveing");
               Debug.Log(context.ReadValue<Vector2>());
               MoveVector = context.ReadValue<Vector2>(); //Read to get value while Get is to change a value 
           }

           else if (context.canceled && context.action.name == "Move")
           {
               Debug.Log("StoppedMoving");
               MoveVector = Vector2.zero;
           }

       };
        if (MoveVector != Vector2.zero)
        {
            Debug.Log("Runnin");
            Debug.Log(MoveVector);
            RB.AddForce(new Vector2(MoveVector.x, 0) * Speed * Time.deltaTime);
        }
        if (MoveVector.y >= 1)
        {
            RB.AddForce(new Vector2(0, MoveVector.y) * 10);
        }*/
    }
    private void Jump()
    {
        if (MovemetInput.FindAction("Jump").WasPressedThisFrame()) //updates per fixed frame atm and not every frame so it does not trigger properly (possibility find a switch to do)
        {
            // Button was just pressed
            Debug.Log("Jump");
            isJumping = true;
            jumpTimer = JumpTime;
            RB.AddForce(new Vector2(MoveVector.x, JumpForce),ForceMode2D.Impulse);
        }
        if (MovemetInput.FindAction("Jump").IsInProgress())
        {
            RB.AddForce(new Vector2(MoveVector.x, JumpForce)); // why not running -,- 
                                                                   // Button is pressed
            /* if (jumpTimer > 0 && isJumping)
                {
                    Debug.Log("Jumping");
                    Debug.Log(isJumping);
                    RB.AddForce(new Vector2(MoveVector.x, JumpForce) * 5);
                    //jumpTimer -= Time.deltaTime;
                }*/
            /*  else
            {
                isJumping = false;
            }*/
        }
        if (MovemetInput.FindAction("Jump").WasReleasedThisFrame())
        {
            Debug.Log("StopJumping");
            // Button Released
            isJumping = false;
        }
    }
}
