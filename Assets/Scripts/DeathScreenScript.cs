
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScreenScript : MonoBehaviour
{

    
    public static int maxLives = 7;
    public static int lives = maxLives;

    [SerializeField]
    private GameObject DeathScreen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if(lives<=0)   
            DeathScreen.SetActive(true);
        
    }

    public void restartButton()
    {
        PlayerMovementNEW.timesDied = 0;
        lives = maxLives;
        SceneManager.LoadScene(1);
    }
    
    public void quitButton()
    {
        Application.Quit(); 
    }
}
