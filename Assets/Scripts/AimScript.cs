using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
public class AimScript : MonoBehaviour
{
    [SerializeField]
    private AudioClip _orbPickupSound1;
    [SerializeField]
    private AudioClip _orbPickupSound2;
    [SerializeField]
    private AudioClip _orbPickupSound3;
    [SerializeField]
    private AudioClip _orbPickupSound4;


    public AudioSource _audioSource;

    [SerializeField]
    private ParticleSystem _orbAcquireParticle;
    [SerializeField]
    private Rigidbody2D _rbBullet;

    public Rigidbody2D _rb2d;
    public LineRenderer LineRenderer;
    public float power = 5f;

    private Vector2 velocity;
    private bool isAiming;
    Vector2 MousePos;
    Vector2 WorldPos;

    public static int OrbCount;

    public static List<GameObject> InActiveOrbs = new List<GameObject>();
<<<<<<< Updated upstream
    
=======

>>>>>>> Stashed changes

    [SerializeField]
    private float maxSpeed = 10f;
    void Start()
    {
        OrbCount = 0;
        InActiveOrbs.Clear(); // necessary to clear this because once the scene reloads , the gameobejcts are destroyed but the orbs references still stay in this list, which if i try to access , it gives an error obv.
        _rb2d = GetComponent<Rigidbody2D>();
        LineRenderer = GetComponent<LineRenderer>();
<<<<<<< Updated upstream
        
=======

>>>>>>> Stashed changes
    }

    // Update is called once per frame
    void Update()
    {
<<<<<<< Updated upstream
=======

>>>>>>> Stashed changes
        WorldPos = Camera.main.ScreenToWorldPoint(MousePos);
        Vector2 playerPos = transform.position;

        velocity = (WorldPos - playerPos) * power;

        velocity = Vector2.ClampMagnitude(velocity, maxSpeed);
<<<<<<< Updated upstream
        
        if (!isAiming)
=======

        if (!isAiming || DialogiueScript.DialogueBoxOn)
>>>>>>> Stashed changes
        {
            LineRenderer.positionCount = 0;
            return;
        }
        else
            LineRenderer.positionCount = 40;

        for (int i = 0; i < 40; i++)
        {
            
            float t = i * 0.05f;
<<<<<<< Updated upstream
           
=======

>>>>>>> Stashed changes
            LineRenderer.SetPosition(i, playerPos + velocity * t + 0.5f * Physics2D.gravity * t * t);
        }


    }

    public void OnAim(InputAction.CallbackContext context)
    {
        MousePos = context.ReadValue<Vector2>();

    }

    public void OnShoot(InputAction.CallbackContext context)
    {
<<<<<<< Updated upstream
=======

        Debug.Log($"shoot {context.phase} | mouse {MousePos} | dialogue {DialogiueScript.DialogueBoxOn}");
>>>>>>> Stashed changes
        if (context.started)
            isAiming = true;
        if (context.canceled)
        {
            if (OrbCount > 0)
            {

                Rigidbody2D bullet = Instantiate(_rbBullet, transform.position, Quaternion.identity);
                bullet.linearVelocity = velocity;
                //camera shake code
                OrbCount--;
            }
            isAiming = false;
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Orb"))
        {
            OrbCount++;
            Vector2 pos = collision.transform.position;
            Instantiate(_orbAcquireParticle, pos, Quaternion.identity);

            InActiveOrbs.Add(collision.gameObject);
            int randomNum = Random.Range(1, 5);
            switch (randomNum)
            {
                case 1:
                    _audioSource.PlayOneShot(_orbPickupSound1, 0.55f);
                    break;
                case 2:
                    _audioSource.PlayOneShot(_orbPickupSound2, 1f);
                    break;
                case 3:
                    _audioSource.PlayOneShot(_orbPickupSound3, 0.55f);
                    break;
                case 4:
                    _audioSource.PlayOneShot(_orbPickupSound4, 1f);
                    break;
            }


            collision.gameObject.SetActive(false);


        }



    }
<<<<<<< Updated upstream
}
=======
}
>>>>>>> Stashed changes
