using UnityEngine;

public class MovingPlatformScript : MonoBehaviour
{

    
    [SerializeField]
    private float speedX = 1.0f;

    [SerializeField]
    private float speedY = 0.0f;

    Vector3 velocity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        

    }

    // Update is called once per frame
    void Update()
    {
        velocity = new Vector3(speedX*Time.deltaTime, speedY*Time.deltaTime, 0);
        transform.position += velocity;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Inverter"))
        {
            speedX *= -1.0f;
            speedY *= -1.0f;

        }
        
    }
}
