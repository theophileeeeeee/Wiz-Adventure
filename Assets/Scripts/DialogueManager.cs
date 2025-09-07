using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DialogueManager : MonoBehaviour
{
    public Text nameText;
    public Text dialogueText;
    public IrisMaskController irisMaskController;
    public Animator animator;
    public DeclenchFight declenchFight;

    private Queue<string> sentences;
    public GameObject sandra;
    public GameObject master;

    public static DialogueManager instance;
    public DialogueTrigger dialogueTrigger;
    public float DialogueNumber;
    private void Awake()
    {
        dialogueTrigger = FindFirstObjectByType<DialogueTrigger>();
        if (instance != null)
        {
            Debug.LogWarning("Il y a plus d'une instance de DialogueManager dans la scène");
            return;
        }
        if (irisMaskController != null)
        {
            irisMaskController.gameObject.SetActive(false);
        }
        instance = this;

        sentences = new Queue<string>();
    }

    public void StartDialogue(Dialogue dialogue)
    {
        
        Debug.Log("Début du dialogue avec " + dialogue.name);
        if (irisMaskController != null)
        {
            irisMaskController.gameObject.SetActive(true);
        }
        nameText.text = dialogue.name;
        sentences.Clear();
        animator.SetBool("Isopen", true);
        foreach (string sentence in dialogue.sentences)
        {
            sentences.Enqueue(sentence);
        }
     DisplayNextSentence();
    }

    public void DisplayNextSentence()
    {
        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }

        string sentence = sentences.Dequeue();
        StopAllCoroutines();
        StartCoroutine(TypeSentence(sentence));
    }

    IEnumerator TypeSentence(string sentence)
    {
        dialogueText.text = "";
        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(0.01f);
        }
    }

    public void EndDialogue()
    {
      PlayerPrefs.SetInt("Dialogue", PlayerPrefs.GetInt("Dialogue", 0) + 1);

        if (dialogueTrigger != null)
        {
            dialogueTrigger.DesactiveTrigger();
        }
        if(animator != null)
        {
            animator.SetBool("Isopen", false);
        }
        StartCoroutine(EndGame());
        
    }
    IEnumerator EndGame()
    {

        yield return new WaitForSeconds(0.2f);
        if (irisMaskController != null)
        {
            irisMaskController.CloseIris();
        }
        yield return new WaitForSeconds(2.8f);
        if (declenchFight != null)
        {
            declenchFight.GOTOCREDITS();
        }
    }

    void Update()
    {
        DialogueNumber = PlayerPrefs.GetInt("Dialogue", 0);
        if (Input.GetKeyDown(KeyCode.S))
        {
            DisplayNextSentence();
        }
        if ((PlayerPrefs.GetInt("Dialogue", 0) != 0) && sandra != null)
        {
       sandra.SetActive(false);
        }

    }
}
