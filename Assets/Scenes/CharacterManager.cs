using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class FighterPrefabMapping
{
    public string fighterName;
    public GameObject fighterPrefab;
}

public class CharacterManager : MonoBehaviour
{
    [Header("Fighter Prefabs - ASSIGN IN INSPECTOR")]
    public List<FighterPrefabMapping> fighterPrefabs = new List<FighterPrefabMapping>();

    [Header("Spawn Positions")]
    public Transform player1SpawnPoint;
    public Transform player2SpawnPoint;

    [Header("Default Spawn Settings")]
    public Vector2 defaultPlayer1Position = new Vector2(-5f, 0f);
    public Vector2 defaultPlayer2Position = new Vector2(5f, 0f);

    [Header("Camera Integration")]
    public FightingCameraController cameraController;

    [Header("Debug")]
    public bool showDebugLogs = true;

    private GameObject player1Fighter;
    private GameObject player2Fighter;

    private void Start()
    {
        SpawnSelectedCharacters();
    }

    void SpawnSelectedCharacters()
    {
        string selectedPlayer1 = PlayerPrefs.GetString("SelectedPlayer1", "");
        string selectedPlayer2 = PlayerPrefs.GetString("SelectedPlayer2", "");

        Debug.Log("🔍 === CHARACTER SPAWNING DEBUG ===");
        Debug.Log($"🎮 PlayerPrefs Player 1: '{selectedPlayer1}'");
        Debug.Log($"🎮 PlayerPrefs Player 2: '{selectedPlayer2}'");

        Debug.Log("📦 Available Fighter Prefabs:");
        foreach (FighterPrefabMapping mapping in fighterPrefabs)
        {
            Debug.Log($"   - '{mapping.fighterName}' -> {(mapping.fighterPrefab != null ? "✅" : "❌")}");
        }
        Debug.Log("🔍 ================================");

        if (!string.IsNullOrEmpty(selectedPlayer1))
        {
            player1Fighter = SpawnFighterFromPrefab(selectedPlayer1, GetPlayer1SpawnPosition(), true);
        }
        else
        {
            Debug.LogWarning("⚠️ No Player 1 selected! Spawning default fighter.");
            player1Fighter = SpawnFighterFromPrefab("A12", GetPlayer1SpawnPosition(), true);
        }

        if (!string.IsNullOrEmpty(selectedPlayer2))
        {
            player2Fighter = SpawnFighterFromPrefab(selectedPlayer2, GetPlayer2SpawnPosition(), false);
        }
        else
        {
            Debug.LogWarning("⚠️ No Player 2 selected! Spawning default fighter.");
            player2Fighter = SpawnFighterFromPrefab("Amy", GetPlayer2SpawnPosition(), false);
        }

        if (player1Fighter != null && player2Fighter != null)
        {
            Debug.Log("✅ Both fighters spawned successfully!");
            SetupMirrorFacing();
            SetupCameraTracking();
        }
        else
        {
            Debug.LogError($"❌ Failed to spawn fighters! P1: {(player1Fighter != null ? "✅" : "❌")}, P2: {(player2Fighter != null ? "✅" : "❌")}");
        }
    }

    GameObject SpawnFighterFromPrefab(string fighterName, Vector3 spawnPosition, bool isPlayer1)
    {
        GameObject fighterPrefab = GetFighterPrefab(fighterName);

        if (fighterPrefab == null)
        {
            Debug.LogError($"❌ Fighter prefab not found for: {fighterName}");
            return null;
        }

        GameObject spawnedFighter = Instantiate(fighterPrefab, spawnPosition, Quaternion.identity);
        spawnedFighter.name = $"{fighterName}_Player{(isPlayer1 ? "1" : "2")}";

        SetupFighter2DForPlayer(spawnedFighter, isPlayer1, fighterName);

        if (showDebugLogs)
        {
            Debug.Log($"✅ Spawned {fighterName} for Player {(isPlayer1 ? "1" : "2")} at {spawnPosition}");
        }

        return spawnedFighter;
    }

