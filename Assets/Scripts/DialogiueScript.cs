using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Timeline.Actions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.SceneManagement;

public class DialogiueScript : MonoBehaviour
{

    

    public TextMeshProUGUI textComponent;


    public static bool DialogueBoxOn;
    public string[] lines;

    [SerializeField]
    private float textSpeed;

    [SerializeField]
    private InputActionReference clickAction;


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

     
        
    }

    private void MouseClick(InputAction.CallbackContext context)
    {
        if (textComponent.text == lines[index])
        {
            NextLine();
        }
        else
        {
            StopAllCoroutines();
            textComponent.text = lines[index];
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
        else if (deaths == 4)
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
    private void OnEnable()
    {
        DialogueBoxOn = true;
        clickAction.action.performed += MouseClick;
        clickAction.action.Enable();
    }

    private void OnDisable()
    {
        DialogueBoxOn = false;
        clickAction.action.performed -= MouseClick;
    }
}
