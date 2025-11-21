using UnityEngine;
using System.Collections;

public class Fighter2D : MonoBehaviour
{
    [Header("Health System")]
    public float maxHealth = 100f;
    private float currentHealth;
    private HealthBarManager healthBarManager;

    [Header("Player Settings")]           
    public bool isPlayer1 = true;

    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 12f;

    [Header("Combat Settings")]
    public float attackRange = 1.5f;
    public int[] attackDamages = { 8, 15, 12 }; 
    public float attackCooldown = 0.5f;

    [Header("Combo System 🔥")]
    public int comboRequirement = 3;          
    public float comboResetTime = 2f;         
    public float comboAttackSpeed = 0.3f;     
    public Color comboFlashColor = Color.red; 
    public bool showDebugLogs = true;         
    public bool useGroggyForCombo = false;    

    [Header("Combo Visual Effects")]
    public bool enableScreenShake = true;
    public float shakeIntensity = 0.3f;
    public bool enableComboParticles = true;
    public GameObject comboParticleEffect;    

    [Header("Fighter Sprites")]
    public Sprite standSprite;
    public Sprite[] attackSprites;
    public Sprite hitSprite;
    public Sprite groggySprite;
    public Sprite loseSprite;

    [Header("Ground Check - ROBUST")]
    public float groundCheckDistance = 10f;
    public float maxGroundDistance = 4f;
    public LayerMask groundLayerMask = -1;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private BoxCollider2D boxCollider;
    private Camera mainCamera;

    private bool isGrounded;
    private bool isAttacking;
    private bool isHit;
    private float lastAttackTime;
    private bool facingRight = true;

    private int consecutiveHits = 0;
    private float lastHitTime = 0f;
    private bool isComboActive = false;
    private int comboHitsRemaining = 0;
    private int mostPowerfulAttackIndex = 0;
    private Color originalColor;

    private Vector3 originalCameraPosition;
    private bool isShaking = false;
    private GameObject activeComboEffect;
    private bool isDefeated = false;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
        mainCamera = Camera.main;

        if (standSprite != null)
            spriteRenderer.sprite = standSprite;

        if (mainCamera != null)
            originalCameraPosition = mainCamera.transform.position;
        currentHealth = maxHealth;

        originalColor = spriteRenderer.color;
        FindMostPowerfulAttack();
        healthBarManager = FindObjectOfType<HealthBarManager>();


