using UnityEngine;

public class Attack_Mush_2 : MonoBehaviour
{
    Mush_Ennemi_Movements mush_Ennemi_Movements;

    public PlayerMovement playerMovement;
    void Start()
    {
        mush_Ennemi_Movements = GetComponentInParent<Mush_Ennemi_Movements>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            //mush_Ennemi_Movements.A2active();
        }  
            
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            mush_Ennemi_Movements.EndAttack1();
            //mush_Ennemi_Movements.Z2active();
        }
    }
}