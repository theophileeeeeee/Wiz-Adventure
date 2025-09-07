using UnityEngine;
using System.Collections;

public class Boss_1_Health : MonoBehaviour
{
    public int maxHealth = 6;
    public Boss1_Movements boss1Movements;
    public DoorManager doorManager;
    public HealthBarBoss healthBarBoss;
    public int currentHealth;
    public Animator animator;

    private bool canTakeZoneDamage = true;

    void Start()
    {
        currentHealth = maxHealth;
        GetComponent<Animator>();
        animator = GetComponent<Animator>();
        GetComponent<HealthBarBoss>();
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
        StartCoroutine(WaitForAnimationAndDestroy());
    }

    private IEnumerator WaitForAnimationAndDestroy()
    {
        yield return new WaitForSeconds(0.68f);
        Destroy(gameObject);
        doorManager.OpenDoor();
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("SwordRayon"))
        {
            TakeDamage(1);
            boss1Movements.Hurt();
        }
        else if (other.CompareTag("Z1") || other.CompareTag("Z2"))
        {
            if (canTakeZoneDamage)
            {
                TakeDamage(2);
                boss1Movements.Hurt();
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

    void Update()
    {
        if (currentHealth == 1)
        {
            healthBarBoss.Life1();
        }
        else if (currentHealth == 2)
        {
            healthBarBoss.Life2();
        }
        else if (currentHealth == 3)
        {
            healthBarBoss.Life3();
        }
        else if (currentHealth == 4)
        {
            healthBarBoss.Life4();
        }
        else if (currentHealth == 5)
        {
            healthBarBoss.Life5();
        }
    }
}
