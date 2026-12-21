using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class PlayerMove : MonoBehaviour
{
    public InputAction walk;
    public Vector2 moveInput;
    public float speed;
    private Vector2 currentInputVector;
    private Vector2 smoothInputVeclocity;
    [SerializeField] private float smoothInputSpeed = 0.2f;
    [SerializeField] private Animator animatior;
    public float health;
    public float keyCount;
    public TextMeshProUGUI healthText;
    public Vector2 playerPos;
    public float score;
    public bool win;
    private SFX sfx;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        Time.timeScale = 1f;
        win = false;
    }
    void Start()
    {
        healthText.text = "CCCCCCCCCC";
        health = 10;
        walk.Enable();
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        sfx = GameObject.Find("SFX").GetComponent<SFX>();
        moveInput = walk.ReadValue<Vector2>();
        currentInputVector = Vector2.SmoothDamp(currentInputVector, moveInput, ref smoothInputVeclocity, smoothInputSpeed);
        transform.Translate(Vector3.up * currentInputVector.y * Time.deltaTime * speed);
        transform.Translate(Vector3.right * currentInputVector.x * Time.deltaTime * speed);
    }
    void Update()
    {
        playerPos = transform.position;
        if (walk.WasPressedThisFrame())
        {
            animatior.SetBool("isRunning", true);
        }
        if(walk.WasReleasedThisFrame())
        {
            animatior.SetBool("isRunning", false);
        }
        if (health == 9)
        {
            healthText.text = "CCCCCCCCCB";
        }
        else if (health == 8)
        {
            healthText.text = "CCCCCCCCBB";
        }
        else if (health == 7)
        {
            healthText.text = "CCCCCCCBBB";
        }
        else if (health == 6)
        {
            healthText.text = "CCCCCCBBBB";
        }
        else if (health == 5)
        {
            healthText.text = "CCCCCBBBBB";
        }
        else if (health == 4)
        {
            healthText.text = "CCCCBBBBBB";
        }
        else if (health == 3)
        {
            healthText.text = "CCCBBBBBBB";
        }
        else if (health == 2)
        {
            healthText.text = "CCBBBBBBBB";
        }
        else if (health == 1)
        {
            healthText.text = "CBBBBBBBBB";
        }
        else if (health <= 0)
        {
            healthText.text = "BBBBBBBBBB";
            Time.timeScale = 0;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Key"))
        {
            keyCount+=0.5f;
            sfx.key();
            Debug.Log("Got Key");
        }
        if (collision.CompareTag("Door")&&keyCount >=1)
        {
            keyCount--; ;
            sfx.door();
            Destroy(collision.gameObject);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Key"))
        {
            Destroy(collision.gameObject);
        }
    }
}
