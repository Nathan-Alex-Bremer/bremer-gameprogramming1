using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class FlowerPlayerControl : MonoBehaviour
{

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer spr;
    [SerializeField] private float accelSpeed = 10.0f;
    [SerializeField] private float jumpStartSpeed = 25.0f;
    [SerializeField] private float jumpSpeed = 5.0f;
    // private bool facingRight = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spr = GetComponent<SpriteRenderer>();
        
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    private void Update()
    {
        if (rb != null)
        {
            if (Keyboard.current.wKey.wasPressedThisFrame)
            {
                Debug.Log("W key press detected!");
                Vector2 forceOnStartJump = new Vector2(0f, 1f * jumpStartSpeed);
                rb.AddForce(forceOnStartJump, ForceMode2D.Impulse);
            }
        }
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        if (rb != null)
        {
            if (Keyboard.current.aKey.isPressed)
            {
                Vector2 forceOverTime = new Vector2(-1f * accelSpeed, 0f);
                rb.AddForce(forceOverTime, ForceMode2D.Force);
                if (spr.flipX == false)
                {
                    spr.flipX = true;
                }
            }
            else if (Keyboard.current.dKey.isPressed)
            {
                Vector2 forceOverTime = new Vector2(1f * accelSpeed, 0f);
                rb.AddForce(forceOverTime, ForceMode2D.Force);
                if (spr.flipX == true)
                {
                    spr.flipX = false;
                }
            }

            

            if (Keyboard.current.wKey.isPressed)
            {
                Vector2 forceOverTime = new Vector2(0f, 1f * jumpSpeed);
                rb.AddForce(forceOverTime, ForceMode2D.Force);
            }


        }
    }

}
