using UnityEngine;

public class Zone_Mush2 : MonoBehaviour
{
    Mush_Ennemi_Movements boss1Movements;

    void Start()
    { 
        boss1Movements = GetComponentInParent<Mush_Ennemi_Movements>();
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            //boss1Movements.Z2active();
           
        }
}
}
