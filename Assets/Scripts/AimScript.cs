using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.EventSystems;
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

    private bool isAiming;

    private int fingerID;
    private Vector2 velocityDrag;

    private Vector2 startDragPos;

    private Vector2 currentDragPos;

 
    public static int OrbCount;

    public static List<GameObject> InActiveOrbs = new List<GameObject>();

    private List<RaycastResult> _raycastResults;
    private PointerEventData _pointerEventData;

   

 

    [SerializeField]
    private float maxSpeed = 10f;
    void Start()
    {
        OrbCount = 0;
        InActiveOrbs.Clear(); // necessary to clear this because once the scene reloads , the gameobejcts are destroyed but the orbs references still stay in this list, which if i try to access , it gives an error obv.
        _rb2d = GetComponent<Rigidbody2D>();
        LineRenderer = GetComponent<LineRenderer>();


        _pointerEventData = new PointerEventData(EventSystem.current);
        _raycastResults = new List<RaycastResult>();
        
    }

    // Update is called once per frame
    void Update()
    {

       
        Vector2 playerPos = transform.position;

        var touches = UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches;
        
        for(int i = 0; i< touches.Count; i++)
        { 
            _pointerEventData.position = touches[i].screenPosition;

            if (touches[i].phase == UnityEngine.InputSystem.TouchPhase.Began && !isAiming && !isOverUI() && !DialogiueScript.DialogueBoxOn)
            {
                fingerID = touches[i].touchId;
               
                isAiming= true; 
            }

            if (!isAiming || touches[i].touchId != fingerID)
                continue;


            startDragPos = touches[i].startScreenPosition;

            currentDragPos = touches[i].screenPosition;

            float fullDrag = Screen.height * 0.25f;
            velocityDrag = (startDragPos - currentDragPos) / fullDrag * maxSpeed;
            velocityDrag = Vector2.ClampMagnitude(velocityDrag, maxSpeed);


            if (touches[i].phase == UnityEngine.InputSystem.TouchPhase.Canceled)
            {
                isAiming = false;
                
            }

            if (touches[i].phase == UnityEngine.InputSystem.TouchPhase.Ended)
            {
                isAiming = false;
                Fire();
            }



          

           

           

        }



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

            LineRenderer.SetPosition(i, playerPos + velocityDrag * t + 0.5f * Physics2D.gravity * t * t);
        }

    }

    private bool isOverUI()
    {
        EventSystem.current.RaycastAll(_pointerEventData, _raycastResults);
        if (_raycastResults.Count == 0)
        {
            return false;
        }
        return true;
    }

    public void Fire()
    {
        
            if (OrbCount > 0)
            {

                Rigidbody2D bullet = Instantiate(_rbBullet, transform.position, Quaternion.identity);
                bullet.linearVelocity = velocityDrag;
                //camera shake code
                OrbCount--;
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
                    _audioSource.PlayOneShot(_orbPickupSound1,0.55f);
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


    protected void OnEnable()
    {
        EnhancedTouchSupport.Enable();  
    }

    protected void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }
}
