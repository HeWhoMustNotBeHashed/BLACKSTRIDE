using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovementNEW : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem PlayerFriction;

    [SerializeField]
    private Rigidbody2D _rb2d;

    [SerializeField]
    private Transform groundCheck;

    [SerializeField]
    public LayerMask groundLayer;
    private bool isFacingRight;
    [SerializeField]
    private float speed = 10f;
    private float horizontalAxis;

    [SerializeField]
    private float jumpHeight;

    

    private Vector3 _startPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _startPos = transform.position;
        //PlayerFriction.Stop();
    }

    // Update is called once per frame
    void Update()
    {
        _rb2d.linearVelocity = new Vector2(horizontalAxis * speed, _rb2d.linearVelocity.y);

        if(!isFacingRight && horizontalAxis > 0f)
        {
            flip();
        }
        else if( isFacingRight && horizontalAxis<0f)
        {
            flip();
        }

        if (transform.position.y < -6f)
        {
            DeathScreenScript.lives--;
            if (DeathScreenScript.lives == 0)
                Destroy(gameObject);
            else
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        

        
    }

    private bool isGrounded()
    {
        Bounds b = GetComponent<BoxCollider2D>().bounds;
        Vector2 feet = new Vector2(b.center.x, b.min.y);
        Vector2 size = new Vector2(b.size.x * 0.95f, 0.1f);
        return Physics2D.OverlapBox(feet, size, 0f, groundLayer);

    }

    private void flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1f;
        transform.localScale = localScale; 

    }
    public void jump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded())
        {
            _rb2d.linearVelocity = new Vector2(_rb2d.linearVelocity.x, jumpHeight);
        }

        
    }
    public void move(InputAction.CallbackContext context) 
    {
        horizontalAxis = context.ReadValue<float>();

        //if (context.performed && isGrounded())
        //    PlayerFriction.Play();
        //else if (!isGrounded())
        //    PlayerFriction.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        //else
        //    PlayerFriction.Stop();
    }
}
