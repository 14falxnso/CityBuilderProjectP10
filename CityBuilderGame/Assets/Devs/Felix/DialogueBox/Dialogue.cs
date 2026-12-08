using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Dialogue : MonoBehaviour
{
    public static Dialogue Instance;

    private void Awake() {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    
    //dit is voor de test!!!
    [SerializeField] private TextAsset dialogueJson;
    //dit is forreal jaja
    public List<DialoguePart> dialogueParts = new List<DialoguePart>();


    public List<DialogueLine> allLines = new List<DialogueLine>();
    [SerializeField] private float timeBetweenLines = 0.05f;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI talkingIndicator;
    [SerializeField] private string testString;
    [SerializeField] private int currentDialogue = 0;

    [SerializeField] private List<Character> characters = new List<Character>();

    [SerializeField] private Image characterImage;
    [SerializeField] private TextMeshProUGUI characterName;

    [SerializeField] private CanvasGroup canvasGroup;


    private bool isSkipPressed = false;
    private bool isReadyForNextText = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvasGroup.alpha = 0f;
        StartCoroutine(StartDelayTest());
    }

    private IEnumerator StartDelayTest()
    {
        yield return new WaitForSeconds(1.5f);
        StartDialogue("Test");
    }

    private void JSONtoDialogue(TextAsset asset)
    {
        if(allLines.Count > 0)
        {
            allLines.Clear();
        }

        DialogueData data = JsonUtility.FromJson<DialogueData>(asset.text);
        allLines = data.lines;
    }

    public void SkipDialogue()
    {
        if(currentDialogue > allLines.Count - 1)
        {
            Debug.Log("dialogue ended!!!");
            EndDialogue();
            return;
        }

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
        canvasGroup.alpha = 1f;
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

    public void StartDialogue(string dialogueName)
    {
        DialoguePart part = dialogueParts.Find(x => x.name == dialogueName);

        if(part == null)
        {
            Debug.LogError("nope niet gevonden ):");
            return;
        }

        currentDialogue = 0;
        JSONtoDialogue(part.textAsset);
        NewDialogue(allLines[currentDialogue]);
    }

    private void EndDialogue()
    {
        allLines.Clear();
        currentDialogue = 0;
        canvasGroup.alpha = 0f;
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

[System.Serializable]
public class DialoguePart
{
    public string name;
    public TextAsset textAsset;
}