using UnityEngine;

public class SanglierPatrol : MonoBehaviour
{
    public float speed;
    public Transform[] waypoints;
    private SpriteRenderer graphics;
    private Transform targetWaypoint;
    private int destPoint = 0;
    public int damageOnCollision = 10;
    public bool isActive = true;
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
    public void SetActiveFalse()
    {
        isActive = false;
    }

    void Update()
    {
        if (isActive)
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
            return;
        }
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
