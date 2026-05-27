using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Dialogue : MonoBehaviour
{
    [Header("UI Element")]
    public TextMeshProUGUI dialogueText; 

    [Header("Dialogue Data")]
    public string[] lines;

    [Header("Timings")]
    public float textSpeed = 0.03f;
    public float autoAdvanceDelay = 2.0f; 

    private int index;

    void Start()
    {
        dialogueText.text = string.Empty;
        startDialogue();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (dialogueText.text == lines[index])
            {
                StopAllCoroutines();
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                dialogueText.text = lines[index];
                StartCoroutine(WaitAndAdvance());
            }
        }
    }

    void startDialogue()
    {
        index = 0;
        StartCoroutine(lineIterator());
    }

    IEnumerator lineIterator()
    {
        foreach (char c in lines[index].ToCharArray())
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(textSpeed);
        }

        yield return new WaitForSeconds(autoAdvanceDelay);
        NextLine();
    }

    IEnumerator WaitAndAdvance()
    {
        yield return new WaitForSeconds(autoAdvanceDelay);
        NextLine();
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            dialogueText.text = string.Empty;
            StartCoroutine(lineIterator());
        }
        else
        {
            gameObject.SetActive(false); 
        }
    }
}