using UnityEngine;

public class Attack_Boss_1 : MonoBehaviour
{
 Boss1_Movements boss1Movements;
   public PlayerMovement playerMovement;

    void Start()
    { 
        boss1Movements = GetComponentInParent<Boss1_Movements>();
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (playerMovement == null)
                playerMovement = FindAnyObjectByType<PlayerMovement>();
            boss1Movements.A1active();
            if (playerMovement != null)
                playerMovement.Boss_Punch();
            else
                Debug.LogWarning("PlayerMovement introuvable dans la scène active !");
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            boss1Movements.EndAttack1();
            boss1Movements.Z2active();
        }
    }
}
