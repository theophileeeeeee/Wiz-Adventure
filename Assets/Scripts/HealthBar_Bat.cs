using UnityEngine;

public class HealthBar_Bat : MonoBehaviour
{
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError("Animator non trouvé sur l'objet " + gameObject.name);
        }
    }

    public void MidleLife()
    {
        if (animator != null)
        {
            animator.SetTrigger("Life");
        }
        else
        {
            Debug.LogError("Impossible d'activer le trigger 'Life' car l'Animator est null");
        }
    }
}