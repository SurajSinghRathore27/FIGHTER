using UnityEngine;
using UnityEngine.SceneManagement;

public class StageSpecialPowers : MonoBehaviour
{
    [Header("Stage Power Settings")]
    public float specialPowerCooldown = 8f;
    public int specialPowerDamage = 25;
    public float specialPowerRange = 3f;

    [Header("Visual Effects")]
    public bool enableSpecialEffects = true;
    public float effectDuration = 2f;

    private string currentStage;
    private Fighter2D[] fighters;

    private float player1LastSpecialTime = -10f;
    private float player2LastSpecialTime = -10f;

    private bool showDebugLogs = true;

    void Start()
    {
        DetectCurrentStage();
        FindFighters();

        Debug.Log($"⚡ Stage Special Powers activated for: {currentStage}");
    }

    void Update()
    {
        HandleSpecialPowerInput();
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
    }

    void FindFighters()
    {
        fighters = FindObjectsOfType<Fighter2D>();
        Debug.Log($"🥊 Found {fighters.Length} fighters for special powers");
    }

    void HandleSpecialPowerInput()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (Time.time >= player1LastSpecialTime + specialPowerCooldown)
            {
                Fighter2D player1 = GetPlayer(true);
                if (player1 != null && !player1.IsDefeated())
                {
                    ActivateSpecialPower(player1, true);
                    player1LastSpecialTime = Time.time;
                }
                else
                {
                    Debug.Log("⚡ Player 1 cannot use special power (defeated or not found)");
                }
            }
            else
            {
                float remaining = (player1LastSpecialTime + specialPowerCooldown) - Time.time;
                Debug.Log($"⏳ Player 1 special power cooldown: {remaining:F1}s");
            }
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (Time.time >= player2LastSpecialTime + specialPowerCooldown)
            {
                Fighter2D player2 = GetPlayer(false);
                if (player2 != null && !player2.IsDefeated())
                {
                    ActivateSpecialPower(player2, false);
                    player2LastSpecialTime = Time.time;
                }
                else
                {
                    Debug.Log("⚡ Player 2 cannot use special power (defeated or not found)");
                }
            }
            else
            {
                float remaining = (player2LastSpecialTime + specialPowerCooldown) - Time.time;
                Debug.Log($"⏳ Player 2 special power cooldown: {remaining:F1}s");
            }
        }
    }

    Fighter2D GetPlayer(bool isPlayer1)
    {
        foreach (Fighter2D fighter in fighters)
        {
            if (fighter.isPlayer1 == isPlayer1)
                return fighter;
        }
        return null;
    }

    void ActivateSpecialPower(Fighter2D caster, bool isPlayer1)
    {
        string playerName = isPlayer1 ? "Player 1" : "Player 2";

        switch (currentStage)
        {
            case "Beach":
                BeachSpecialPower(caster, playerName);
                break;
            case "Grassland":
                GrasslandSpecialPower(caster, playerName);
                break;
            case "Lava":
                LavaSpecialPower(caster, playerName);
                break;
            case "StoneAge":
                StoneAgeSpecialPower(caster, playerName);
                break;
            default:
                DefaultSpecialPower(caster, playerName);
                break;
        }
    }

    void BeachSpecialPower(Fighter2D caster, string playerName)
    {
        Debug.Log($"🌊 {playerName} uses TIDAL WAVE! (Beach Special)");

        CustomHealthBarConnector healthSystem = FindObjectOfType<CustomHealthBarConnector>();
        if (healthSystem != null)
        {
            float healAmount = 15f;
            if (caster.isPlayer1)
            {
                if (caster.isPlayer1)
                {
                    healthSystem.HealPlayer1(healAmount);
                    healthSystem.DamagePlayer2(specialPowerDamage);
                }
                else
                {
                    healthSystem.HealPlayer2(healAmount);
                    healthSystem.DamagePlayer1(specialPowerDamage);
                }

            }
            else
            {
                healthSystem.DamagePlayer2(-healAmount);
                healthSystem.DamagePlayer1(specialPowerDamage);
            }
        }

        StartCoroutine(BeachWaveEffect(caster));

        Debug.Log($"💚 {playerName} healed {15} HP and dealt {specialPowerDamage} splash damage!");
    }

    void GrasslandSpecialPower(Fighter2D caster, string playerName)
    {
        Debug.Log($"🌪️ {playerName} uses WIND GUST! (Grassland Special)");

        Fighter2D opponent = GetPlayer(!caster.isPlayer1);
        if (opponent != null && !opponent.IsDefeated())
        {
            Rigidbody2D opponentRb = opponent.GetComponent<Rigidbody2D>();
            if (opponentRb != null)
            {
                Vector2 direction = (opponent.transform.position - caster.transform.position).normalized;
                opponentRb.AddForce(direction * 20f, ForceMode2D.Impulse);

                CustomHealthBarConnector healthSystem = FindObjectOfType<CustomHealthBarConnector>();
                if (healthSystem != null)
                {
                    if (opponent.isPlayer1)
                        healthSystem.DamagePlayer1(specialPowerDamage);
                    else
                        healthSystem.DamagePlayer2(specialPowerDamage);
                }
            }
        }

        StartCoroutine(GrasslandWindEffect(caster));

        Debug.Log($"💨 {playerName} knocked back opponent with wind damage!");
    }

    void LavaSpecialPower(Fighter2D caster, string playerName)
    {
        Debug.Log($"🔥 {playerName} uses LAVA ERUPTION! (Lava Special)");

        Vector3 casterPos = caster.transform.position;
        Fighter2D opponent = GetPlayer(!caster.isPlayer1);

        if (opponent != null && !opponent.IsDefeated())
        {
            float distance = Vector3.Distance(casterPos, opponent.transform.position);

            if (distance <= specialPowerRange)
            {
                CustomHealthBarConnector healthSystem = FindObjectOfType<CustomHealthBarConnector>();
                if (healthSystem != null)
                {
                    int fireDamage = specialPowerDamage + 10; 
                    if (opponent.isPlayer1)
                        healthSystem.DamagePlayer1(fireDamage);
                    else
                        healthSystem.DamagePlayer2(fireDamage);
                }

                Rigidbody2D opponentRb = opponent.GetComponent<Rigidbody2D>();
                if (opponentRb != null)
                {
                    Vector2 direction = (opponent.transform.position - casterPos).normalized;
                    opponentRb.AddForce(direction * 15f + Vector2.up * 8f, ForceMode2D.Impulse);
                }

                Debug.Log($"🔥 {playerName} scorched opponent with {specialPowerDamage + 10} fire damage!");
            }
            else
            {
                Debug.Log($"🔥 {playerName}'s lava eruption missed - opponent too far!");
            }
        }

        StartCoroutine(LavaFireEffect(caster));
    }

    void StoneAgeSpecialPower(Fighter2D caster, string playerName)
    {
        Debug.Log($"🪨 {playerName} uses EARTHQUAKE! (StoneAge Special)");

        Fighter2D opponent = GetPlayer(!caster.isPlayer1);
        if (opponent != null && !opponent.IsDefeated())
        {
            Rigidbody2D opponentRb = opponent.GetComponent<Rigidbody2D>();
            if (opponentRb != null)
            {
                opponentRb.AddForce(Vector2.up * 12f, ForceMode2D.Impulse);
            }

            CustomHealthBarConnector healthSystem = FindObjectOfType<CustomHealthBarConnector>();
            if (healthSystem != null)
            {
                if (opponent.isPlayer1)
                    healthSystem.DamagePlayer1(specialPowerDamage);
                else
                    healthSystem.DamagePlayer2(specialPowerDamage);
            }
        }

        StartCoroutine(EarthquakeEffect());

        Debug.Log($"⚡ {playerName} caused an earthquake dealing {specialPowerDamage} damage!");
    }

    void DefaultSpecialPower(Fighter2D caster, string playerName)
    {
        Debug.Log($"⚡ {playerName} uses ENERGY BLAST! (Default Special)");

        Fighter2D opponent = GetPlayer(!caster.isPlayer1);
        if (opponent != null && !opponent.IsDefeated())
        {
            CustomHealthBarConnector healthSystem = FindObjectOfType<CustomHealthBarConnector>();
            if (healthSystem != null)
            {
                if (opponent.isPlayer1)
                    healthSystem.DamagePlayer1(specialPowerDamage);
                else
                    healthSystem.DamagePlayer2(specialPowerDamage);
            }
        }
    }

    System.Collections.IEnumerator BeachWaveEffect(Fighter2D caster)
    {
        SpriteRenderer sr = caster.GetComponent<SpriteRenderer>();
        Color originalColor = sr.color;

        for (int i = 0; i < 6; i++)
        {
            sr.color = Color.cyan;
            yield return new WaitForSeconds(0.1f);
            sr.color = Color.blue;
            yield return new WaitForSeconds(0.1f);
        }

        sr.color = originalColor;
    }

    System.Collections.IEnumerator GrasslandWindEffect(Fighter2D caster)
    {
        SpriteRenderer sr = caster.GetComponent<SpriteRenderer>();
        Vector3 originalScale = caster.transform.localScale;

        for (int i = 0; i < 8; i++)
        {
            sr.color = Color.green;
            caster.transform.localScale = originalScale * (1f + (i * 0.1f));
            yield return new WaitForSeconds(0.05f);
            sr.color = Color.white;
            yield return new WaitForSeconds(0.05f);
        }

        caster.transform.localScale = originalScale;
        sr.color = Color.white;
    }

    System.Collections.IEnumerator LavaFireEffect(Fighter2D caster)
    {
        SpriteRenderer sr = caster.GetComponent<SpriteRenderer>();
        Color originalColor = sr.color;

        for (int i = 0; i < 10; i++)
        {
            sr.color = Color.red;
            yield return new WaitForSeconds(0.08f);
            sr.color = Color.yellow;
            yield return new WaitForSeconds(0.08f);
            sr.color = new Color(1f, 0.5f, 0f); 
            yield return new WaitForSeconds(0.04f);
        }

        sr.color = originalColor;
    }

    System.Collections.IEnumerator EarthquakeEffect()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null) yield break;

        Vector3 originalPos = mainCamera.transform.position;

        for (int i = 0; i < 20; i++)
        {
            Vector3 shakeOffset = Random.insideUnitCircle * 0.3f;
            mainCamera.transform.position = originalPos + shakeOffset;
            yield return new WaitForSeconds(0.05f);
        }

        mainCamera.transform.position = originalPos;
    }

    public float GetPlayer1CooldownRemaining()
    {
        return Mathf.Max(0, (player1LastSpecialTime + specialPowerCooldown) - Time.time);
    }

    public float GetPlayer2CooldownRemaining()
    {
        return Mathf.Max(0, (player2LastSpecialTime + specialPowerCooldown) - Time.time);
    }

    public bool CanPlayer1UseSpecial()
    {
        return Time.time >= player1LastSpecialTime + specialPowerCooldown;
    }

    public bool CanPlayer2UseSpecial()
    {
        return Time.time >= player2LastSpecialTime + specialPowerCooldown;
    }
}
