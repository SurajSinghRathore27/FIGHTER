using UnityEngine;

public class FighterController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("Components")]
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayerMask = 1;

    private bool isGrounded;
    private float horizontalInput;
    private bool isAttacking;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (groundCheck == null)
        {
            groundCheck = transform;
        }
    }

    void Update()
    {
        HandleInput();
        CheckGrounded();
        HandleMovement();
        HandleAnimations();
    }

    void HandleInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump();
        }

        if (Input.GetKeyDown(KeyCode.X) && !isAttacking)
        {
            Attack();
        }
    }

    void HandleMovement()
    {
        if (!isAttacking)
        {
            rb.velocity = new Vector2(horizontalInput * moveSpeed, rb.velocity.y);

            if (horizontalInput > 0)
            {
                spriteRenderer.flipX = false;
            }
            else if (horizontalInput < 0)
            {
                spriteRenderer.flipX = true;
            }
        }
    }

    void HandleAnimations()
    {
        if (isGrounded)
        {
            if (Mathf.Abs(horizontalInput) > 0.1f && !isAttacking)
            {
                if (horizontalInput > 0)
                {
                    animator.SetBool("Walk Forward", true);
                    animator.SetBool("Walk Backward", false);
                }
                else
                {
                    animator.SetBool("Walk Forward", false);
                    animator.SetBool("Walk Backward", true);
                }
            }
            else
            {
                animator.SetBool("Walk Forward", false);
                animator.SetBool("Walk Backward", false);
            }
        }
        else
        {
            animator.SetBool("Walk Forward", false);
            animator.SetBool("Walk Backward", false);
        }
    }

    void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
    }

    void Attack()
    {
        isAttacking = true;
        animator.SetTrigger("PunchTrigger");

        StartCoroutine(ResetAttack());
    }

    System.Collections.IEnumerator ResetAttack()
    {
        yield return new WaitForSeconds(0.5f);
        isAttacking = false;
    }

    void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayerMask);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
