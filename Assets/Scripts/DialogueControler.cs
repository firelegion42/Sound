using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class DialogueControler : MonoBehaviour
{
    [SerializeField] private GameObject dialogueWindow;

    [SerializeField] private TextMeshProUGUI[] texts;

    [SerializeField] AK.Wwise.Event[] wwiseEvents;

     private int index;

    public void StartDialogue()
    {
        index = 0;
        dialogueWindow.SetActive(true);
        ShowPhrase();
    }


    public void NextPhrase()
    {
        index++;
        if(index >= wwiseEvents.Length)
        {
            dialogueWindow.SetActive(false);
        }
        else
        {
            ShowPhrase();
        }
    }

    private void ShowPhrase()
    {
        for (int i = 0; i < texts.Length; i++)
        {
            if (i == index)
            {
                texts[i].gameObject.SetActive(true);
            }
            else
            {
                texts[i].gameObject.SetActive(false);
            }
        }


        wwiseEvents[index].Post(gameObject);
    }
}
