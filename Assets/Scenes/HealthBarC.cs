using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro; 

public class CustomHealthBarConnector : MonoBehaviour
{
    [Header("Player 1 Health Bar")]
    public Transform player1HealthCurrent;
    public Transform player1HealthTotal;
    public TextMeshProUGUI player1HealthText; 

    [Header("Player 2 Health Bar")]
    public Transform player2HealthCurrent;
    public Transform player2HealthTotal;
    public TextMeshProUGUI player2HealthText; 

    [Header("Health Settings")]
    public float baseHealth = 100f;
    public float championHealthBonus = 50f;

    private float maxHealthPlayer1;
    private float maxHealthPlayer2;
    private float player1Health;
    private float player2Health;
    private Vector3 player1OriginalScale;
    private Vector3 player2OriginalScale;

    private string currentStage;
    private Fighter2D player1Fighter;
    private Fighter2D player2Fighter;

    void Start()
    {
        DetectCurrentStage();

        if (player1HealthCurrent != null)
            player1OriginalScale = player1HealthCurrent.localScale;
        if (player2HealthCurrent != null)
            player2OriginalScale = player2HealthCurrent.localScale;

        Debug.Log($"🩺 Health System initializing for {currentStage} stage");

        Invoke(nameof(SetupStageBasedHealth), 0.5f);
    }

    void DetectCurrentStage()
    {
        string sceneName = SceneManager.GetActiveScene().name.ToLower();

        if (sceneName.Contains("beach"))
            currentStage = "Beach";
        else if (sceneName.Contains("grass"))
            currentStage = "Grassland";
        else if (sceneName.Contains("lava"))
            currentStage = "Lava";
        else if (sceneName.Contains("stone"))
            currentStage = "StoneAge";
        else
            currentStage = "Unknown";

        Debug.Log($"🏟️ Detected stage: {currentStage}");
    }

    void SetupStageBasedHealth()
    {
        Fighter2D[] fighters = FindObjectsOfType<Fighter2D>();

        foreach (Fighter2D fighter in fighters)
        {
            if (fighter.isPlayer1)
                player1Fighter = fighter;
            else
                player2Fighter = fighter;
        }

        if (player1Fighter == null || player2Fighter == null)
        {
            Debug.Log("⏳ Fighters not found yet, retrying...");
            Invoke(nameof(SetupStageBasedHealth), 0.5f);
            return;
        }

        maxHealthPlayer1 = CalculateHealthForFighter(player1Fighter);
        maxHealthPlayer2 = CalculateHealthForFighter(player2Fighter);

        player1Health = maxHealthPlayer1;
        player2Health = maxHealthPlayer2;

        UpdateHealthBars();

        string p1Status = IsStageChampion(player1Fighter) ? "🏆 CHAMPION" : "Regular";
        string p2Status = IsStageChampion(player2Fighter) ? "🏆 CHAMPION" : "Regular";

        Debug.Log($"💪 Player 1 ({player1Fighter.name}): {maxHealthPlayer1} HP - {p1Status}");
        Debug.Log($"💪 Player 2 ({player2Fighter.name}): {maxHealthPlayer2} HP - {p2Status}");
        Debug.Log($"✅ Stage-based health system with numerical display ready!");
    }

    float CalculateHealthForFighter(Fighter2D fighter)
    {
        if (IsStageChampion(fighter))
        {
            return baseHealth + championHealthBonus; 
        }
        return baseHealth; 
    }

    bool IsStageChampion(Fighter2D fighter)
    {
        string fighterName = fighter.name.Replace("_Player1", "").Replace("_Player2", "").Replace("(Clone)", "");

        switch (currentStage)
        {
            case "StoneAge":
                return fighterName == "A12" || fighterName == "X-Man";
            case "Lava":
                return fighterName == "Amy" || fighterName == "Devilman";
            case "Grassland":
                return fighterName == "Kwesi" || fighterName == "Roi";
            case "Beach":
                return fighterName == "MachoMan" || fighterName == "KimYuna";
            default:
                return false;
        }
    }

    public void DamagePlayer1(float damage)
    {
        player1Health = Mathf.Max(0, player1Health - damage);
        UpdateHealthBars();

        Debug.Log($"💔 Player 1 damaged: {damage}, Health: {player1Health}/{maxHealthPlayer1}");

        if (player1Health <= 0)
        {
            if (player1Fighter != null)
            {
                player1Fighter.SetLoseState();
            }

            Debug.Log("🏆 Player 2 Wins!");
        }
    }

