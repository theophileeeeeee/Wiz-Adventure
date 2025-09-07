using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    public int maxHealth = 10;
    public int currentHealth;
    public static BossHealth instance;
    public Animator animator;
    public Slider slider;
    public BossBar BossBar;
    public DeclenchFight declenchFight;
    public bool isInvincible = false;

    void Start()
    {
        currentHealth = maxHealth;
        GetComponent<Animator>();
        animator = GetComponent<Animator>();
    }
    public void TakeDamage(int damage)
    {
        if (isInvincible == false)
        {
            currentHealth -= damage;
        }
        BossBar.SetHealth(currentHealth);
        if(currentHealth <= 0)
        {
            Die();
            declenchFight.StopFight();
            return;
        }
    }
    IEnumerator InvincibilityFrames()
    {
        isInvincible = true;
        yield return new WaitForSeconds(2f);
        isInvincible = false;
    }

    public void Die()
    {
        animator.SetTrigger("Dead");
        StartCoroutine(WaitForAnimationAndDestroy());
    }

    private IEnumerator WaitForAnimationAndDestroy()
    {
        yield return new WaitForSeconds(0.71f);
        Destroy(gameObject);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("SwordRayon"))
        {
            TakeDamage(1);
            if (isInvincible == false)
            {
                animator.SetTrigger("TakeDamage");
            }
            StartCoroutine(InvincibilityFrames());
        }
        else if (other.CompareTag("Z1"))
        {
            TakeDamage(2);
            if (isInvincible == false)
            {
                animator.SetTrigger("TakeDamage");
            }
            StartCoroutine(InvincibilityFrames());
        }
        else if (other.CompareTag("Z2"))
        {
            TakeDamage(2);
            if (isInvincible == false)
            {
                animator.SetTrigger("TakeDamage");
            }
            StartCoroutine(InvincibilityFrames());
        }
    }
}