        if (showDebugLogs)
        {
            Debug.Log($"🔥 COMBO SYSTEM READY! Most powerful attack: Attack{mostPowerfulAttackIndex} ({attackDamages[mostPowerfulAttackIndex]} damage)");
            Debug.Log($"Original color stored: {originalColor}");
        }
    }


    void Update()
    {
        CheckGrounded();
        HandleInput();
        HandleAnimations();
        HandleComboTimeout();
    }

    void FindMostPowerfulAttack()
    {
        int maxDamage = 0;
        for (int i = 0; i < attackDamages.Length; i++)
        {
            if (attackDamages[i] > maxDamage)
            {
                maxDamage = attackDamages[i];
                mostPowerfulAttackIndex = i;
            }
        }
    }

    void HandleInput()
    {
        if (isDefeated) return;
        if (isHit || isComboActive) return;

        float horizontalInput = 0f;
        bool jumpInput = false;
        bool attack1 = false, attack2 = false, attack3 = false;

        if (isPlayer1)
        {
            if (Input.GetKey(KeyCode.H)) horizontalInput = -1f;
            else if (Input.GetKey(KeyCode.K)) horizontalInput = 1f;

            jumpInput = Input.GetKeyDown(KeyCode.U);
            attack1 = Input.GetKeyDown(KeyCode.A);
            attack2 = Input.GetKeyDown(KeyCode.S);
            attack3 = Input.GetKeyDown(KeyCode.D);
        }
        else
        {
            horizontalInput = Input.GetAxisRaw("Horizontal");  
            jumpInput = Input.GetKeyDown(KeyCode.UpArrow);
            attack1 = Input.GetKeyDown(KeyCode.Alpha1);
            attack2 = Input.GetKeyDown(KeyCode.Alpha2);
            attack3 = Input.GetKeyDown(KeyCode.Alpha3);
        }

        if (horizontalInput != 0 && !isAttacking)
        {
            Move(horizontalInput);
        }

        if (jumpInput)
        {
            bool probablyOnGround = Mathf.Abs(rb.velocity.y) < 0.5f;

            if ((isGrounded || probablyOnGround) && !isAttacking)
            {
                Jump();
            }
        }

        if (attack1 && Time.time >= lastAttackTime + attackCooldown)
        {
            Attack(0);
        }
        else if (attack2 && Time.time >= lastAttackTime + attackCooldown)
        {
            Attack(1);
        }
        else if (attack3 && Time.time >= lastAttackTime + attackCooldown)
        {
            Attack(2);
        }
    }


    void HandleComboTimeout()
    {
        if (consecutiveHits > 0 && Time.time - lastHitTime > comboResetTime)
        {
            if (showDebugLogs)
            {
                Debug.Log("❌ Combo expired - too much time between hits");
            }
            ResetCombo();
        }
    }

    void Move(float direction)
    {
        rb.velocity = new Vector2(direction * moveSpeed, rb.velocity.y);

        if (direction > 0 && !facingRight)
        {
            Flip();
        }
        else if (direction < 0 && facingRight)
        {
            Flip();
        }
    }

    void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
    }

    void Attack(int attackType)
    {
        if (attackSprites != null && attackType < attackSprites.Length && attackSprites[attackType] != null)
        {
            isAttacking = true;
            lastAttackTime = Time.time;
            spriteRenderer.sprite = attackSprites[attackType];

            bool hitConnected = CheckAttackHit(attackType);

            if (hitConnected)
            {
                OnSuccessfulHit();
            }
            else
            {
                OnMissedAttack();
            }

            Invoke("ResetToIdle", 0.3f);
        }
    }

    bool CheckAttackHit(int attackType)
    {
        Vector3 attackPosition = transform.position + (facingRight ? Vector3.right : Vector3.left) * attackRange;
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPosition, 0.5f);

        bool hitConnected = false;

        foreach (Collider2D enemy in hitEnemies)
        {
            Fighter2D enemyFighter = enemy.GetComponent<Fighter2D>();
            if (enemyFighter != null && enemyFighter != this && enemyFighter.enabled)
            {
                enemyFighter.TakeDamage(attackDamages[attackType]);
                hitConnected = true;
            }

            CombatDummy dummy = enemy.GetComponent<CombatDummy>();
            if (dummy != null)
            {
                dummy.TakeDamage(attackDamages[attackType]);
                hitConnected = true;
            }
        }

        return hitConnected;
    }

    void OnSuccessfulHit()
    {
        consecutiveHits++;
        lastHitTime = Time.time;

        if (showDebugLogs)
        {
            Debug.Log($"🎯 HIT! Consecutive: {consecutiveHits}/{comboRequirement}");
        }

        if (consecutiveHits >= comboRequirement)
        {
            TriggerComboAttack();
        }
    }

    void OnMissedAttack()
    {
        if (showDebugLogs && consecutiveHits > 0)
        {
            Debug.Log("❌ MISSED! Combo reset");
        }
        ResetCombo();
    }

    void TriggerComboAttack()
    {
        if (showDebugLogs)
        {
            Debug.Log("🔥🔥🔥 DEVASTATING COMBO ATTACK TRIGGERED! 🔥🔥🔥");
        }

        isComboActive = true;
        comboHitsRemaining = 3;

        StartComboVisualEffects();
        StartComboParticleEffect();


        PerformComboHit();

        ResetCombo();
    }

    void PerformComboHit()
    {
        if (comboHitsRemaining > 0)
        {
            if (useGroggyForCombo && groggySprite != null)
            {
                spriteRenderer.sprite = groggySprite;
            }
            else if (attackSprites != null && mostPowerfulAttackIndex < attackSprites.Length)
            {
                spriteRenderer.sprite = attackSprites[mostPowerfulAttackIndex];
            }

            int comboDamage = attackDamages[mostPowerfulAttackIndex] * 3;
            DealComboDamage(comboDamage);

            comboHitsRemaining--;

            if (showDebugLogs)
            {
                Debug.Log($"💥 COMBO HIT {4 - comboHitsRemaining}/3! Damage: {comboDamage}");
            }

            StartCoroutine(SimpleComboFlash());

            if (comboHitsRemaining > 0)
            {
                Invoke("PerformComboHit", comboAttackSpeed);
            }
            else
            {
                Invoke("EndComboAttack", comboAttackSpeed + 0.2f); 
            }
        }
    }

    IEnumerator SimpleComboFlash()
    {
        spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(0.08f);

        spriteRenderer.color = comboFlashColor;
        yield return new WaitForSeconds(0.08f);

        spriteRenderer.color = Color.yellow;
        yield return new WaitForSeconds(0.08f);

        spriteRenderer.color = originalColor;
    }

    IEnumerator ComboScreenShake()
    {
        if (mainCamera == null) yield break;

        isShaking = true;
        float elapsed = 0f;
        float duration = comboAttackSpeed * 3f; 
        while (elapsed < duration)
        {
            Vector3 randomOffset = Random.insideUnitSphere * shakeIntensity;
            randomOffset.z = 0; 

            mainCamera.transform.position = originalCameraPosition + randomOffset;

            elapsed += Time.deltaTime;
            yield return null;
        }

        mainCamera.transform.position = originalCameraPosition;
        isShaking = false;
    }

    void StartComboParticleEffect()
    {
        if (!enableComboParticles || comboParticleEffect == null) return;

        Vector3 effectPosition = transform.position + (facingRight ? Vector3.right : Vector3.left) * attackRange;
        activeComboEffect = Instantiate(comboParticleEffect, effectPosition, Quaternion.identity);

        Destroy(activeComboEffect, comboAttackSpeed * 3.5f);
    }

    void DealComboDamage(int damage)
    {
        Vector3 attackPosition = transform.position + (facingRight ? Vector3.right : Vector3.left) * attackRange;
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPosition, 0.8f);

        foreach (Collider2D enemy in hitEnemies)
        {
            Fighter2D enemyFighter = enemy.GetComponent<Fighter2D>();
            if (enemyFighter != null && enemyFighter != this && enemyFighter.enabled)
            {
                enemyFighter.TakeDamage(damage);

                Vector2 extraKnockback = facingRight ? Vector2.right : Vector2.left;
                enemyFighter.GetComponent<Rigidbody2D>().AddForce(extraKnockback * 12f, ForceMode2D.Impulse);
            }

            CombatDummy dummy = enemy.GetComponent<CombatDummy>();
            if (dummy != null)
            {
                dummy.TakeDamage(damage);
            }
        }
    }

    void StartComboVisualEffects()
    {
        transform.localScale = Vector3.one * 1.1f;

        if (showDebugLogs)
        {
            Debug.Log("Started combo visual effects");
        }
    }

    void EndComboAttack()
    {
        isComboActive = false;

        if (showDebugLogs)
        {
            Debug.Log("✅ COMBO COMPLETE! Restoring normal appearance");
        }

        ForceRestoreNormalAppearance();

        if (activeComboEffect != null)
        {
            Destroy(activeComboEffect);
        }
    }

    void ForceRestoreNormalAppearance()
    {
        StopAllCoroutines();

        spriteRenderer.color = originalColor;
        transform.localScale = Vector3.one;

        if (standSprite != null)
            spriteRenderer.sprite = standSprite;

        if (showDebugLogs)
        {
            Debug.Log($"Forced restore to original color: {originalColor}");
        }
    }

    void ResetCombo()
    {
        consecutiveHits = 0;
    }

    public void TakeDamage(int damage)
    {
        if (isDefeated) return;
        
        isHit = true;
        if (hitSprite != null)
            spriteRenderer.sprite = hitSprite;

        Vector2 knockback = facingRight ? Vector2.left : Vector2.right;
        rb.AddForce(knockback * 5f, ForceMode2D.Impulse);

        ResetCombo();

        CustomHealthBarConnector healthSystem = FindObjectOfType<CustomHealthBarConnector>();
        if (healthSystem != null)
        {
            if (isPlayer1)
                healthSystem.DamagePlayer1(damage);
            else
                healthSystem.DamagePlayer2(damage);
        }



        Invoke("ResetFromHit", 0.2f);
    }


    void ResetToIdle()
    {
        if (isDefeated) return;

        isAttacking = false;
        if (!isHit && !isComboActive && standSprite != null)
        {
            spriteRenderer.sprite = standSprite;
            if (spriteRenderer.color != originalColor)
            {
                spriteRenderer.color = originalColor;
            }
        }
    }


    void ResetFromHit()
    {
        if (isDefeated) return;

        isHit = false;
        if (!isComboActive)
        {
            spriteRenderer.color = originalColor;
            transform.localScale = Vector3.one;
        }
        if (standSprite != null)
            spriteRenderer.sprite = standSprite;
    }

    void Flip()
    {
        facingRight = !facingRight;
        spriteRenderer.flipX = !spriteRenderer.flipX;
    }

    void HandleAnimations()
    {
        if (isDefeated) return;

        if (!isAttacking && !isHit && !isComboActive && standSprite != null)
        {
            spriteRenderer.sprite = standSprite;
        }
    }

    void CheckGrounded()
    {
        RaycastHit2D centerRay = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, groundLayerMask);
        Vector2 leftFoot = new Vector2(transform.position.x - 1f, transform.position.y);
        RaycastHit2D leftRay = Physics2D.Raycast(leftFoot, Vector2.down, groundCheckDistance, groundLayerMask);
        Vector2 rightFoot = new Vector2(transform.position.x + 1f, transform.position.y);
        RaycastHit2D rightRay = Physics2D.Raycast(rightFoot, Vector2.down, groundCheckDistance, groundLayerMask);

        bool centerHit = centerRay.collider != null && centerRay.distance < maxGroundDistance;
        bool leftHit = leftRay.collider != null && leftRay.distance < maxGroundDistance;
        bool rightHit = rightRay.collider != null && rightRay.distance < maxGroundDistance;

        isGrounded = centerHit || leftHit || rightHit;
    }

    public void SetFacingDirection(bool shouldFaceRight)
    {
        facingRight = shouldFaceRight;
    }


    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance);

        Gizmos.color = Color.blue;
        Vector3 leftFoot = new Vector3(transform.position.x - 1f, transform.position.y, 0);
        Gizmos.DrawLine(leftFoot, leftFoot + Vector3.down * groundCheckDistance);

        Vector3 rightFoot = new Vector3(transform.position.x + 1f, transform.position.y, 0);
        Gizmos.DrawLine(rightFoot, rightFoot + Vector3.down * groundCheckDistance);

        Gizmos.color = isGrounded ? Color.green : Color.yellow;
        Gizmos.DrawWireSphere(transform.position + Vector3.down * (maxGroundDistance / 2f), maxGroundDistance / 2f);

        if (consecutiveHits > 0)
        {
            Gizmos.color = new Color(1f, 0.5f, 0f); 
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 2f, 0.5f * consecutiveHits);
        }

        if (Application.isPlaying)
        {
            Gizmos.color = isComboActive ? Color.red : Color.yellow;
            Vector3 attackPos = transform.position + (facingRight ? Vector3.right : Vector3.left) * attackRange;
            Gizmos.DrawWireSphere(attackPos, isComboActive ? 0.8f : 0.5f);
        }
    } 

    public void SetLoseState()
    {
        if (isDefeated) return; 

        isDefeated = true;

        rb.velocity = Vector2.zero;
        isAttacking = false;
        isHit = false;
        isComboActive = false;

        StopAllCoroutines();
        CancelInvoke();

        if (loseSprite != null)
        {
            spriteRenderer.sprite = loseSprite;
        }

        spriteRenderer.color = originalColor;
        transform.localScale = Vector3.one;

        this.enabled = false;

        Debug.Log($"💀 {gameObject.name} has been defeated!");
    }

    public bool IsDefeated()
    {
        return isDefeated;
    }

}
