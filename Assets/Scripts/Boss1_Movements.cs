using UnityEngine;

public class Boss1_Movements : MonoBehaviour
{
  public DoorManager doorManager;
    public float moveSpeed = 2f;
    public SpriteRenderer spriteRenderer;
    private bool moveLeft = false;
    private bool moveRight = false;
    private bool isAttacking = false;
    private bool attackCoroutineRunning = false;
    private Animator animator;
    private int attackHash;

    private enum BossAnimState { Idle, Walk, Attack }

    private void SetAnimState(BossAnimState state)
    {
        if (animator == null) return;
        animator.SetBool("Attack", false);
        animator.SetBool("Walk", false);
        switch (state)
        {
            case BossAnimState.Attack:
                animator.SetBool("Attack", true);
                break;
            case BossAnimState.Walk:
                animator.SetBool("Walk", true);
                break;
            case BossAnimState.Idle:
            default:
                
                break;
        }
    }

    void Start()
    {
        animator = GetComponent<Animator>();
        attackHash = Animator.StringToHash("AttackTrigger");
        SetAnimState(BossAnimState.Idle);
    }

    
    public void Z1active()
    {
        
        if (isAttacking != true)
        {
            moveLeft = true;
            moveRight = false;
        }
        spriteRenderer.flipX = false;
    }

    public void Z2active()
    {
        if (isAttacking != true)
        {
            moveLeft = false;
            moveRight = true;
        }
            spriteRenderer.flipX = true;
        
    }

    public void A1active()
    {
        if (!isAttacking && !attackCoroutineRunning)
        {
            isAttacking = true;
            moveLeft = false;
            moveRight = false;
            SetAnimState(BossAnimState.Attack);
            Debug.Log("A1active: Attaque lancée");
            StartCoroutine(AttackCoroutine(0.63f));
        }
    }

    public void A2active()
    {
        if (!isAttacking && !attackCoroutineRunning)
        {
            isAttacking = true;
            moveLeft = false;
            moveRight = false;
            SetAnimState(BossAnimState.Attack);
            Debug.Log("A2active: Attaque lancée");
            StartCoroutine(AttackCoroutine(0.63f));
        }
    }

    private System.Collections.IEnumerator AttackCoroutine(float duration)
    {
        attackCoroutineRunning = true;
        yield return new WaitForSeconds(duration);
        EndAttack1();
        attackCoroutineRunning = false;
    }

    public void EndAttack1()
    {
        if (isAttacking)
        {
            isAttacking = false;
            Debug.Log("EndAttack");
        }
    }
    public void Hurt()
    {
        animator.SetTrigger("Hurt");
    }

    void Update()
    {
        if (isAttacking)
        {
            SetAnimState(BossAnimState.Attack);
            return;
        }

        bool moved = false;
        Vector3 pos = transform.position;

        if (moveLeft)
        {
            pos.x += -moveSpeed * Time.deltaTime;
            moved = true;
            SetAnimState(BossAnimState.Walk);
            spriteRenderer.flipX = false;
        }
        else if (moveRight)
        {
            pos.x += moveSpeed * Time.deltaTime;
            moved = true;
            SetAnimState(BossAnimState.Walk);
            spriteRenderer.flipX = true;
        }
        else
        {
            SetAnimState(BossAnimState.Idle);
        }
        if (moved)
            transform.position = pos;
    }
   
}
