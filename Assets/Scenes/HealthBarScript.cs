using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarManager : MonoBehaviour
{
    [Header("Health Bar UI")]
    public GameObject healthBarCanvas;
    public Slider player1HealthBar;
    public Slider player2HealthBar;
    public TextMeshProUGUI player1HealthText;
    public TextMeshProUGUI player2HealthText;
    public TextMeshProUGUI player1NameText;
    public TextMeshProUGUI player2NameText;

    [Header("Health Bar Settings")]
    public float maxHealth = 100f;
    public Color healthColor = Color.green;
    public Color damageColor = Color.red;
    public Color lowHealthColor =  new Color(1f, 0.5f, 0f);
    public float lowHealthThreshold = 25f;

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
            CreateHealthBarUI();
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
        Debug.Log("🩺 Health bars connected to players!");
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
        if (player1HealthBar != null)
        {
            player1HealthBar.value = player1Health / maxHealth;
            UpdateHealthBarColor(player1HealthBar, player1Health);
        }

        if (player2HealthBar != null)
        {
            player2HealthBar.value = player2Health / maxHealth;
            UpdateHealthBarColor(player2HealthBar, player2Health);
        }

        if (player1HealthText != null)
            player1HealthText.text = $"{player1Health:F0}/{maxHealth:F0}";

        if (player2HealthText != null)
            player2HealthText.text = $"{player2Health:F0}/{maxHealth:F0}";
    }

    void UpdateHealthBarColor(Slider healthBar, float currentHealth)
    {
        Image fillImage = healthBar.fillRect.GetComponent<Image>();

        if (currentHealth <= lowHealthThreshold)
        {
            fillImage.color = lowHealthColor;
        }
        else if (currentHealth < maxHealth * 0.5f)
        {
            fillImage.color = damageColor;
        }
        else
        {
            fillImage.color = healthColor;
        }
    }

    void CreateHealthBarUI()
    {
        GameObject canvas = new GameObject("HealthBarCanvas");
        Canvas canvasComponent = canvas.AddComponent<Canvas>();
        canvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasComponent.sortingOrder = 100;

        CanvasScaler scaler = canvas.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        canvas.AddComponent<GraphicRaycaster>();
        healthBarCanvas = canvas;

        CreatePlayerHealthBar(true, new Vector2(50, -50), canvas.transform);

        CreatePlayerHealthBar(false, new Vector2(-50, -50), canvas.transform);

        Debug.Log("✅ Health Bar UI created!");
    }

    void CreatePlayerHealthBar(bool isPlayer1, Vector2 position, Transform parent)
    {
        GameObject container = new GameObject(isPlayer1 ? "Player1HealthContainer" : "Player2HealthContainer");
        RectTransform containerRect = container.AddComponent<RectTransform>();
        container.transform.SetParent(parent, false);

        containerRect.anchorMin = isPlayer1 ? new Vector2(0, 1) : new Vector2(1, 1);
        containerRect.anchorMax = isPlayer1 ? new Vector2(0, 1) : new Vector2(1, 1);
        containerRect.pivot = isPlayer1 ? new Vector2(0, 1) : new Vector2(1, 1);
        containerRect.anchoredPosition = position;
        containerRect.sizeDelta = new Vector2(300, 80);

        GameObject nameObj = new GameObject("NameText");
        TextMeshProUGUI nameText = nameObj.AddComponent<TextMeshProUGUI>();
        nameObj.transform.SetParent(container.transform, false);

        RectTransform nameRect = nameObj.GetComponent<RectTransform>();
        nameRect.anchorMin = new Vector2(0, 0.6f);
        nameRect.anchorMax = new Vector2(1, 1);
        nameRect.offsetMin = Vector2.zero;
        nameRect.offsetMax = Vector2.zero;

        nameText.text = isPlayer1 ? "Player 1" : "Player 2";
        nameText.fontSize = 18;
        nameText.color = Color.white;
        nameText.alignment = TextAlignmentOptions.Center;

        GameObject bgObj = new GameObject("HealthBarBG");
        Image bgImage = bgObj.AddComponent<Image>();
        bgObj.transform.SetParent(container.transform, false);

        RectTransform bgRect = bgObj.GetComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0, 0.2f);
        bgRect.anchorMax = new Vector2(1, 0.6f);
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        bgImage.color = Color.black;

        GameObject sliderObj = new GameObject("HealthSlider");
        Slider slider = sliderObj.AddComponent<Slider>();
        sliderObj.transform.SetParent(container.transform, false);

        RectTransform sliderRect = sliderObj.GetComponent<RectTransform>();
        sliderRect.anchorMin = new Vector2(0, 0.2f);
        sliderRect.anchorMax = new Vector2(1, 0.6f);
        sliderRect.offsetMin = Vector2.zero;
        sliderRect.offsetMax = Vector2.zero;

        GameObject fillArea = new GameObject("Fill Area");
        RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
        fillArea.transform.SetParent(sliderObj.transform, false);
        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.offsetMin = Vector2.zero;
        fillAreaRect.offsetMax = Vector2.zero;

        GameObject fill = new GameObject("Fill");
        Image fillImage = fill.AddComponent<Image>();
        fill.transform.SetParent(fillArea.transform, false);

        RectTransform fillRect = fill.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        fillImage.color = healthColor;
        fillImage.type = Image.Type.Filled;

        slider.fillRect = fillRect;
        slider.value = 1f;
        slider.interactable = false;

        GameObject healthTextObj = new GameObject("HealthText");
        TextMeshProUGUI healthText = healthTextObj.AddComponent<TextMeshProUGUI>();
        healthTextObj.transform.SetParent(container.transform, false);

        RectTransform healthTextRect = healthTextObj.GetComponent<RectTransform>();
        healthTextRect.anchorMin = new Vector2(0, 0);
        healthTextRect.anchorMax = new Vector2(1, 0.2f);
        healthTextRect.offsetMin = Vector2.zero;
        healthTextRect.offsetMax = Vector2.zero;

        healthText.text = "100/100";
        healthText.fontSize = 14;
        healthText.color = Color.white;
        healthText.alignment = TextAlignmentOptions.Center;

        if (isPlayer1)
        {
            player1HealthBar = slider;
            player1HealthText = healthText;
            player1NameText = nameText;
        }
        else
        {
            player2HealthBar = slider;
            player2HealthText = healthText;
            player2NameText = nameText;
        }
    }

    public float GetPlayer1Health() => player1Health;
    public float GetPlayer2Health() => player2Health;
    public void ResetHealth()
    {
        player1Health = maxHealth;
        player2Health = maxHealth;
        UpdateHealthBars();
    }
}
