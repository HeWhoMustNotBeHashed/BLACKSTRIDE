
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndCreditScript : MonoBehaviour
{


   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        

    }

    public void restartButton()
    {
        PlayerMovementNEW.timesDied = 0;
        DeathScreenScript.lives = DeathScreenScript.maxLives;
        SceneManager.LoadScene(1);
    }

    public void quitButton()
    {
        Application.Quit();
    }
}
