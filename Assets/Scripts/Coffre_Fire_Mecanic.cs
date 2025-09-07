using UnityEngine;

public class CoffreFire : MonoBehaviour
{
    public Window_Fire_Mecanic window_Fire_Mecanic;
    public Animator animator;

    void Start()
    {
        GameObject fireTab = GameObject.FindGameObjectWithTag("Fire_Tab");
        if (fireTab != null)
        {
            foreach (Transform child in fireTab.transform)
            {
                window_Fire_Mecanic = child.GetComponent<Window_Fire_Mecanic>();
                if (window_Fire_Mecanic != null)
                {
                    break;
                }
            }
        }
        animator = GetComponent<Animator>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && window_Fire_Mecanic != null)
        {
            PlayerPrefs.SetInt("FlameUnlocked", 1);
            animator.SetTrigger("Open");
            window_Fire_Mecanic.Open();
            Time.timeScale = 0;
            this.enabled = false;
        }
    }
    void Update()
    {
        if (PlayerPrefs.GetInt("FlameUnlocked", 0) == 1)
        {
            Destroy(gameObject); // Détruit l'objet si la flamme est débloquée
        }
    }
}