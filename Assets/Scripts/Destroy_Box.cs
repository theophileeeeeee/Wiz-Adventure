using UnityEngine;

public class Destroy_Box : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        
    }
     void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
