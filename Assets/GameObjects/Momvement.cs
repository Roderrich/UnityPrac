using System;
using Unity.VisualScripting;
using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.InputSystem;

public class Momvement : MonoBehaviour
{
    Vector2 MoveVector = Vector2.zero;
    public float Speed = 5;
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
        MovemetInput.actionTriggered +=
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
        }
    }
}
