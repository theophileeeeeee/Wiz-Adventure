using UnityEngine;

public class FlameZ1 : MonoBehaviour
{

        private BoxCollider2D _flameZ1;
    void Start()
    {
        _flameZ1 = GetComponent<BoxCollider2D>();
        if (_flameZ1 == null)
        {
            Debug.LogError("Aucun BoxCollider2D trouvé sur l'objet FlameZ2.");
        }
        _flameZ1.gameObject.SetActive(false);
   
    }
    

    public void Debut1()
    {
        gameObject.SetActive(true);
      
    }

    public void Fin1()
    {
           gameObject.SetActive(false);
 
    }
    public void Right1()
    {
        _flameZ1.offset = new Vector2(0.7f, _flameZ1.offset.y);
       
    }
    public void Left1()
    {
         _flameZ1.offset = new Vector2(-0.06f, _flameZ1.offset.y);
        
    }
}