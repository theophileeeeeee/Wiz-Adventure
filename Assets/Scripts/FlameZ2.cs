using UnityEngine;

public class FlameZ2 : MonoBehaviour
{
    private BoxCollider2D _flameZ2;
    void Start()
    {
        _flameZ2 = GetComponent<BoxCollider2D>();
        if (_flameZ2 == null)
        {
            Debug.LogError("Aucun BoxCollider2D trouvé sur l'objet FlameZ2.");
        }
        _flameZ2.gameObject.SetActive(false);
    }
    
    public void Debut2()
    {
        gameObject.SetActive(true);
      
    }

    public void Fin2()
    {
           gameObject.SetActive(false);
        
    }
    public void Right2()
    {
        _flameZ2.offset = new Vector2(1.5f, _flameZ2.offset.y);
       }
    public void Left2()
    {
        _flameZ2.offset = new Vector2(-0.02f, _flameZ2.offset.y);
       }
}
