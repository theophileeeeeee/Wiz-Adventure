using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class FinalDialogueTrigger : MonoBehaviour
{
    public Dialogue dialogue;

    private bool isInRange;

    public int questMAJ1Value;

    private void Awake()
    {

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            TriggerDialogue();

        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            DialogueManager.instance.EndDialogue();
        }
    }
    void TriggerDialogue()
    {
        DialogueManager.instance.StartDialogue(dialogue);
    }


}
