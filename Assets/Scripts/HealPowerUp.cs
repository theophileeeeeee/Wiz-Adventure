using UnityEngine;

public class HealPowerUp : MonoBehaviour
{
    public int healthPoints;
    public AudioClip healSound;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (PlayerHealth.instance.currentHealth != PlayerHealth.instance.maxHealth)
            {

                PlayerHealth.instance.HealPlayer(healthPoints);
                Destroy(gameObject);
            }
            AudioSource.PlayClipAtPoint(healSound, transform.position);
            Destroy(gameObject);
        } 
    }
}
