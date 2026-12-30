using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
public class AimScript : MonoBehaviour
{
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
    

    [SerializeField]
    private float maxSpeed = 10f;
    void Start()
    {
        OrbCount = 0;
        _rb2d = GetComponent<Rigidbody2D>();
        LineRenderer = GetComponent<LineRenderer>();
        
    }

    // Update is called once per frame
    void Update()
    {
        WorldPos = Camera.main.ScreenToWorldPoint(MousePos);
        Vector2 playerPos = transform.position;

        velocity = (WorldPos - playerPos) * power;

        velocity = Vector2.ClampMagnitude(velocity, maxSpeed);
        
        if (!isAiming)
        {
            LineRenderer.positionCount = 0;
            return;
        }
        else
            LineRenderer.positionCount = 40;

        for (int i = 0; i < 40; i++)
        {
            
            float t = i * 0.05f;
           
            LineRenderer.SetPosition(i, playerPos + velocity * t + 0.5f * Physics2D.gravity * t * t);
        }


    }

    public void OnAim(InputAction.CallbackContext context)
    {
        MousePos = context.ReadValue<Vector2>();

    }

    public void OnShoot(InputAction.CallbackContext context)
    {
        if (context.started)
            isAiming = true;
        if (context.canceled)
        {
            if (OrbCount > 0)
            {

                Rigidbody2D bullet = Instantiate(_rbBullet, transform.position, Quaternion.identity);
                bullet.linearVelocity = velocity;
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
            Destroy(collision.gameObject);
        }
            

        
    }
}
