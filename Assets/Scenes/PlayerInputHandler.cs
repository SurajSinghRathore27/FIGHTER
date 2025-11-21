using UnityEngine;

public class PlayerInputHandler : MonoBehaviour
{
    [Header("🎮 ENHANCED PLAYER INPUT")]
    public bool isPlayer1 = true;

    [Header("References")]
    public Fighter2D fighterScript;

    private bool inputOverride = false;

    void Start()
    {
        if (fighterScript == null)
            fighterScript = GetComponent<Fighter2D>();

        if (fighterScript != null)
        {
            fighterScript.enabled = true;  
            inputOverride = true;
        }

        Debug.Log($"🎮 Player {(isPlayer1 ? "1" : "2")} controls ready:");
        LogControls();
    }

    void LogControls()
    {
        if (isPlayer1)
        {
            Debug.Log("   Player 1: H(←), K(→), U(Jump), A/S/D(Attacks)");
        }
        else
        {
            Debug.Log("   Player 2: ←/→(Move), ↑(Jump), 1/2/3(Attacks)");
        }
    }

    void Update()
    {
        if (!inputOverride || fighterScript == null) return;

        OverrideFighter2DInput();
    }

    void OverrideFighter2DInput()
    {
        float horizontal = GetHorizontalInput();

        if (fighterScript != null)
        {
            SimulateKeyPresses();
        }
    }

    float GetHorizontalInput()
    {
        if (isPlayer1)
        {
            if (Input.GetKey(KeyCode.H)) return -1f;
            if (Input.GetKey(KeyCode.K)) return 1f;
            return 0f;
        }
        else
        {
            return Input.GetAxisRaw("Horizontal");
        }
    }

    void SimulateKeyPresses()
    {
        float horizontal = GetHorizontalInput();
        if (horizontal != 0)
        {
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = new Vector2(horizontal * fighterScript.moveSpeed, rb.velocity.y);

                bool shouldFaceRight = horizontal > 0;
                SpriteRenderer sr = GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    if (shouldFaceRight && sr.flipX) sr.flipX = false;
                    else if (!shouldFaceRight && !sr.flipX) sr.flipX = true;
                }
            }
        }

        bool jumpInput = isPlayer1 ? Input.GetKeyDown(KeyCode.U) : Input.GetKeyDown(KeyCode.UpArrow);
        if (jumpInput)
        {
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null && Mathf.Abs(rb.velocity.y) < 0.5f)
            {
                rb.velocity = new Vector2(rb.velocity.x, fighterScript.jumpForce);
                Debug.Log($"🦘 Player {(isPlayer1 ? "1" : "2")} JUMPED!");
            }
        }

        HandleAttacksWithFighter2D();
    }

    void HandleAttacksWithFighter2D()
    {
        bool attack1 = false, attack2 = false, attack3 = false;

        if (isPlayer1)
        {
            attack1 = Input.GetKeyDown(KeyCode.A);
            attack2 = Input.GetKeyDown(KeyCode.S);
            attack3 = Input.GetKeyDown(KeyCode.D);
        }
        else
        {
            attack1 = Input.GetKeyDown(KeyCode.Alpha1);
            attack2 = Input.GetKeyDown(KeyCode.Alpha2);
            attack3 = Input.GetKeyDown(KeyCode.Alpha3);
        }

        if (attack1)
        {
            CallFighter2DAttack(0);
            Debug.Log($"👊 Player {(isPlayer1 ? "1" : "2")} Light Attack!");
        }
        else if (attack2)
        {
            CallFighter2DAttack(1);
            Debug.Log($"👊 Player {(isPlayer1 ? "1" : "2")} Medium Attack!");
        }
        else if (attack3)
        {
            CallFighter2DAttack(2);
            Debug.Log($"👊 Player {(isPlayer1 ? "1" : "2")} Heavy Attack!");
        }
    }

    void CallFighter2DAttack(int attackIndex)
    {
        var method = fighterScript.GetType().GetMethod("Attack",
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Instance);

        if (method != null)
        {
            method.Invoke(fighterScript, new object[] { attackIndex });
        }
        else
        {
            Debug.LogWarning("Could not find Fighter2D Attack method!");
        }
    }
}
