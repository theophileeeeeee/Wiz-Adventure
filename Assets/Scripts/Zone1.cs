using UnityEngine;

public class Zone1 : MonoBehaviour
{
    Boss1_Movements boss1Movements;

    void Start()
    { 
        boss1Movements = GetComponentInParent<Boss1_Movements>();
        if (boss1Movements != null)
        {
            Debug.Log("Boss1_Movements trouvé sur : " + boss1Movements.gameObject.name);
        }
        else
        {
            Debug.LogError("Boss1_Movements n'a pas été trouvé au démarrage dans les parents de Zone1. Vérifie la hiérarchie dans l'éditeur Unity.");
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (boss1Movements != null)
            {
                boss1Movements.Z1active();
            }
            else
            {
                Debug.LogError("Boss1_Movements n'a pas été trouvé dans les parents de Zone1. Vérifie la hiérarchie dans l'éditeur Unity.");
            }
        }
    }
}
