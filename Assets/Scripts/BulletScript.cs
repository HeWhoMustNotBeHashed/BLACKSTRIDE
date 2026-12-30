
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    
    void Start()
    {
        Destroy(gameObject, 3f);
  
        
    }

    private void OnTriggerEnter2D(UnityEngine.Collider2D collision)
    {
       

        if(collision.TryGetComponent(out PlatformScript script))
        {
            script.paint();
            Destroy(gameObject);
        }

        if (collision.CompareTag("Ground"))
        {
            Debug.Log("It it a ground!");
            Destroy(gameObject);
        }
    }
}
