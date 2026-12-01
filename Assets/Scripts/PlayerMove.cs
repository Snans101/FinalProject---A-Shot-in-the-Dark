using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class PlayerMove : MonoBehaviour
{
    public InputAction walk;
    public Vector2 moveInput;
    public float speed;
    private Vector2 currentInputVector;
    private Vector2 smoothInputVeclocity;
    [SerializeField] private float smoothInputSpeed = 0.2f;
    [SerializeField] private Animator animatior;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        walk.Enable();
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        moveInput = walk.ReadValue<Vector2>();
        currentInputVector = Vector2.SmoothDamp(currentInputVector, moveInput, ref smoothInputVeclocity, smoothInputSpeed);
        transform.Translate(Vector3.up * currentInputVector.y * Time.deltaTime * speed);
        transform.Translate(Vector3.right * currentInputVector.x * Time.deltaTime * speed);
    }
    void Update()
    {
        
        if (walk.WasPressedThisFrame())
        {
            animatior.SetBool("isRunning", true);
        }
        if(walk.WasReleasedThisFrame())
        {
            animatior.SetBool("isRunning", false);
        }
    }
}
