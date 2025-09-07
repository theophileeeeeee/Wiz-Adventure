using UnityEngine;
using System.Collections;

public class FinalBoss : MonoBehaviour
{
    public Transform player;
    public float speed = 2f;
    public float meleeRange = 1.5f;
    public float farAttackMinRange = 3f;
    public float farAttackMaxRange = 6f;
    public float retreatDistance = 3f;
    public int meleeDamage = 15;
    public float jumpForce = 5f;
    public int farAttackDamage = 10;
    public Transform attackPoint;
    public Transform farAttackPoint;
    public LayerMask playerLayer;
    public bool isInvincible = false;

    private Animator anim;
    private Rigidbody2D rb;
    private bool isDead = false;
    private bool isAttacking = false;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (isDead || player == null || isAttacking) return;

        float distance = Vector2.Distance(transform.position, player.position);
        
        transform.localScale = new Vector3(player.position.x > transform.position.x ? 2.5f : -2.5f, 2.5f, 2.5f);

        if (distance <= meleeRange)
        {
            rb.linearVelocity = Vector2.zero;
            anim.SetBool("Walk", false);
            StartCoroutine(MeleeAttack());
        }
        else if (distance >= farAttackMinRange && distance <= farAttackMaxRange)
        {
            rb.linearVelocity = Vector2.zero;
            anim.SetBool("Walk", false);
            StartCoroutine(FarAttack());
        }
        else
        {
            anim.SetBool("Walk", true);
            Vector2 dir = (player.position - transform.position).normalized;
            rb.linearVelocity = new Vector2(dir.x * speed, rb.linearVelocity.y);
        }
    }

    IEnumerator MeleeAttack()
    {
        isAttacking = true;
        anim.SetTrigger("MeleeAttack");

        yield return new WaitForSeconds(0.8f);

        DealMeleeDamage();

        Vector2 retreatDir = new Vector2(transform.position.x - player.position.x, 0).normalized;
        float retreatTimer = 0f;
        while (Vector2.Distance(transform.position, player.position) < retreatDistance && retreatTimer < 1.5f)
        {
            rb.linearVelocity = new Vector2(retreatDir.x * speed, rb.linearVelocity.y);
            retreatTimer += Time.deltaTime;
            yield return null;
        }

        rb.linearVelocity = Vector2.zero;
        isAttacking = false;
    }

    IEnumerator FarAttack()
    {
        isAttacking = true;
        anim.SetTrigger("FarAttack");
        yield return new WaitForSeconds(1.5f);
        isAttacking = false;
    }

    public void DealMeleeDamage()
    {
        Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, 0.5f, playerLayer);
        if (hit)
        {
            hit.GetComponent<PlayerHealth>()?.TakeDamage(meleeDamage);
        }
    }

    public void DealFarAttackDamage()
    {
        Collider2D hit = Physics2D.OverlapCircle(farAttackPoint.position, 0.5f, playerLayer);
        if (hit)
        {
            hit.GetComponent<PlayerHealth>()?.TakeDamage(farAttackDamage);
        }
    }

    public void TakeDamage(int amount)
    {
        if (isDead)return;
        if (isInvincible == false)
        {
            anim.SetTrigger("TakeDamage");
        }
        StartCoroutine(InvincibilityFrames());
    }
    IEnumerator InvincibilityFrames()
    {
        isInvincible = true;
        yield return new WaitForSeconds(2f);
        isInvincible = false;
    }

    public void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        anim.SetBool("Dead", true);
        GetComponent<Collider2D>().enabled = false;
        this.enabled = false;
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint != null)
            Gizmos.DrawWireSphere(attackPoint.position, 0.5f);

        if (farAttackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(farAttackPoint.position, 0.5f);
        }
    }
    void OnTriggerEnter2D(Collider2D other)
{
    if (isDead) return;

        if (other.CompareTag("BossJump"))
        {
            anim.SetTrigger("Jump");
           rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }
}
}
