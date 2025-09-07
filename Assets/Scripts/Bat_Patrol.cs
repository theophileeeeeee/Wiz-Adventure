using UnityEngine;

public class Bat_Patrol : MonoBehaviour
{
    public float speed;
    public Transform[] waypoints;
    private SpriteRenderer graphics;
    private Transform targetWaypoint;
    private int destPoint = 0;
    public int damageOnCollision = 10;
    void Start()
    {

        targetWaypoint = waypoints[0];

    
        graphics = GetComponent<SpriteRenderer>();
        if (graphics == null)
        {
            Debug.LogError("SpriteRenderer component is missing on this GameObject.");
            enabled = false;
        }
    }

    void Update()
    {

        Vector3 direction = targetWaypoint.position - transform.position;

        
        transform.Translate(direction.normalized * speed * Time.deltaTime, Space.World);

    
        if (Vector3.Distance(transform.position, targetWaypoint.position) < 0.3f)
        {
            destPoint = (destPoint + 1) % waypoints.Length;
            targetWaypoint = waypoints[destPoint];
        }
        
        if (graphics != null)
        {
            graphics.flipX = direction.x > 0;
        }
    }
    public void SetActiveFalse()
    {
        enabled = false;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.transform.GetComponent<PlayerHealth>();
            playerHealth.TakeDamage(damageOnCollision);
        }
    }
}
