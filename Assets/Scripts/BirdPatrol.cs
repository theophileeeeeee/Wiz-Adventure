using UnityEngine;

public class BirdPatrol : MonoBehaviour
{
    public float patrolSpeed = 2f;
    public float attackSpeed = 5f;
    public Transform[] waypoints;
    public SpriteRenderer graphics;
    public int damageOnCollision = 10;
    public float detectionRadius = 5f;
    public LayerMask playerLayer;

    private Transform target;
    private int destPoint = 0;
    private Transform player;
    private bool isAttacking = false;

    void Start()
    {
        target = waypoints[0];
    }

    void Update()
    {
        if (isAttacking)
        {
            AttackPlayer();
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        Vector3 dir = target.position - transform.position;
        transform.Translate(dir.normalized * patrolSpeed * Time.deltaTime, Space.World);

        // Si l'ennemi est quasiment arrivé à sa destination
        if (Vector3.Distance(transform.position, target.position) < 0.3f)
        {
            destPoint = (destPoint + 1) % waypoints.Length;
            target = waypoints[destPoint];
            graphics.flipX = !graphics.flipX;
        }
    }

    void AttackPlayer()
{
    if (player == null) return;

    Vector3 dir = player.position - transform.position;
    transform.Translate(dir.normalized * attackSpeed * Time.deltaTime, Space.World);

    // Flip the bird based on the player's position
    if ((player.position.x < transform.position.x && graphics.flipX) || (player.position.x > transform.position.x && !graphics.flipX))
    {
        graphics.flipX = !graphics.flipX;
    }

    // Si l'oiseau est quasiment arrivé au joueur
    if (Vector3.Distance(transform.position, player.position) < 0.3f)
    {
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        playerHealth.TakeDamage(damageOnCollision);
        isAttacking = false;
        target = waypoints[destPoint]; // Retourne à la patrouille
    }
}
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player detected, switching to attack mode.");
            player = other.transform;
            isAttacking = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player left detection radius, returning to patrol mode.");
            isAttacking = false;
            target = waypoints[destPoint]; // Retourne à la patrouille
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

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}