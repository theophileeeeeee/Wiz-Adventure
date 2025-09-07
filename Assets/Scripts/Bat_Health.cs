using UnityEngine;
using System.Collections;

public class Bat_Health : MonoBehaviour
{
    public HealthBar_Bat healthBarBat;
    public int maxHealth = 2;
    public Bat_Patrol batPatrol;
    public int currentHealth;
    public static Bat_Health instance;
    public Animator animator;

    void Start()
    {
        currentHealth = maxHealth;
        GetComponent<Animator>();
        animator = GetComponent<Animator>();
    }
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if(currentHealth <= 0)
        {
            Die();
            batPatrol.SetActiveFalse();
            return;
        }

    }

    public void Die()
    {
        animator.SetTrigger("Die");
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
            healthBarBat.MidleLife();
        }
        else if (other.CompareTag("Z1"))
        {
            TakeDamage(2);
        }
        else if (other.CompareTag("Z2"))
        {
            TakeDamage(2);
        }
    }
}