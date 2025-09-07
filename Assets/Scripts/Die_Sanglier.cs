using UnityEngine;

public class DieSanglier : MonoBehaviour
{
    private Animator animator;
    public SanglierPatrol sanglierPatrol;
    private bool isDying = false;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if ((other.CompareTag("SwordRayon") || (other.CompareTag("Z1")) || (other.CompareTag("Z2"))) && !isDying)
        {
           
            StartCoroutine(DieCoroutine());
            sanglierPatrol.SetActiveFalse();
        }
    }

    private System.Collections.IEnumerator DieCoroutine()
    {
        if (animator != null)
        {
            animator.SetTrigger("Hit");
            Debug.Log("Hit animation triggered");
        }
        
        yield return new WaitForSeconds(0.6f);
        Destroy(gameObject);
    }
}
