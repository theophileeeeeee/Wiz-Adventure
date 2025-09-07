using UnityEngine;

public class SwordUse : MonoBehaviour
{
    private CircleCollider2D swordCollider;

    private void Awake()
    {
        swordCollider = GetComponent<CircleCollider2D>();
        if (swordCollider == null)
        {
            Debug.LogError("Aucun CircleCollider2D trouvé sur l'objet Sword.");
        }
        swordCollider.enabled = false;
    }

    public void Debut()
    {
        if (swordCollider != null)
        {
            swordCollider.enabled = true;
        }
    }

    public void Fin()
    {
        if (swordCollider != null)
        {
            swordCollider.enabled = false;
        }
    }

    public void Right()
    {
        if (swordCollider != null)
        {
            swordCollider.offset = new Vector2(0.2f, swordCollider.offset.y);
        }
    }

    public void Left()
    {
        if (swordCollider != null)
        {
            swordCollider.offset = new Vector2(-0.2f, swordCollider.offset.y);
        }
    }
}