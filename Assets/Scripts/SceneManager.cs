
using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneScript : MonoBehaviour
{
    private int CurrentScene;
    private int TotalScenes;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TotalScenes = SceneManager.sceneCountInBuildSettings;
    }

    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            CurrentScene = SceneManager.GetActiveScene().buildIndex;
            if (CurrentScene == TotalScenes-1)
            {
                SceneManager.LoadScene(0);
            }
            else
            {
                Debug.Log("Next Level!");
                SceneManager.LoadScene(CurrentScene + 1);
            }
            
        }
    }
}
