using UnityEngine;

public class InstantFighters : MonoBehaviour
{
    private GameObject player1;
    private GameObject player2;

    void Start()
    {
        player1 = CreateFighter(-3f, true);     
        player2 = CreateFighter(3f, false);   

        SetupCameraFollowing();

        Debug.Log("✅ FIGHTERS CREATED! Player1: H/K/U/A, Player2: Arrows/1");
    }

    GameObject CreateFighter(float xPos, bool isPlayer1)
    {
        GameObject fighter = new GameObject(isPlayer1 ? "Player1" : "Player2");
        fighter.transform.position = new Vector3(xPos, 0, 0);

        SpriteRenderer sr = fighter.AddComponent<SpriteRenderer>();
        sr.sprite = CreateSquare();
        sr.color = isPlayer1 ? Color.blue : Color.red;

        Rigidbody2D rb = fighter.AddComponent<Rigidbody2D>();
        rb.gravityScale = 2f;
        rb.freezeRotation = true;

        BoxCollider2D col = fighter.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1, 1.5f);

        fighter.AddComponent<SimpleMove>().isPlayer1 = isPlayer1;

        return fighter; 
    }

    void SetupCameraFollowing()
    {
        FightingCameraController cameraController = FindObjectOfType<FightingCameraController>();

        if (cameraController != null && player1 != null && player2 != null)
        {
            cameraController.SetPlayers(player1.transform, player2.transform);
            Debug.Log("📹 Camera now following both players!");
        }
        else
        {
            Debug.LogWarning("⚠️ FightingCameraController not found or players missing!");
        }
    }

    Sprite CreateSquare()
    {
        Texture2D tex = new Texture2D(32, 48);
        for (int i = 0; i < 32 * 48; i++) tex.SetPixel(i % 32, i / 32, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 32, 48), Vector2.one * 0.5f);
    }
}

public class SimpleMove : MonoBehaviour
{
    public bool isPlayer1 = true;
    Rigidbody2D rb;

    void Start() { rb = GetComponent<Rigidbody2D>(); }

    void Update()
    {
        float move = 0;
        bool jump = false;

        if (isPlayer1)
        {
            if (Input.GetKey(KeyCode.H)) move = -5f;
            if (Input.GetKey(KeyCode.K)) move = 5f;
            jump = Input.GetKeyDown(KeyCode.U);
            if (Input.GetKeyDown(KeyCode.A)) Attack();
        }
        else
        {
            if (Input.GetKey(KeyCode.LeftArrow)) move = -5f;
            if (Input.GetKey(KeyCode.RightArrow)) move = 5f;
            jump = Input.GetKeyDown(KeyCode.UpArrow);
            if (Input.GetKeyDown(KeyCode.Alpha1)) Attack();
        }

        rb.velocity = new Vector2(move, rb.velocity.y);
        if (jump) rb.velocity = new Vector2(rb.velocity.x, 10f);

        if (Mathf.Abs(move) > 0) Debug.Log($"{name} MOVING!");
        if (jump) Debug.Log($"{name} JUMPING!");
    }

    void Attack()
    {
        Debug.Log($"{name} ATTACKING!");
        GetComponent<SpriteRenderer>().color = Color.white;
        Invoke("ResetColor", 0.2f);
    }

    void ResetColor()
    {
        GetComponent<SpriteRenderer>().color = isPlayer1 ? Color.blue : Color.red;
    }
}
