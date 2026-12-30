using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementOLD : MonoBehaviour
{

    [SerializeField]
    private Rigidbody2D _rb2d;

    [SerializeField]
    private float _speed = 10f;

    private Vector2 _axis;
    private float _horizontalAxis;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb2d = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {

         _horizontalAxis = Input.GetAxisRaw("Horizontal");
   

       
    }

    private void FixedUpdate()
    {

        _axis = new Vector2(_horizontalAxis * _speed, _rb2d.linearVelocity.y);
        _rb2d.linearVelocity = _axis;
    }
}
