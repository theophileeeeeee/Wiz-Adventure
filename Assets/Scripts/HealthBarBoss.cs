using UnityEngine;

public class HealthBarBoss : MonoBehaviour
{
    private Animator animator;  
    void Start()
    {
GetComponent<Animator>();
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError("Animator non trouvé sur l'objet " + gameObject.name);
        }
    }

    public void Life1()
    {
        Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetTrigger("Life1");
        }
    }
    public void Life2()
    {
        Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetTrigger("Life2");
        }
    }
    public void Life3()
    {
        Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetTrigger("Life3");
        }
    }
    public void Life4()
    {
        Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetTrigger("Life4");
        }
    }
    public void Life5()
    {
        Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetTrigger("Life5");
        }
    }
}
