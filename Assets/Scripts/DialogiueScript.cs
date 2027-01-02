using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.SceneManagement;

public class DialogiueScript : MonoBehaviour
{

    

    public TextMeshProUGUI textComponent;


    public static bool DialogueBoxOn;
    public string[] lines;

    [SerializeField]
    private float textSpeed;

    
    int index;
    int lastIndex;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textComponent.text = string.Empty;
        StartDialogue();
        
    }

    // Update is called once per frame
    void Update()
    {

        

        var touches = UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches;
        foreach(var touch in touches)
        {
            if (touch.phase != UnityEngine.InputSystem.TouchPhase.Began)
                continue;

            if (textComponent.text == lines[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = lines[index];
            }
            break;
        }
   
        
    }

    void StartDialogue()
    {
        int deaths = PlayerMovementNEW.timesDied;

        if (deaths == 2)
        {
            index = lines.Length - 3;
            lastIndex = index;
        }
        else if (deaths == 4 || deaths == 5)
        {
            index = lines.Length - 2;
            lastIndex = index;
        }
        else if (deaths == 6)
        {
            index = lines.Length - 1;
            lastIndex = index;
        }
        else
        {
            index = 0;
            lastIndex = lines.Length-4;
        }

        StartCoroutine(TypeLine());
    }


    IEnumerator TypeLine()
    {

        foreach(char c in lines[index].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void NextLine()
    {
        if (index < lastIndex)
        {
            index++;
            textComponent.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
    protected void OnEnable()
    {
        DialogueBoxOn = true;
        EnhancedTouchSupport.Enable();
    }

    protected void OnDisable()
    {

        DialogueBoxOn = false;
        EnhancedTouchSupport.Disable();    
    }

}
