using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public class DialogueManager : MonoBehaviour
{
    [System.Serializable]
    public struct DialogueLine
    {
        public string text;      
        public Sprite character; 
    }

    public DialogueLine[] lines; 
    public TextMeshProUGUI dialogueText; 
    public SpriteRenderer characterRenderer; 

    private int currentIndex = 0;

    void OnEnable() 
    {
        currentIndex = 0;
        UpdateDialogue();
    }

    void Update()
    {
        
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            currentIndex++;
            if (currentIndex < lines.Length)
            {
                UpdateDialogue();
            }
            else
            {
                
                Debug.Log("Диалог окончен");
            }
        }
    }

    void UpdateDialogue()
    {
        dialogueText.text = lines[currentIndex].text;
        characterRenderer.sprite = lines[currentIndex].character;

        
        characterRenderer.enabled = (lines[currentIndex].character != null);
    }
}
