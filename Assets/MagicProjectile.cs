using UnityEngine;

public class MagicProjectile : MonoBehaviour
{
    [Header("Stats")]
    public float speed = 7f;
    public int damage = 12;
    public float lifeTime = 3.5f;
    public float destroyOnHitDelay = 0.02f; // petit délai pour sfx/particles

    [Header("Collision")]
    public string ownerTag = "FinalBoss"; // tag de qui a lancé pour éviter self-hit
    public LayerMask hitLayers; // layers qui peuvent être touchés (ex: Player)

    [Header("Effects (optional)")]
    public GameObject hitVfxPrefab;
    public AudioClip hitSfx;
    public float knockback = 0f; // 0 = pas de recul

    Rigidbody2D rb;
    float spawnTime;
    Vector2 direction;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnEnable()
    {
        spawnTime = Time.time;
        // si direction déjà définie, on applique la vél. sinon, on le fera via Initialize.
        if (direction != Vector2.zero)
            rb.linearVelocity = direction.normalized * speed;
    }

    void Update()
    {
        // sécurité pour durée de vie
        if (Time.time - spawnTime > lifeTime)
            DestroySelfImmediate();
    }

    // Appel public pour initialiser la direction après Instantiate()
    public void Initialize(Vector2 dir, float speedOverride = -1f, int damageOverride = -1, string owner = null)
    {
        direction = dir.normalized;
        if (speedOverride > 0) speed = speedOverride;
        if (damageOverride > 0) damage = damageOverride;
        if (!string.IsNullOrEmpty(owner)) ownerTag = owner;

        if (rb == null) rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = direction * speed;
        spawnTime = Time.time;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // ignorer le propriétaire
        if (!string.IsNullOrEmpty(ownerTag) && other.CompareTag(ownerTag))
            return;

        // vérifier si on touche la couche cible (Player)
        if (((1 << other.gameObject.layer) & hitLayers) != 0)
        {
            // player hit
            PlayerHealth ph = other.GetComponent<PlayerHealth>();
            if (ph != null)
            {
                ph.TakeDamage(damage);

                // knockback si nécessaire
                if (knockback > 0f)
                {
                    Rigidbody2D prb = other.GetComponent<Rigidbody2D>();
                    if (prb != null)
                    {
                        Vector2 kbDir = (other.transform.position - transform.position).normalized;
                        prb.AddForce(kbDir * knockback, ForceMode2D.Impulse);
                    }
                }
            }

            PlayHitFX();
            // détruire légèrement après pour laisser SFX jouer
            Destroy(gameObject, destroyOnHitDelay);
            return;
        }

        // si touche un mur/obstacle (autre layer), on détruit aussi
        // exemple: layer "Ground" à ajouter dans hitLayers si besoin inverse la logique
        PlayHitFX();
        Destroy(gameObject, destroyOnHitDelay);
    }

    void PlayHitFX()
    {
        if (hitVfxPrefab != null)
        {
            Instantiate(hitVfxPrefab, transform.position, Quaternion.identity);
        }
        if (hitSfx != null)
        {
            AudioSource.PlayClipAtPoint(hitSfx, transform.position);
        }
    }

    void DestroySelfImmediate()
    {
        PlayHitFX();
        Destroy(gameObject);
    }
    void DestroyObject()
    {
        Destroy(gameObject);
    }
}
