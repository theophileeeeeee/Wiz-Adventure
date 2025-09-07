using UnityEngine;

public class Zone_Mush1 : MonoBehaviour
{
    Mush_Ennemi_Movements mush_Ennemi_Movements;

    void Start()
    { 
        mush_Ennemi_Movements = GetComponentInParent<Mush_Ennemi_Movements>();
        if (mush_Ennemi_Movements != null)
        {
            Debug.Log("Boss1_Movements trouvé sur : " + mush_Ennemi_Movements.gameObject.name);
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
            if (mush_Ennemi_Movements != null)
            {
                //mush_Ennemi_Movements.Z1active();
            }
            else
            {
                Debug.LogError("Boss1_Movements n'a pas été trouvé dans les parents de Zone1. Vérifie la hiérarchie dans l'éditeur Unity.");
            }
        }
    }
}