    public void DamagePlayer2(float damage)
    {
        player2Health = Mathf.Max(0, player2Health - damage);
        UpdateHealthBars();

        Debug.Log($"💔 Player 2 damaged: {damage}, Health: {player2Health}/{maxHealthPlayer2}");

        if (player2Health <= 0)
        {
            if (player2Fighter != null)
            {
                player2Fighter.SetLoseState();
            }

            Debug.Log("🏆 Player 1 Wins!");
        }
    }

    void UpdateHealthBars()
    {
        if (player1HealthCurrent != null)
        {
            float healthPercent1 = player1Health / maxHealthPlayer1;

            Vector3 newScale = player1OriginalScale;
            newScale.x = player1OriginalScale.x * healthPercent1;
            player1HealthCurrent.localScale = newScale;

            RectTransform rectTransform = player1HealthCurrent.GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                Vector3 currentPos = rectTransform.localPosition;
                float offsetX = (player1OriginalScale.x - newScale.x) * 50f * 0.5f;
                rectTransform.localPosition = new Vector3(currentPos.x - offsetX, currentPos.y, currentPos.z);
            }
        }

        if (player2HealthCurrent != null)
        {
            float healthPercent2 = player2Health / maxHealthPlayer2;

            Vector3 newScale = player2OriginalScale;
            newScale.x = player2OriginalScale.x * healthPercent2;
            player2HealthCurrent.localScale = newScale;

            RectTransform rectTransform = player2HealthCurrent.GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                Vector3 currentPos = rectTransform.localPosition;
                float offsetX = (player2OriginalScale.x - newScale.x) * 50f * 0.5f;
                rectTransform.localPosition = new Vector3(currentPos.x + offsetX, currentPos.y, currentPos.z);
            }
        }

        UpdateHealthText();
    }

    void UpdateHealthText()
    {
        if (player1HealthText != null)
        {
            int currentHP1 = Mathf.RoundToInt(player1Health);
            int maxHP1 = Mathf.RoundToInt(maxHealthPlayer1);
            player1HealthText.text = $"{currentHP1}/{maxHP1}";

            float healthPercent1 = player1Health / maxHealthPlayer1;
            if (healthPercent1 > 0.6f)
                player1HealthText.color = Color.white;
            else if (healthPercent1 > 0.3f)
                player1HealthText.color = Color.yellow;
            else
                player1HealthText.color = Color.red;
        }

        if (player2HealthText != null)
        {
            int currentHP2 = Mathf.RoundToInt(player2Health);
            int maxHP2 = Mathf.RoundToInt(maxHealthPlayer2);
            player2HealthText.text = $"{currentHP2}/{maxHP2}";

            float healthPercent2 = player2Health / maxHealthPlayer2;
            if (healthPercent2 > 0.6f)
                player2HealthText.color = Color.white;
            else if (healthPercent2 > 0.3f)
                player2HealthText.color = Color.yellow;
            else
                player2HealthText.color = Color.red;
        }
    }

    public void ResetHealth()
    {
        player1Health = maxHealthPlayer1;
        player2Health = maxHealthPlayer2;
        UpdateHealthBars();
    }

    public void HealPlayer1(float healAmount)
    {
        player1Health = Mathf.Min(maxHealthPlayer1, player1Health + healAmount);
        UpdateHealthBars();
        Debug.Log($"💚 Player 1 healed: {healAmount}, Health: {player1Health}/{maxHealthPlayer1}");
    }

    public void HealPlayer2(float healAmount)
    {
        player2Health = Mathf.Min(maxHealthPlayer2, player2Health + healAmount);
        UpdateHealthBars();
        Debug.Log($"💚 Player 2 healed: {healAmount}, Health: {player2Health}/{maxHealthPlayer2}");
    }

    public float GetPlayer1Health() => player1Health;
    public float GetPlayer2Health() => player2Health;
    public float GetPlayer1MaxHealth() => maxHealthPlayer1;
    public float GetPlayer2MaxHealth() => maxHealthPlayer2;

    public bool IsPlayer1Champion() => IsStageChampion(player1Fighter);
    public bool IsPlayer2Champion() => IsStageChampion(player2Fighter);
}
