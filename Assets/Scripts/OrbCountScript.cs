using UnityEngine;
using TMPro;
public class OrbCountScript : MonoBehaviour
{



    [SerializeField]
    private TMP_Text OrbCount;

    private int _orbs;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

       
        OrbCount = GetComponent<TMP_Text>();

    }

    // Update is called once per frame
    void Update()
    {
      
        _orbs = AimScript.OrbCount;
     
        OrbCount.text = "Orbs: " + _orbs;
    }
}
