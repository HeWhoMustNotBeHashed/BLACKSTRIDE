using UnityEngine;
using TMPro;
public class LivesScript : MonoBehaviour
{

    

    [SerializeField]
    private TMP_Text myText;

   
    private int _lives;
 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        myText = GetComponent<TMP_Text>();
        
        
    }

    // Update is called once per frame
    void Update()
    {
        _lives = PlayerMovementNEW.lives;
       
        myText.text = "Lives: "+_lives;
    
    }
}
