using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Dialogue : MonoBehaviour
{
    [SerializeField] private TextAsset dialogueJson;
    public List<DialogueLine> allLines = new List<DialogueLine>();
    [SerializeField] private float timeBetweenLines = 0.05f;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI talkingIndicator;
    [SerializeField] private string testString;
    [SerializeField] private int currentDialogue = 0;

    [SerializeField] private List<Character> characters = new List<Character>();

    [SerializeField] private Image characterImage;
    [SerializeField] private TextMeshProUGUI characterName;


    private bool isSkipPressed = false;
    private bool isReadyForNextText = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        JSONtoDialogue();
        NewDialogue(allLines[currentDialogue]);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void JSONtoDialogue()
    {
        DialogueData data = JsonUtility.FromJson<DialogueData>(dialogueJson.text);
        allLines = data.lines;
    }

    public void SkipDialogue()
    {
        //dit gaat werken trust
        if (!isReadyForNextText)
        {
            isSkipPressed = true;
        }

        if (isReadyForNextText)
        {
            currentDialogue++;
            NewDialogue(allLines[currentDialogue]);

            isReadyForNextText = false;
        }
    }

    private void NewDialogue(DialogueLine line)
    {
        StartCoroutine(NewTextAnimation(line.text));

        //vindt de image jaja
        characterImage.sprite = characters.Find((x) => x.name == line.character).image;
        characterName.text = line.character;
    }

    //wojow dit is zo cool ja
    private IEnumerator NewTextAnimation(string text)
    {
        yield return new WaitForSeconds(timeBetweenLines);

        isSkipPressed = false;

        string[] textAsArr = text.Split(" ");
        string currentString = "";

        int talkingIndicatorDots = 0;

        dialogueText.text = "";

        for(int i = 0; i < textAsArr.Length; i++)
        {
            // >2 omdat het anders goofy is?
            if (isSkipPressed && i > 4)
            {
                yield return new WaitForSeconds(0.1f);

                dialogueText.text = text;
                ReadyForNextText();

                isSkipPressed = false;

                yield break;
            }

            currentString += textAsArr[i] + " ";
            dialogueText.text = currentString;

            //dit is voor die puntjes
            //zodat je kan zien dat je kan skippen door SPACE te drukken a niffo
            talkingIndicator.text = "";
            for(int j = 0; j < talkingIndicatorDots; j++)
            {
                talkingIndicator.text += ".";
                yield return new WaitForFixedUpdate();
            }

            //yoyoy tellen en resetten
            //zo mooi 
            talkingIndicatorDots++;

            if(talkingIndicatorDots == 4)
            {
                talkingIndicatorDots = 0;
            }

            yield return new WaitForSeconds(0.1f);
        }

        yield return new WaitForSeconds(0.1f);
        ReadyForNextText();
    }

    private void ReadyForNextText()
    {
        talkingIndicator.text = "->";
        isReadyForNextText = true;
        isSkipPressed = false;
    }
}

[System.Serializable]
public class DialogueLine
{
    public string character;
    public string text;
}

[System.Serializable]
public class DialogueData
{
    public List<DialogueLine> lines;
}

[System.Serializable]
public class Character
{
    public string name;
    public Sprite image;
}