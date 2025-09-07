using UnityEngine;

public class Zone2 : MonoBehaviour
{
    Boss1_Movements boss1Movements;

    void Start()
    { 
        boss1Movements = GetComponentInParent<Boss1_Movements>();
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            boss1Movements.Z2active();
           
        }
}
}