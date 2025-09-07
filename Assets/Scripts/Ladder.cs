using UnityEngine;
using UnityEngine.UI;

public class Ladder : MonoBehaviour
{
    private bool isInRange;
    private PlayerMovement playerMovement;

    public BoxCollider2D ladderCollider;
    public BoxCollider2D topCollider;
    public Text interactUI;

    void Awake()
    {
        playerMovement = GameObject.FindWithTag("Player").GetComponent<PlayerMovement>();
        interactUI = GameObject.FindWithTag("InteractUI").GetComponent<Text>();
    }

    void Update()
    {
        if (isInRange && Input.GetKeyDown(KeyCode.E))
        {
            playerMovement.isClimbing = !playerMovement.isClimbing;
            ladderCollider.isTrigger = true;
            topCollider.isTrigger = playerMovement.isClimbing;
            playerMovement.rb.linearVelocity = Vector2.zero;
        }

        if (playerMovement.isClimbing)
        {
            float verticalMovement = Input.GetAxis("Vertical") * playerMovement.climbSpeed;
            playerMovement.rb.linearVelocity = new Vector2(0, verticalMovement);
            playerMovement.animator.SetBool("isClimbing", true);
        }
        else
        {
            playerMovement.animator.SetBool("isClimbing", false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            interactUI.enabled = true;
            isInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isInRange = false;
            playerMovement.isClimbing = false;
            playerMovement.animator.SetBool("isClimbing", false);
            topCollider.isTrigger = false;
            interactUI.enabled = false;
        }
    }
}