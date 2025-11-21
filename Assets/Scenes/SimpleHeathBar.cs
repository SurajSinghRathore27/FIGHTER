using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SimpleHealthBar : MonoBehaviour
{
    [Header("Health Bar UI")]
    public GameObject healthBarCanvas;
    public Image player1HealthBarFill;
    public Image player2HealthBarFill;
    public Image player1HealthBarBackground;
    public Image player2HealthBarBackground;
    public TextMeshProUGUI player1NameText;
    public TextMeshProUGUI player2NameText;

    [Header("Health Settings")]
    public float maxHealth = 100f;

    [Header("Health Bar Colors")]
    public Color healthColor = Color.green;           
    public Color damageColor = Color.red;             
    public Color backgroundColor = Color.black;       

    [Header("Animation")]
    public float healthChangeSpeed = 5f;              

    private float player1Health;
    private float player2Health;
    private Fighter2D player1Fighter;
    private Fighter2D player2Fighter;

    void Start()
    {
        player1Health = maxHealth;
        player2Health = maxHealth;

        if (healthBarCanvas == null)
        {
            CreateSimpleHealthUI();
        }

        Invoke(nameof(FindPlayers), 0.1f);
    }

    void FindPlayers()
    {
        Fighter2D[] fighters = FindObjectsOfType<Fighter2D>();

        foreach (Fighter2D fighter in fighters)
        {
            if (fighter.isPlayer1)
            {
                player1Fighter = fighter;
                if (player1NameText != null)
                    player1NameText.text = fighter.name.Replace("_Player1", "");
            }
            else
            {
                player2Fighter = fighter;
                if (player2NameText != null)
                    player2NameText.text = fighter.name.Replace("_Player2", "");
            }
        }

        UpdateHealthBars();
        Debug.Log("🩺 Simple Health Bars connected!");
    }

    public void DamagePlayer1(float damage)
    {
        player1Health = Mathf.Max(0, player1Health - damage);
        UpdateHealthBars();

        if (player1Health <= 0)
        {
            Debug.Log("🏆 Player 2 Wins!");
        }
    }

    public void DamagePlayer2(float damage)
    {
        player2Health = Mathf.Max(0, player2Health - damage);
        UpdateHealthBars();

        if (player2Health <= 0)
        {
            Debug.Log("🏆 Player 1 Wins!");
        }
    }

    void UpdateHealthBars()
    {
        if (player1HealthBarFill != null)
        {
            float healthPercent1 = player1Health / maxHealth;
            player1HealthBarFill.fillAmount = healthPercent1;
        }

        if (player2HealthBarFill != null)
        {
            float healthPercent2 = player2Health / maxHealth;
            player2HealthBarFill.fillAmount = healthPercent2;
        }
    }

    void CreateSimpleHealthUI()
    {
        GameObject canvas = new GameObject("SimpleHealthCanvas");
        Canvas canvasComponent = canvas.AddComponent<Canvas>();
        canvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasComponent.sortingOrder = 100;

        CanvasScaler scaler = canvas.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        canvas.AddComponent<GraphicRaycaster>();
        healthBarCanvas = canvas;

        CreateHealthBar(true, new Vector2(50, -30), canvas.transform);

        CreateHealthBar(false, new Vector2(-50, -30), canvas.transform);

        Debug.Log("✅ Simple Health UI created!");
    }

    void CreateHealthBar(bool isPlayer1, Vector2 position, Transform parent)
    {
        GameObject container = new GameObject(isPlayer1 ? "Player1HealthBar" : "Player2HealthBar");
        RectTransform containerRect = container.AddComponent<RectTransform>();
        container.transform.SetParent(parent, false);

        containerRect.anchorMin = isPlayer1 ? new Vector2(0, 1) : new Vector2(1, 1);
        containerRect.anchorMax = isPlayer1 ? new Vector2(0, 1) : new Vector2(1, 1);
        containerRect.pivot = isPlayer1 ? new Vector2(0, 1) : new Vector2(1, 1);
        containerRect.anchoredPosition = position;
        containerRect.sizeDelta = new Vector2(300, 60);

        GameObject nameObj = new GameObject("PlayerName");
        TextMeshProUGUI nameText = nameObj.AddComponent<TextMeshProUGUI>();
        nameObj.transform.SetParent(container.transform, false);

        RectTransform nameRect = nameObj.GetComponent<RectTransform>();
        nameRect.anchorMin = new Vector2(0, 0.7f);
        nameRect.anchorMax = new Vector2(1, 1f);
        nameRect.offsetMin = Vector2.zero;
        nameRect.offsetMax = Vector2.zero;

        nameText.text = isPlayer1 ? "Player 1" : "Player 2";
        nameText.fontSize = 16;
        nameText.color = Color.white;
        nameText.alignment = TextAlignmentOptions.Center;
        nameText.fontStyle = FontStyles.Bold;

        GameObject bgBorder = new GameObject("HealthBarBorder");
        Image bgBorderImage = bgBorder.AddComponent<Image>();
        bgBorder.transform.SetParent(container.transform, false);

        RectTransform bgBorderRect = bgBorder.GetComponent<RectTransform>();
        bgBorderRect.anchorMin = new Vector2(0, 0.2f);
        bgBorderRect.anchorMax = new Vector2(1, 0.65f);
        bgBorderRect.offsetMin = Vector2.zero;
        bgBorderRect.offsetMax = Vector2.zero;

        bgBorderImage.color = backgroundColor; 

        GameObject bgDamage = new GameObject("HealthBarDamage");
        Image bgDamageImage = bgDamage.AddComponent<Image>();
        bgDamage.transform.SetParent(container.transform, false);

        RectTransform bgDamageRect = bgDamage.GetComponent<RectTransform>();
        bgDamageRect.anchorMin = new Vector2(0.02f, 0.25f);
        bgDamageRect.anchorMax = new Vector2(0.98f, 0.6f);
        bgDamageRect.offsetMin = Vector2.zero;
        bgDamageRect.offsetMax = Vector2.zero;

        bgDamageImage.color = damageColor; 

        GameObject healthFill = new GameObject("HealthBarFill");
        Image healthFillImage = healthFill.AddComponent<Image>();
        healthFill.transform.SetParent(container.transform, false);

        RectTransform healthFillRect = healthFill.GetComponent<RectTransform>();
        healthFillRect.anchorMin = new Vector2(0.02f, 0.25f);
        healthFillRect.anchorMax = new Vector2(0.98f, 0.6f);
        healthFillRect.offsetMin = Vector2.zero;
        healthFillRect.offsetMax = Vector2.zero;

        healthFillImage.color = healthColor; 
        healthFillImage.type = Image.Type.Filled;
        healthFillImage.fillMethod = Image.FillMethod.Horizontal;
        healthFillImage.fillAmount = 1f; 


        if (isPlayer1)
        {
            player1HealthBarFill = healthFillImage;
            player1HealthBarBackground = bgDamageImage;
            player1NameText = nameText;
        }
        else
        {
            player2HealthBarFill = healthFillImage;
            player2HealthBarBackground = bgDamageImage;
            player2NameText = nameText;
        }
    }

    public void ResetHealth()
    {
        player1Health = maxHealth;
        player2Health = maxHealth;
        UpdateHealthBars();
    }

    public float GetPlayer1Health() => player1Health;
    public float GetPlayer2Health() => player2Health;
}
