using UnityEngine;

public class RocketOnGround : MonoBehaviour
{
    private Renderer rend;
    public bool isVisible = false;

    void Start()
    {
        rend = GetComponent<Renderer>();
        rend.enabled = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            rend.enabled = true;
            isVisible = true;
        }
    }
}