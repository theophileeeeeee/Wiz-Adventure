using UnityEngine;

public class PointFaible : MonoBehaviour
{
    public GameObject objectToDestroy;
    private void OnTriggerEnter2D(Collider2D other)
    
    {
        if(other.CompareTag("Player"))
        {
            Destroy(objectToDestroy);
        }
    }
}
