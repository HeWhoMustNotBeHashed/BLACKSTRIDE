using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerMovementNEW : MonoBehaviour
{


    public static int timesDied;

    static int currentBuildNo = -1;

    [SerializeField]
    private AudioClip _fallingSound;

    private AimScript _aimScript;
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

    private bool isFalling = false;


    private Vector3 _startPos;

    private void Awake()
    {
        int num = SceneManager.GetActiveScene().buildIndex;
        if(num != currentBuildNo)
        {
            timesDied = 0;
            currentBuildNo = num;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isFalling = false;
        _startPos = transform.position;
        _aimScript = FindAnyObjectByType<AimScript>();
        //PlayerFriction.Stop();
    }

    // Update is called once per frame
    void Update()
    {

/*#if UNITY_EDITOR
        var kb = Keyboard.current;
        if (kb != null && !DialogiueScript.DialogueBoxOn)
        {
            if (kb.aKey.isPressed) horizontalAxis = -1f;
            else if (kb.dKey.isPressed) horizontalAxis = 1f;
            else if (kb.aKey.wasReleasedThisFrame || kb.dKey.wasReleasedThisFrame)
                horizontalAxis = 0f;

            if (kb.spaceKey.wasPressedThisFrame && isGrounded())
                _rb2d.linearVelocity = new Vector2(_rb2d.linearVelocity.x, jumpHeight);
        }
#endif*/

        _rb2d.linearVelocity = new Vector2(horizontalAxis * speed, _rb2d.linearVelocity.y);

        if (!isFacingRight && horizontalAxis > 0f)
        {
            flip();
        }
        else if (isFacingRight && horizontalAxis < 0f)
        {
            flip();
        }

        
        if (transform.position.y < -6f && !isFalling)
        {
                isFalling = true;
            
                DeathScreenScript.lives--;
                timesDied++;
                

                _aimScript._audioSource.PlayOneShot(_fallingSound, 1.2f);
                Debug.Log("Played Falling Sound!");

                StartCoroutine(delayForSound());
            
            
        }




    }

    IEnumerator delayForSound()
    {
        
        Debug.Log("Gonna wait for 1 sec now.");
        yield return new WaitForSeconds(0.4f);
        Debug.Log("Done waiting!");

        
        if (DeathScreenScript.lives == 0)
            Destroy(gameObject);
        else
        {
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
        Debug.Log($"move {context.ReadValue<Vector2>()} | dialogue {DialogiueScript.DialogueBoxOn}");
        if (!DialogiueScript.DialogueBoxOn)
        {
            Vector2 inp = context.ReadValue<Vector2>();
            horizontalAxis = inp.x;

        }

        

        //if (context.performed && isGrounded())
        //    PlayerFriction.Play();
        //else if (!isGrounded())
        //    PlayerFriction.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        //else
        //    PlayerFriction.Stop();
    }

   
}
