using System.Collections;
using System.Linq;
using NUnit.Framework;
using NUnit.Framework.Internal;
using TMPro;
using UnityEngine;

public class Dialogue : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI talkingIndicator;
    [SerializeField] private string testString;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        NewDialogue(testString);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void NewDialogue(string text)
    {
        StartCoroutine(NewTextAnimation(text));
    }

    //wojow dit is zo cool ja
    private IEnumerator NewTextAnimation(string text)
    {
        string[] textAsArr = text.Split(" ");
        string currentString = "";

        int talkingIndicatorDots = 0;

        for(int i = 0; i < textAsArr.Length; i++)
        {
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
    }
}
