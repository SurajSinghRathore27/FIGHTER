using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class UniversalPauseManager : MonoBehaviour
{
    [Header("Pause Settings")]
    public KeyCode pauseKey = KeyCode.Escape;
    public string mainMenuSceneName = "Main Menu";

    [Header("Pause UI")]
    public GameObject pauseMenuCanvas;
    public Button resumeButton;
    public Button mainMenuButton;
    public Button quitGameButton;
    public TextMeshProUGUI pauseTitle;

    [Header("Audio Settings")]
    public bool muteAudioOnPause = true;

    private bool isPaused = false;
    private float originalTimeScale = 1f;
    private float originalAudioVolume = 1f;
    private Canvas pauseCanvas;

    void Start()
    {
        if (pauseMenuCanvas == null)
        {
            CreatePauseMenu();
        }

        originalTimeScale = Time.timeScale;
        originalAudioVolume = AudioListener.volume;

        ResumeGame();

        Debug.Log("⏸️ Universal Pause Manager initialized");
    }

    void Update()
    {
        if (Input.GetKeyDown(pauseKey))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }

        if (isPaused && Time.timeScale != 0f)
        {
            Time.timeScale = 0f;
        }
    }

    public void PauseGame()
    {
        if (isPaused) return;

        isPaused = true;
        Time.timeScale = 0f;

        if (muteAudioOnPause)
        {
            AudioListener.volume = 0f;
        }

        if (pauseMenuCanvas != null)
        {
            pauseMenuCanvas.SetActive(true);
        }

        DisableFighterInput();

        Debug.Log("⏸️ Game Paused");
    }

    public void ResumeGame()
    {
        if (!isPaused) return;

        isPaused = false;
        Time.timeScale = originalTimeScale;

        AudioListener.volume = originalAudioVolume;

        if (pauseMenuCanvas != null)
        {
            pauseMenuCanvas.SetActive(false);
        }

        EnableFighterInput();

        Debug.Log("▶️ Game Resumed");
    }

    public void QuitToMainMenu()
    {
        Debug.Log("🏠 Returning to Main Menu...");

        Time.timeScale = 1f;
        AudioListener.volume = originalAudioVolume;

        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("🚪 Quitting Game...");

        Time.timeScale = 1f;
        AudioListener.volume = originalAudioVolume;

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void DisableFighterInput()
    {
        Fighter2D[] fighters = FindObjectsOfType<Fighter2D>();
        foreach (Fighter2D fighter in fighters)
        {
            fighter.enabled = false;
        }

        StageSpecialPowers specialPowers = FindObjectOfType<StageSpecialPowers>();
        if (specialPowers != null)
        {
            specialPowers.enabled = false;
        }
    }

    void EnableFighterInput()
    {
        Fighter2D[] fighters = FindObjectsOfType<Fighter2D>();
        foreach (Fighter2D fighter in fighters)
        {
            if (!fighter.IsDefeated())
            {
                fighter.enabled = true;
            }
        }

        StageSpecialPowers specialPowers = FindObjectOfType<StageSpecialPowers>();
        if (specialPowers != null)
        {
            specialPowers.enabled = true;
        }
    }

    void CreatePauseMenu()
    {
        GameObject canvasObj = new GameObject("PauseMenuCanvas");
        pauseCanvas = canvasObj.AddComponent<Canvas>();
        pauseCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        pauseCanvas.sortingOrder = 1000; 

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        canvasObj.AddComponent<GraphicRaycaster>();
        pauseMenuCanvas = canvasObj;

        GameObject bgPanel = new GameObject("BackgroundPanel");
        bgPanel.transform.SetParent(canvasObj.transform, false);

        Image bgImage = bgPanel.AddComponent<Image>();
        bgImage.color = new Color(0, 0, 0, 0.8f); 

        RectTransform bgRect = bgPanel.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        GameObject mainPanel = new GameObject("MainPanel");
        mainPanel.transform.SetParent(canvasObj.transform, false);

        Image panelImage = mainPanel.AddComponent<Image>();
        panelImage.color = new Color(0.2f, 0.2f, 0.2f, 0.95f); 

        RectTransform panelRect = mainPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(400, 500);
        panelRect.anchoredPosition = Vector2.zero;

        GameObject titleObj = new GameObject("PauseTitle");
        titleObj.transform.SetParent(mainPanel.transform, false);

        pauseTitle = titleObj.AddComponent<TextMeshProUGUI>();
        pauseTitle.text = "GAME PAUSED";
        pauseTitle.fontSize = 36;
        pauseTitle.color = Color.white;
        pauseTitle.alignment = TextAlignmentOptions.Center;
        pauseTitle.fontStyle = FontStyles.Bold;

        RectTransform titleRect = titleObj.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0, 0.8f);
        titleRect.anchorMax = new Vector2(1, 1f);
        titleRect.offsetMin = new Vector2(20, -10);
        titleRect.offsetMax = new Vector2(-20, -10);

        resumeButton = CreatePauseButton("Resume Game", new Vector2(0, 0.6f), new Vector2(1, 0.75f), mainPanel.transform);
        mainMenuButton = CreatePauseButton("Main Menu", new Vector2(0, 0.4f), new Vector2(1, 0.55f), mainPanel.transform);
        quitGameButton = CreatePauseButton("Quit Game", new Vector2(0, 0.2f), new Vector2(1, 0.35f), mainPanel.transform);

        resumeButton.onClick.AddListener(ResumeGame);
        mainMenuButton.onClick.AddListener(QuitToMainMenu);
        quitGameButton.onClick.AddListener(QuitGame);

        GameObject controlsObj = new GameObject("ControlsText");
        controlsObj.transform.SetParent(mainPanel.transform, false);

        TextMeshProUGUI controlsText = controlsObj.AddComponent<TextMeshProUGUI>();
        controlsText.text = "Press ESC to toggle pause\n\n" +
                           "Player 1: H/K/U + A/S/D + Q (Special)\n" +
                           "Player 2: Arrows + 1/2/3 + Enter (Special)";
        controlsText.fontSize = 14;
        controlsText.color = Color.gray;
        controlsText.alignment = TextAlignmentOptions.Center;

        RectTransform controlsRect = controlsObj.GetComponent<RectTransform>();
        controlsRect.anchorMin = new Vector2(0, 0f);
        controlsRect.anchorMax = new Vector2(1, 0.15f);
        controlsRect.offsetMin = new Vector2(10, 10);
        controlsRect.offsetMax = new Vector2(-10, -10);

        pauseMenuCanvas.SetActive(false);

        Debug.Log("✅ Pause Menu UI created");
    }

    Button CreatePauseButton(string text, Vector2 anchorMin, Vector2 anchorMax, Transform parent)
    {
        GameObject buttonObj = new GameObject($"Button_{text.Replace(" ", "")}");
        buttonObj.transform.SetParent(parent, false);

        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = new Color(0.4f, 0.4f, 0.4f, 1f);

        Button button = buttonObj.AddComponent<Button>();

        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.4f, 0.4f, 0.4f, 1f);
        colors.highlightedColor = new Color(0.6f, 0.6f, 0.6f, 1f);
        colors.pressedColor = new Color(0.3f, 0.3f, 0.3f, 1f);
        button.colors = colors;

        RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
        buttonRect.anchorMin = anchorMin;
        buttonRect.anchorMax = anchorMax;
        buttonRect.offsetMin = new Vector2(30, 5);
        buttonRect.offsetMax = new Vector2(-30, -5);

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(buttonObj.transform, false);

        TextMeshProUGUI buttonText = textObj.AddComponent<TextMeshProUGUI>();
        buttonText.text = text;
        buttonText.fontSize = 20;
        buttonText.color = Color.white;
        buttonText.alignment = TextAlignmentOptions.Center;
        buttonText.fontStyle = FontStyles.Bold;

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        return button;
    }

    public bool IsPaused() => isPaused;

    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && !isPaused)
        {
            PauseGame();
        }
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus && !isPaused)
        {
            PauseGame();
        }
    }
}
