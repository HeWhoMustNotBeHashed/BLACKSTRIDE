using UnityEngine;
public class LivesDisplayScript : MonoBehaviour
{

    [SerializeField]
    private GameObject[] icons;

   
    private int _lives;
    
   

    // Update is called once per frame
    void Update()
    {
        _lives = DeathScreenScript.lives;
       
        for(int i = 0; i< icons.Length; i++)
        {
            if (i > _lives - 1)
                icons[i].SetActive(false);
        }
        
    
    }
}
