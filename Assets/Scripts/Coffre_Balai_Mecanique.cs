using UnityEngine;

public class BalaiTrigger : MonoBehaviour
{
    public Window_Balai_Mecanic windowScript;

    void Start()
    {
        GameObject balaiTab = GameObject.FindGameObjectWithTag("Balai_Tab");
        if (balaiTab != null)
        {
            foreach (Transform child in balaiTab.transform)
            {
                windowScript = child.GetComponent<Window_Balai_Mecanic>();
                if (windowScript != null)
                {
                    break;
                }
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && windowScript != null)
        {
            windowScript.Open();
            Time.timeScale = 0;
            this.enabled = false;
            PlayerPrefs.SetInt("BalaiUnlocked", 1);
        }
    }
    void Update()
    {
        if(PlayerPrefs.GetInt("BalaiUnlocked", 0) == 1)
        {
            Destroy(gameObject);
        }
    }
}