using UnityEngine;

public class PortalScript : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem _orbCountResetParticle;
    

  

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Instantiate(_orbCountResetParticle, transform.position, Quaternion.identity);
            AimScript.OrbCount = 0;
            for (int i = 0; i < AimScript.InActiveOrbs.Count; i++)
            {
                AimScript.InActiveOrbs[i].SetActive(true);
            }
            AimScript.InActiveOrbs.Clear();
        }
    }
}
