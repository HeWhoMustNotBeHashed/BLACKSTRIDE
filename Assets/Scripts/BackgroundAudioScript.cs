using UnityEngine;
using UnityEngine.SceneManagement;
public class BackgroundAudioScript : MonoBehaviour
{

    private static BackgroundAudioScript instance;
   
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }


        instance = this;
        DontDestroyOnLoad(gameObject);
            
    }

    private void Update()
    {
        int EndCreditSceneNumber = SceneManager.sceneCountInBuildSettings-1;
        if(SceneManager.GetActiveScene().buildIndex == EndCreditSceneNumber || DeathScreenScript.lives <= 0 ) 
            {
            Destroy(gameObject);
            }
        
    }


}
