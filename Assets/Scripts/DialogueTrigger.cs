using UnityEngine;
using UnityEngine.UI;

public class DialogueTrigger : MonoBehaviour
{
    public Dialogue dialogue;

    private bool isInRange;
    public GameObject questMAJ1;
    public int questMAJ1Value;

    private void Awake()
    {
        if (questMAJ1 != null)
        {
            questMAJ1.SetActive(false);
        }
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
            PlayerPrefs.SetInt("QuestMAJ1", 1);
            if (questMAJ1!=null)
            {
                questMAJ1.SetActive(true);
            }
        }
    }

    void TriggerDialogue()
    {
        DialogueManager.instance.StartDialogue(dialogue);
    }
    public void DesactiveTrigger()
    {
        gameObject.SetActive(false);
    }
    void Update()
    {
        questMAJ1Value = PlayerPrefs.GetInt("QuestMAJ1", 0);
        if (PlayerPrefs.GetInt("QuestMAJ1") == 0)
        {
            if (questMAJ1 != null)
            {
                questMAJ1.SetActive(false);
            }
        }
        else if (PlayerPrefs.GetInt("QuestMAJ1") != 0)
        {
            if (questMAJ1 != null)
            {
                questMAJ1.SetActive(true);
            }
        }
    }
}
