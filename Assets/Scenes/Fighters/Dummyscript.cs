using UnityEngine;

public class CombatDummy : MonoBehaviour
{
    [Header("Dummy Settings")]
    public int maxHealth = 200;
    public float hitFlashDuration = 0.1f;

    private int currentHealth;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Rigidbody2D rb;

    void Start()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();

        // Store original color
        originalColor = spriteRenderer.color;

        // Make dummy gray to distinguish it
        spriteRenderer.color = Color.gray;
        originalColor = Color.gray;

        // Disable any existing Fighter2D to prevent movement
        Fighter2D existingFighter = GetComponent<Fighter2D>();
        if (existingFighter != null)
        {
            existingFighter.enabled = false;
        }

        // Make sure Rigidbody2D is set up properly for impacts
        if (rb != null)
        {
            rb.freezeRotation = true;
            rb.gravityScale = 1f;
        }

        Debug.Log($"Combat Dummy ready! Health: {currentHealth}");
    }

    // This method will be called by Fighter2D's CheckAttackHit
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        Debug.Log($"💥 Dummy hit for {damage} damage! Health: {currentHealth}/{maxHealth}");

        // Visual feedback
        StartCoroutine(HitFlash());

        // Knockback effect
        if (rb != null)
        {
            Vector2 knockbackDirection = transform.position.x > 0 ? Vector2.right : Vector2.left;
            rb.AddForce(knockbackDirection * 3f, ForceMode2D.Impulse);
        }

        // Check if defeated
        if (currentHealth <= 0)
        {
            OnDefeated();
        }
    }

    System.Collections.IEnumerator HitFlash()
    {
        spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(hitFlashDuration);
        spriteRenderer.color = originalColor;
    }

    void OnDefeated()
    {
        Debug.Log("🏆 Combat Dummy defeated!");
        spriteRenderer.color = Color.red;

        // Respawn after 3 seconds
        Invoke("Respawn", 3f);
    }

    void Respawn()
    {
        currentHealth = maxHealth;
        spriteRenderer.color = originalColor;
        Debug.Log("Combat Dummy respawned!");
    }
}
