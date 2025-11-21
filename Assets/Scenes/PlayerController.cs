using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Player Settings")]
    public bool isPlayer1 = true;
    public int playerNumber = 1; 

    [Header("Movement Settings")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;
    public float groundCheckDistance = 0.1f;

    [Header("Attack Settings")]
    public float attackCooldown = 0.5f;
    public Sprite[] attackSprites; 
    public Sprite idleSprite;

    [Header("Components - AUTO ASSIGNED")]
    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;
    public BoxCollider2D boxCollider;

    private bool isGrounded;
    private bool isAttacking;
    private float lastAttackTime;
    private bool facingRight = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        boxCollider = GetComponent<BoxCollider2D>();

        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }
        rb.gravityScale = 2f;
        rb.freezeRotation = true;

        if (boxCollider == null)
        {
            boxCollider = gameObject.AddComponent<BoxCollider2D>();
        }

        if (idleSprite != null && spriteRenderer != null)
        {
            spriteRenderer.sprite = idleSprite;
        }

        Debug.Log($"🎮 Player {playerNumber} controller initialized");
    }

    void Update()
    {
        CheckGrounded();
        HandleInput();
        HandleMovement();
    }

    void HandleInput()
    {
        float horizontalInput = 0f;
        bool jumpInput = false;
        bool attack1 = false;
        bool attack2 = false;
        bool attack3 = false;

        if (isPlayer1) 
        {
            if (Input.GetKey(KeyCode.H)) horizontalInput = -1f;
            if (Input.GetKey(KeyCode.K)) horizontalInput = 1f;
            jumpInput = Input.GetKeyDown(KeyCode.U);

            attack1 = Input.GetKeyDown(KeyCode.A);
            attack2 = Input.GetKeyDown(KeyCode.S);
            attack3 = Input.GetKeyDown(KeyCode.D);
        }
        else 
        {
            if (Input.GetKey(KeyCode.LeftArrow)) horizontalInput = -1f;
            if (Input.GetKey(KeyCode.RightArrow)) horizontalInput = 1f;
            jumpInput = Input.GetKeyDown(KeyCode.UpArrow);

            attack1 = Input.GetKeyDown(KeyCode.Alpha1);
            attack2 = Input.GetKeyDown(KeyCode.Alpha2);
            attack3 = Input.GetKeyDown(KeyCode.Alpha3);
        }

        if (!isAttacking)
        {
            Move(horizontalInput);
        }

        if (jumpInput && isGrounded && !isAttacking)
        {
            Jump();
        }

        if (Time.time >= lastAttackTime + attackCooldown)
        {
            if (attack1) PerformAttack(0);
            else if (attack2) PerformAttack(1);
            else if (attack3) PerformAttack(2);
        }
    }

    void Move(float direction)
    {
        if (rb == null) return;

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
        if (rb == null) return;

        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        Debug.Log($"🎮 Player {playerNumber} jumped!");
    }

    void PerformAttack(int attackIndex)
    {
        if (isAttacking || attackSprites == null || attackIndex >= attackSprites.Length) return;

        isAttacking = true;
        lastAttackTime = Time.time;

        if (attackSprites[attackIndex] != null && spriteRenderer != null)
        {
            spriteRenderer.sprite = attackSprites[attackIndex];
        }

        CheckAttackHit(attackIndex);

        Debug.Log($"🥊 Player {playerNumber} performed attack {attackIndex + 1}!");

        Invoke(nameof(EndAttack), 0.3f);
    }

    void CheckAttackHit(int attackIndex)
    {
        float attackRange = 1.5f;
        Vector3 attackPosition = transform.position + (facingRight ? Vector3.right : Vector3.left) * attackRange;

        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPosition, 0.8f);

        foreach (Collider2D hit in hits)
        {
            PlayerController otherPlayer = hit.GetComponent<PlayerController>();
            if (otherPlayer != null && otherPlayer != this)
            {
                otherPlayer.TakeHit(attackIndex + 1);
            }

            Fighter2D fighter = hit.GetComponent<Fighter2D>();
            if (fighter != null && hit.gameObject != this.gameObject)
            {
                int damage = (attackIndex + 1) * 5; 
                fighter.TakeDamage(damage);
            }
        }
    }

    void TakeHit(int attackPower)
    {
        float knockbackForce = attackPower * 2f;
        Vector2 knockbackDirection = facingRight ? Vector2.left : Vector2.right;

        if (rb != null)
        {
            rb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);
        }

        Debug.Log($"💥 Player {playerNumber} took hit from attack power {attackPower}!");
    }

    void EndAttack()
    {
        isAttacking = false;

        if (idleSprite != null && spriteRenderer != null)
        {
            spriteRenderer.sprite = idleSprite;
        }
    }

    void CheckGrounded()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance + 0.5f);
        isGrounded = hit.collider != null && hit.collider.gameObject != this.gameObject;
    }

    void Flip()
    {
        facingRight = !facingRight;
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = !spriteRenderer.flipX;
        }
    }

    void HandleMovement()
    {
        if (!isAttacking && Mathf.Abs(rb.velocity.x) < 0.1f && idleSprite != null && spriteRenderer != null)
        {
            spriteRenderer.sprite = idleSprite;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 attackPos = transform.position + (facingRight ? Vector3.right : Vector3.left) * 1.5f;
        Gizmos.DrawWireSphere(attackPos, 0.8f);

        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * (groundCheckDistance + 0.5f));
    }
}
