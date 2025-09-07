using UnityEngine;

public class RocketFly : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("OnTriggerEnter2D called");

        if (other.CompareTag("Player"))
        {
            Debug.Log("Trigger detected with Player");
            Destroy(gameObject);
            Debug.Log("Rocket destroyed");
        }
        else
        {
            Debug.Log("Trigger detected with: " + other.gameObject.name);
        }
    }
}

