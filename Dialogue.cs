two components version


using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI textComponent1, textComponent2;
    public string[] lines;
    public string[] char_name;
    public float textSpeed;
    int index;
    // Start is called before the first frame update
    void Start()
    {
        textComponent1.text = string.Empty;
        textComponent2.text = string.Empty;
        startDialogue();
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetMouseButtonDown(0))
        {

            if (textComponent2.text == lines[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textComponent2.text = lines[index];
            }
        }
    }

    void startDialogue()
    {
        index = 0;
        textComponent1.text = char_name[index];
        StartCoroutine(lineIterator());
    }

    IEnumerator lineIterator()
    {
        foreach (char c in lines[index].ToCharArray())
        {
            textComponent2.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            textComponent1.text = char_name[index];
            textComponent2.text = string.Empty;
            StartCoroutine(lineIterator());
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
