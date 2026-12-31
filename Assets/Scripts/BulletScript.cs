
using UnityEngine;

public class BulletScript : MonoBehaviour
{

    [SerializeField]
    private ParticleSystem _splashParticle;
    void Start()
    {
        Destroy(gameObject, 3f);
  
        
    }

    private void OnTriggerEnter2D(UnityEngine.Collider2D collision)
    {
       

        if(collision.TryGetComponent(out PlatformScript script))
        {
            Vector2 pos = transform.position;
            Instantiate(_splashParticle, pos, Quaternion.identity);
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
