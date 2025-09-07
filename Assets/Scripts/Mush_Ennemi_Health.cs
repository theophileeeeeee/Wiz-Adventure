using UnityEngine;
using System.Collections;

public class Mush_Ennemi_Health : MonoBehaviour
{
    public int maxHealth = 6;
    public Mush_Ennemi_Movements mush_Ennemi_Movements;
    public int currentHealth;
    public Animator animator;

    private bool canTakeZoneDamage = true;

    void Start()
    {
        currentHealth = maxHealth;
        GetComponent<Animator>();
        animator = GetComponent<Animator>();
    }
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

    }

    public void Die()
    {
        animator.SetTrigger("Die");
        if (mush_Ennemi_Movements != null)
            mush_Ennemi_Movements.enabled = false;
       
        StartCoroutine(WaitForAnimationAndDestroy());
    }

    private IEnumerator WaitForAnimationAndDestroy()
    {
        yield return new WaitForSeconds(1.02f);
        if (mush_Ennemi_Movements != null)
            mush_Ennemi_Movements.enabled = true;
        Destroy(gameObject);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("SwordRayon"))
        {
            TakeDamage(1);
            mush_Ennemi_Movements.Hurt();
        }
        else if (other.CompareTag("Z1") || other.CompareTag("Z2"))
        {
            if (canTakeZoneDamage)
            {
                TakeDamage(2);
                mush_Ennemi_Movements.Hurt();
                StartCoroutine(ZoneDamageCooldown());
            }
        }
    }

    private IEnumerator ZoneDamageCooldown()
    {
        canTakeZoneDamage = false;
        yield return new WaitForSeconds(0.8f);
        canTakeZoneDamage = true;
    }


}

