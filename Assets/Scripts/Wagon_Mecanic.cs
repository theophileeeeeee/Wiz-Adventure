using UnityEngine;

public class Wagon_Mecanic : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

void OnCollisionEnter2D(Collision2D collision)
{
    Debug.Log("OnCollisionEnter2D called");

    if (collision.gameObject.CompareTag("Player"))
    {
        Debug.Log("Collision detected with Player");
        Destroy(gameObject);
        Debug.Log("Wagon destroyed");
    }
    else
    {
        Debug.Log("Collision detected with: " + collision.gameObject.name);
    }
}
}

