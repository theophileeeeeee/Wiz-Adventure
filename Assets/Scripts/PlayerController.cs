using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
       public AudioClip attackSound;
    public AudioClip flameSound;
    public float moveSpeed = 5f;
    public SwordUse swordUse; // Référence à l'objet SwordUse
    public FlameZ1 flameZ1; // Référence à l'objet FlameZ1
    public FlameZ2 flameZ2; // Référence à l'objet FlameZ2
    public Wagon_Mecanic wagonMecanic; // Référence à l'objet 
    public CameraFolllow cameraFollow; // Référence à l'objet CameraFolllow
    public PlayerHealth playerHealth; // Référence à l'objet PlayerHealth
    public PolygonCollider2D wagonCollider; // Référence au PolygonCollider2D de l'objet
    public FlameBar flameBar; // Référence à l'objet FlameBar
    public float EclairSpeed = 2f; // Vitesse de l'éclair
    public GameObject flyText; // Référence à l'objet texte de vol
    public GameObject eclairFill; // Référence à l'objet EclairFill


    public float climbSpeed = 3f;
    public bool isClickOnUI = false;
    public bool isCrazyRotating = false;
    public bool moongravity = false; // Indique si le joueur est dans une zone de gravité lunaire
    public float jumpForce = 10f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask collisionLayers;
    public Rigidbody2D rb;
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public CapsuleCollider2D playerCollider;
    public int damageOnCollision = 10; // Dégâts infligés au joueur lors d'une collision
    public int damageOnCollisionWithBoss = 30; // Dégâts infligés au boss lors d'une collision

    public bool isGrounded;
    public bool canMove = true; // Contrôle le mouvement
    public bool isJumping;
    public bool isClimbing;
    private bool isFlyingUp = false;
    private float horizontalMovement;
    public bool isAttacking;
    public float attackCooldown = 0.5f; // Temps entre deux attaques
    public bool isBurning; // Indique si le joueur est en feu
    public float flameCooldown = 1.1f; // Temps entre deux flammes
    public float rocketPushLeft = 1f; // Valeur modifiable dans l'inspecteur
    public float wagonMoveSpeed = 2f; // Vitesse de déplacement pendant l'animation Wagon
    public float rocketSpeed = 10f; // Vitesse de la fusée
    public bool isUsingRocket = false; // Indique si le joueur utilise la fusée
    public bool isMovingWithWagon = false; // Indique si le joueur avance automatiquement
    private float originalMass; // Stocke la masse originale du joueur
    private float originalGravityScale; // Stocke la gravité originale du joueur
    public bool canFlame = true; // Indique si le joueur peut utiliser la flamme
    public bool CanFly = false; // Indique si le joueur peut voler

    private bool isBossPunched = false;

    public static PlayerMovement instance;

    private float lastJumpTime = 0f;
    private float doubleTapDelay = 0.5f; // Temps max entre deux appuis (en secondes)
    public bool isFlying = false;
    public float flySpeed;
    public float forceDeSaut = 25f;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("Il y a plus d'une instance de PlayerMovement dans la scène");
            return;
        }

        instance = this;
    }

    void Start()
    {
        FadeSystemManager.Instance.fadeSystem.SetTrigger("FadeOut");
        canMove = true; // Assurez-vous que le joueur peut se déplacer au début
        animator = GetComponent<Animator>();
        playerHealth = GetComponent<PlayerHealth>();
        originalMass = rb.mass; // Stocke la masse originale du joueur
        rb.gravityScale = rb.gravityScale; // Stocke la gravité originale du joueur
        wagonCollider = GetComponent<PolygonCollider2D>(); // Récupère le PolygonCollider2D du joueur
        wagonCollider.enabled = false; // Désactive le collider du joueur au début
        EclairSpeed = 0f; // Initialise la vitesse de l'éclair à 0

    }

    void Update()
    {
        if (eclairFill!= null)
    {
        eclairFill.SetActive(EclairSpeed > 0f);
    }
        int coins = PlayerPrefs.GetInt("Coins", 0);
        if (coins > 100)
        {
            ActiveJumpX();
        }
        else
        {
            jumpForce = 10f; // Réinitialise la force de saut
        }
        if (coins > 250)
        {
            ActiveRunX();
        }
        else
        {

            moveSpeed = 5f; // Réinitialise la vitesse de course
        }
        if (isCrazyRotating)
        {
            // Rotation ultra rapide et désordonnée
            float randomZ = Random.Range(-3000f, 3000f) * Time.deltaTime;
            transform.Rotate(0, 0, randomZ);

            // Ajoute une secousse horizontale aléatoire
            float randomX = Random.Range(-20f, 20f);

            // Chute ultra rapide
            rb.linearVelocity = new Vector2(randomX, -5f);

            return; // Empêche les autres mouvements pendant la rotation folle
        }
        // Si le joueur clique gauche et qu'il n'est pas déjà en train d'attaquer
        if (Input.GetMouseButtonDown(0) && !isAttacking && !isJumping && isGrounded && !isBurning && !isClickOnUI )
        {
            StartAttack(); // Démarre l'attaque
           AudioManager.instance.PlayClipAt(attackSound, transform.position); // Joue le son de la flamme
      
        }
        if (Input.GetMouseButtonDown(1) && !isAttacking && !isJumping && !isBurning && canFlame && isGrounded && !isClickOnUI && PlayerPrefs.GetInt("FlameUnlocked", 0) == 1)
        {
            StartFlame(); // Démarre l'attaque de flamme
            AudioManager.instance.PlayClipAt(flameSound, transform.position); // Joue le son de la flamme
        }

        if (!isClimbing && canMove) // Vérifie si le joueur peut se déplacer
        {
            horizontalMovement = Input.GetAxis("Horizontal") * (moveSpeed + EclairSpeed); // Récupère l'input horizontal et applique la vitesse de l'éclair

            if (Input.GetButtonDown("Jump") && isGrounded && !isClimbing)
            {
                isJumping = true;
                animator.SetBool("isJumping", true);
                
            }

            if (!isFlying)
            {
                // Double espace pour activer le mode fly
                if (Input.GetButtonDown("Jump") && CanFly)
                {
                    if (Time.time - lastJumpTime < doubleTapDelay)
                    {
                        Fly();
                    }
                    else
                    {
                        lastJumpTime = Time.time;
                    }
                }
            }
            else
            {
                // En mode fly, double espace pour désactiver le vol, maintien espace pour monter
                if (Input.GetButtonDown("Jump"))
                {
                    if (Time.time - lastJumpTime < doubleTapDelay)
                    {
                        StopFly();
                    }
                    else
                    {
                        lastJumpTime = Time.time;
                        // On ne saute plus ici, on attend le maintien
                    }
                }

                // Détecte si la touche est maintenue ou relâchée
                if (Input.GetButton("Jump"))
                {
                    isFlyingUp = true;
                }
                else
                {
                    isFlyingUp = false;
                }
            }
            flip(rb.linearVelocity.x);
            animator.SetFloat("Speed", Mathf.Abs(horizontalMovement));
        }
    }
    public void CanFlame()
    {
        canFlame = true; // Permet au joueur d'utiliser la flamme
        Debug.Log("Le joueur peut utiliser la flamme maintenant.");
    }
    public void CantFlame()
    {
        canFlame = false; // Empêche le joueur d'utiliser la flamme
        Debug.Log("Le joueur ne peut plus utiliser la flamme.");
    }

    private void StartFlame()
    {
        isBurning = true; // Indique que le joueur est en feu
        canMove = false;
        animator.SetTrigger("Flame"); // Déclenche l'animation de flamme
        flameZ1.Debut1(); // Appelle la méthode Debut() de FlameZ1
        Invoke(nameof(CallFlameZ2Debut), flameCooldown / 4); // Appelle la méthode Debut2() de FlameZ2 après un délai
        // Réinitialise l'état de flamme après le cooldown
        Invoke(nameof(ResetFlame), flameCooldown); // Réinitialise l'état de flamme après le cooldown
    }

    private void StartAttack()
    {
        isAttacking = true; // Empêche de relancer l'attaque immédiatement
        canMove = false; // Désactive le mouvement pendant l'attaque
        animator.SetTrigger("Attack"); // Déclenche l'animation d'attaque

        // Appelle la méthode Debut() à la moitié du cooldown
        Invoke(nameof(CallSwordUseDebut), attackCooldown / 1.3f);

        // Réinitialise l'attaque après le cooldown
        Invoke(nameof(ResetAttack), attackCooldown);
    }

    private void CallSwordUseDebut()
    {
        swordUse.Debut(); // Appelle la méthode Debut() de SwordUse
    }

    private void CallFlameZ2Debut()
    {
        flameZ2.Debut2(); // Appelle la méthode Debut() de FlameZ2
    }

    private void ResetAttack()
    {
        swordUse.Fin(); // Appelle la méthode Fin() de SwordUse
        isAttacking = false; // Permet de relancer une attaque
        canMove = true; // Réactive le mouvement après l'attaque
    }
    public void StopFly()
    {
        isFlying = false; // Désactive le mode vol
        animator.SetTrigger("StopFly"); // Déclenche l'animation d'arrêt de vol
    }

    private void ResetFlame()
    {
        isBurning = false; // Réinitialise l'état de flamme
        flameBar.ResetBar(); // Réinitialise la barre de flamme
        canMove = true; // Réactive le mouvement après l'attaque de flamme
        flameZ1.Fin1(); // Appelle la méthode Fin() de FlameZ1
        flameZ2.Fin2(); // Appelle la méthode Fin() de FlameZ2
    }

    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, collisionLayers);

        if (isGrounded)
        {
            if (!isJumping)
            {
                animator.SetBool("isJumping", false);
            }
        }
        else
        {
            animator.SetBool("isJumping", true);
        }

        if (isFlying)
        {
            float vertical = rb.linearVelocity.y;
            if (isFlyingUp)
            {
                vertical = forceDeSaut;
                rb.gravityScale = 0f; // Désactive la gravité pendant la montée
            }

            else
            {
                rb.gravityScale = 3f; // Réactive la gravité pour descendre naturellement
            }
            rb.linearVelocity = new Vector2(moveSpeed * flySpeed, vertical);
            return; // Empêche les autres mouvements pendant le vol
        }
        else if (moongravity)
        {
            rb.gravityScale = 1f; // Réduit la gravité pour simuler la gravité lunaire
        }
        else
        {
            rb.gravityScale = 2f; // Toujours réactiver la gravité hors vol
        }

        if (isMovingWithWagon)
        {
            rb.linearVelocity = new Vector2(wagonMoveSpeed, rb.linearVelocity.y);
            return;
        }
        if (isUsingRocket)
        {
            transform.localScale = Vector3.one; // Remet le scale à 1 pendant la fusée 
            rb.linearVelocity = new Vector2(0f, rocketSpeed);

        }
        else if (!isClimbing)
        {
            MovePlayer(horizontalMovement);
        }
    }

    void MovePlayer(float _horizontalMovement)
    {
        // Si le joueur ne peut pas bouger (canMove == false), est en feu (isBurning) ou attaque (isAttacking),
        // on gèle totalement le mouvement en mettant la vélocité à zéro. Sinon, mouvement normal.
        if ((!canMove || isBurning || isAttacking) && !isBossPunched)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        // Si BossPunch est actif, on ne touche pas à la vélocité X
        if (isBossPunched)
        {
            // On laisse la physique faire son effet, pas de modification de la vélocité
            return;
        }
        // Gestion du mouvement horizontal
        float moveX = _horizontalMovement;
        rb.linearVelocity = new Vector2(moveX, rb.linearVelocity.y);
        if (isJumping)
        {
            rb.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
            isJumping = false; // Désactive le saut après avoir appliqué la force
        }
    }

    void flip(float _velocity)
    {
        if (_velocity > 0.1f)
        {
            spriteRenderer.flipX = false;
            swordUse.Right(); // Appelle la méthode Right() de SwordUse
            flameZ1.Right1(); // Appelle la méthode Right1() de FlameZ1
            flameZ2.Right2(); // Appelle la méthode Right2() de FlameZ2
        }
        else if (_velocity < -0.1f)
        {
            spriteRenderer.flipX = true;
            swordUse.Left(); // Appelle la méthode Left() de SwordUse
            flameZ1.Left1(); // Appelle la méthode Left1() de FlameZ1
            flameZ2.Left2(); // Appelle la méthode Left2() de FlameZ2
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Plateforme"))
        {
            transform.parent = collision.transform;
        }
        else if (collision.gameObject.CompareTag("Wagon"))
        {
            animator.SetBool("Wagon", true); // Déclenche l'animation de wagon
            Debug.Log("Wagon touched"); // Affiche un message dans la console
            isMovingWithWagon = true; // Active le mouvement automatique
            wagonCollider.enabled = true; // Active le collider du joueur
            rb.constraints = RigidbodyConstraints2D.None; // Permet la rotation du joueur
            GetComponent<CameraFolllow>(); // Récupère la référence à CameraFolllow
            cameraFollow.TrainCamera(); // Change la caméra pour suivre le wagon
        }
        else if (collision.gameObject.CompareTag("JumpBox"))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * 1.5f); // Propulse le joueur en l'air
            Debug.Log("JumpBox triggered!"); // Affiche un message dans la console
        }
        else if (collision.gameObject.CompareTag("TransformBox"))
        {
            StopFly(); // Arrête le vol si le joueur est en vol
            Debug.Log("TransformBox triggered!"); // Affiche un message dans la console
            animator.SetBool("Wagon", false);
            isMovingWithWagon = false; // Desactive le mouvement automatique
            transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, 0); // Met l'axe Z à zéro
            wagonCollider.enabled = false; // Désactive le collider du joueur
            rb.constraints = RigidbodyConstraints2D.FreezeRotation; // Gèle le joueur
            GetComponent<CameraFolllow>(); // Récupère la référence à CameraFolllow
            cameraFollow.NormalCamera(); // Rétablit la caméra normale
        }
        else if (collision.gameObject.CompareTag("Boss"))
        {
            PlayerHealth playerHealth = collision.transform.GetComponent<PlayerHealth>();
            playerHealth.TakeDamage(damageOnCollision);
        }
        else
        {

        }
    }



    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Plateforme"))
        {
            transform.parent = null;

        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("ResetBox"))
        {

            transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, 0); // Met l'axe Z à zéro
            isCrazyRotating = false; // Désactive la rotation folle 
            animator.SetBool("Rocket", false); // Désactive l'animation de la fusée 
            transform.localScale = new Vector3(2.3f, 2.3f, 1f);
            moongravity = true; // Indique que le joueur est dans une zone de gravité lunaire
        }

        else if (other.gameObject.CompareTag("Rocket"))
        {
            transform.localScale = Vector3.one; // Remet le scale à 1 pendant la fusée 
            isUsingRocket = true; // Indique que le joueur utilise la fusée
            animator.SetBool("Rocket", true); // Déclenche l'animation de la fusée

            // Décale le joueur vers la droite sans force
            transform.position = new Vector3(transform.position.x + rocketPushLeft, transform.position.y, transform.position.z);
        }
        else if (other.gameObject.CompareTag("MoonGravity"))
        {

            isUsingRocket = false; // Désactive l'utilisation de la fusée
            isCrazyRotating = true; // Active la rotation folle
            animator.SetBool("Rocket", true); // Désactive l'animation de la fusée
            transform.localScale = new Vector3(1f, 1f, 1f);

        }
        else if (other.gameObject.CompareTag("FlyZone"))
        {
            CanFly = true; // Permet au joueur de voler
            if (flyText != null)
            {
                flyText.SetActive(true); // Affiche le texte de vol
            }
        }
        else if (other.gameObject.CompareTag("NormalState"))
        {
            moongravity = false; // Désactive la gravité lunaire
            isCrazyRotating = false; // Désactive la rotation folle
        }
        else if (other.gameObject.CompareTag("Eclair"))
        {
            Destroy(other.gameObject); // Détruit l'objet Eclair touché
            StartCoroutine(ActivateEclairSpeed()); // Démarre la coroutine pour activer la vitesse de l'éclair
        }
        else if (other.gameObject.CompareTag("DeathCircle"))
        {
            playerHealth.TakeDamage(50); // Le joueur perd 50 points de vie
        }
        else if (other.gameObject.CompareTag("Flamme"))
        {
            playerHealth.TakeDamage(50); // Le joueur perd 50 points de vie
        }
        else
        {

        }

    }
   private System.Collections.IEnumerator ActivateEclairSpeed()
{
    Color originalColor = spriteRenderer.color; // Sauvegarde la couleur d'origine
    spriteRenderer.color = new Color(1f, 1f, 0.5f, 1f); // Jaune pâle

    EclairSpeed = 2f; // Définit la vitesse de l'éclair
    yield return new WaitForSeconds(10f); // Attend 10 secondes
    EclairSpeed = 0f; // Réinitialise la vitesse de l'éclair

    spriteRenderer.color = originalColor; // Restaure la couleur d'origine
}

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("FlyZone"))
        {
            CanFly = false; // Empêche le joueur de voler
            if (flyText != null)
            {
                flyText.SetActive(false); // Masque le texte de vol
            }
        }
    }
    public void Boss_Punch()
    {
        canMove = true;
        isBossPunched = true;
        StartCoroutine(BossPunchForceCoroutine(new Vector2(6f, 10f)));
    }



    public void BossPunch2()
    {
        canMove = true;
        isBossPunched = true;
        StartCoroutine(BossPunchForceCoroutine(new Vector2(-6f, 10f)));
    }

    private System.Collections.IEnumerator BossPunchForceCoroutine(Vector2 force)
    {
        yield return new WaitForSeconds(0.2f);
        playerHealth.TakeDamage(damageOnCollisionWithBoss); // Applique les dégâts au joueur
        canMove = true;
        rb.AddForce(force, ForceMode2D.Impulse);
        Invoke(nameof(ReactivateMovement), 0.5f);
        Invoke(nameof(ResetBossPunchFlag), 0.5f);
    }

    private void ReactivateMovement()
    {
        canMove = true;
    }
    public void ClickUI()
    {
        isClickOnUI = true;
        StartCoroutine(waitTheClick());

    }
    private System.Collections.IEnumerator waitTheClick()
    {
        yield return new WaitForSeconds(0.1f);
        isClickOnUI = false;
    }



    private void ResetBossPunchFlag()
    {
        isBossPunched = false;
    }

    public void StopWagonMovement()
    {
        // Méthode pour arrêter le mouvement automatique
        isMovingWithWagon = false;
        animator.SetBool("Wagon", false); // Désactive l'animation de wagon
    }

    public void Fly()
    {
        animator.SetTrigger("Fly");
        isFlying = true;
    }
    public void ActiveJumpX()
    {
        jumpForce = 11f; // Augmente la force de saut
    }
    public void ActiveRunX()
    {
        moveSpeed = 6.2f + EclairSpeed; // Augmente la vitesse de course
    }

   
}