using UnityEngine;

public class Mush_Ennemi_Movements : MonoBehaviour
{
    [Header("Déplacement")]
    public float speed = 2f;
    public Transform[] waypoints;
    private Transform targetWaypoint;
    private int destPoint = 0;

    [Header("Saut")]
    public float jumpForce = 7f;
    public float jumpCooldown = 2f;
    [Range(0f, 1f)] public float jumpProbability = 0.3f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;

    [Header("Autres")]
    public int damageOnCollision = 10;
    public bool isActive = true;

    private SpriteRenderer graphics;
    private Rigidbody2D rb;
    private Collider2D myCollider;

    private bool isGrounded = false;
    private bool isJumping = false;
    private float nextJumpTime = 0f;

    void Start()
    {
        if (waypoints.Length == 0)
        {
            Debug.LogError("Aucun waypoint assigné !");
            enabled = false;
            return;
        }

        targetWaypoint = waypoints[0];

        graphics = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        myCollider = GetComponent<Collider2D>();

        if (graphics == null)
        {
            Debug.LogError("SpriteRenderer manquant !");
            enabled = false;
        }
    }

    public void SetActiveFalse()
    {
        isActive = false;
    }

    void Update()
    {
        if (!isActive) return;

        Vector3 direction = targetWaypoint.position - transform.position;
        float dirX = Mathf.Sign(direction.x);

        if (Mathf.Abs(direction.x) > 0.1f)
            rb.linearVelocity = new Vector2(dirX * speed, rb.linearVelocity.y);
        else
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

        if (Vector3.Distance(transform.position, targetWaypoint.position) < 0.3f)
        {
            destPoint = (destPoint + 1) % waypoints.Length;
            targetWaypoint = waypoints[destPoint];
        }

        
        if (graphics != null)
            graphics.flipX = direction.x > 0;

        
        if (Time.time >= nextJumpTime && isGrounded && !isJumping)
        {
            nextJumpTime = Time.time + jumpCooldown;
            if (Random.value < jumpProbability)
                Jump();
        }

        
        if (isGrounded && rb.linearVelocity.y <= 0.01f)
            isJumping = false;
    }

    void FixedUpdate()
    {
        
        Collider2D[] hits = Physics2D.OverlapCircleAll(groundCheck.position, groundCheckRadius);
        isGrounded = false;
        foreach (Collider2D hit in hits)
        {
            if (hit != myCollider)
            {
                isGrounded = true;
                break;
            }
        }
    }

    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        isJumping = true;
    }

    public void Hurt()
    {
        
        Debug.Log("L'ennemi est blessé !");
    }

    public void EndAttack1()
    {
        
        Debug.Log("Fin de l'attaque 1 !");
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
           PlayerHealth.instance.TakeDamage(damageOnCollision);
        }
    }
}