    void SetupFighter2DForPlayer(GameObject fighter, bool isPlayer1, string fighterName)
    {
        Fighter2D fighterScript = fighter.GetComponent<Fighter2D>();

        if (fighterScript == null)
        {
            Debug.LogWarning($"⚠️ No Fighter2D component found on {fighterName} prefab!");
            return;
        }

        fighterScript.isPlayer1 = isPlayer1;

        fighterScript.enabled = true;
        fighterScript.isPlayer1 = isPlayer1;

        PlayerInputHandler existingHandler = fighter.GetComponent<PlayerInputHandler>();
        if (existingHandler != null)
        {
            DestroyImmediate(existingHandler);
            Debug.Log($"🗑️ Removed conflicting PlayerInputHandler from {fighterName}");
        }

        Rigidbody2D rb = fighter.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.isKinematic = false; 
            rb.gravityScale = 2f;
            rb.freezeRotation = true;
        }

        SpriteRenderer sr = fighter.GetComponent<SpriteRenderer>();
        if (!isPlayer1 && sr != null)
        {
            sr.flipX = true;
            fighterScript.SetFacingDirection(false);
        }

        Debug.Log($"✅ Setup Fighter2D for {fighterName} Player {(isPlayer1 ? "1" : "2")} - isPlayer1={isPlayer1} - Controls: {(isPlayer1 ? "H/K/U/A/S/D" : "Arrows/1/2/3")}");
    }


    void SetupMirrorFacing()
    {
        if (player1Fighter != null && player2Fighter != null)
        {
            Vector3 player1Pos = player1Fighter.transform.position;
            Vector3 player2Pos = player2Fighter.transform.position;

            SpriteRenderer p1Sprite = player1Fighter.GetComponent<SpriteRenderer>();
            SpriteRenderer p2Sprite = player2Fighter.GetComponent<SpriteRenderer>();

            if (p1Sprite != null && p2Sprite != null)
            {
                if (player2Pos.x > player1Pos.x)
                {
                    p1Sprite.flipX = false;  
                    p2Sprite.flipX = true;   
                }
                else
                {
                    p1Sprite.flipX = true;   
                    p2Sprite.flipX = false;  
                }
            }

            if (showDebugLogs)
            {
                Debug.Log($"🪞 Mirror setup complete: P1 at {player1Pos.x:F1}, P2 at {player2Pos.x:F1}");
            }
        }
    }

    void SetupCameraTracking()
    {
        if (cameraController == null)
        {
            cameraController = FindObjectOfType<FightingCameraController>();
        }

        if (cameraController != null && player1Fighter != null && player2Fighter != null)
        {
            cameraController.SetPlayers(player1Fighter.transform, player2Fighter.transform);
            Debug.Log("📹 Camera tracking setup complete!");
        }
        else
        {
            Debug.LogWarning("⚠️ Camera controller or players not found for camera setup!");
        }
    }

    GameObject GetFighterPrefab(string fighterName)
    {
        foreach (FighterPrefabMapping mapping in fighterPrefabs)
        {
            if (mapping.fighterName.Equals(fighterName, System.StringComparison.OrdinalIgnoreCase))
            {
                return mapping.fighterPrefab;
            }
        }
        return null;
    }

    Vector3 GetPlayer1SpawnPosition()
    {
        if (player1SpawnPoint != null)
            return player1SpawnPoint.position;
        return new Vector3(defaultPlayer1Position.x, defaultPlayer1Position.y, 0);
    }

    Vector3 GetPlayer2SpawnPosition()
    {
        if (player2SpawnPoint != null)
            return player2SpawnPoint.position;
        return new Vector3(defaultPlayer2Position.x, defaultPlayer2Position.y, 0);
    }

    [ContextMenu("Test Spawn Both Players")]
    void TestSpawnBothPlayers()
    {
        if (Application.isPlaying)
        {
            SpawnSelectedCharacters();
        }
    }
}
