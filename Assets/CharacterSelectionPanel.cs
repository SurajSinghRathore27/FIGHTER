using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

[System.Serializable]
public class Fighter
{
    public string name;
    public Sprite portrait;
    public string description;
    public string fighterType; 
    public bool isSelected = false;
}

public class CharacterSelectionPanel : MonoBehaviour
{
    [Header("UI References")]
    public Button playButton;
    public GameObject characterSelectionPanel;
    public Button backButton;
    public Button startFightButton;

    [Header("Player Selection Areas")]
    public Image player1Portrait;
    public Image player2Portrait;
    public TextMeshProUGUI player1NameText;
    public TextMeshProUGUI player2NameText;
    public TextMeshProUGUI player1TypeText; 
    public TextMeshProUGUI player2TypeText; 
    public GameObject player1Frame;
    public GameObject player2Frame;

    [Header("Character Grid")]
    public Transform characterGrid;

    [Header("Fighter Portraits - ASSIGN IN INSPECTOR")]
    public Sprite a12Portrait;
    public Sprite amyPortrait;
    public Sprite devilManPortrait;
    public Sprite kimYunaPortrait;
    public Sprite kwesiPortrait;
    public Sprite machoManPortrait;
    public Sprite roiPortrait;
    public Sprite xManPortrait;

    [Header("Auto Setup")]
    public bool useInspectorSprites = true;
    public bool autoFindFighters = true;
    public bool autoCreatePanel = true;

    [Header("Scene Settings")]
    public string gameSceneName = "Stoneage";

    [Header("Audio")]
    public AudioClip selectSound;
    public AudioClip confirmSound;
    public AudioSource audioSource;

    private List<Fighter> allFighters = new List<Fighter>();
    private List<GameObject> characterButtons = new List<GameObject>();
    private Fighter selectedPlayer1;
    private Fighter selectedPlayer2;
    private bool isSelectingPlayer1 = true;
    private CanvasGroup panelCanvasGroup;
    private bool isPanelOpen = false;
    private Canvas mainCanvas;

    void Start()
    {
        SetupCharacterSelection();
    }

    void SetupCharacterSelection()
    {
        mainCanvas = FindObjectOfType<Canvas>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        if (autoFindFighters)
        {
            FindAllFighters();
        }

        if (autoCreatePanel && characterSelectionPanel == null)
        {
            CreateCharacterSelectionPanel();
        }

        SetupPanel();
        SetupButtons();
        CreateCharacterButtons();
        HideCharacterSelectionPanel(false);
    }

    void FindAllFighters()
    {
        allFighters.Clear();

        allFighters.Add(CreateFighter("A12", a12Portrait, "Cybernetic Warrior", "🏺 Stone Type"));
        allFighters.Add(CreateFighter("Amy", amyPortrait, "Lightning Fighter", "🔥 Fire Type"));
        allFighters.Add(CreateFighter("Devilman", devilManPortrait, "Dark Destroyer", "🔥 Fire Type"));
        allFighters.Add(CreateFighter("KimYuna", kimYunaPortrait, "Ice Queen", "💧 Water Type"));
        allFighters.Add(CreateFighter("Kwesi", kwesiPortrait, "Fire Brawler", "🌿 Grass Type"));
        allFighters.Add(CreateFighter("MachoMan", machoManPortrait, "Power House", "💧 Water Type"));
        allFighters.Add(CreateFighter("Roi", roiPortrait, "Royal Warrior", "🌿 Grass Type"));
        allFighters.Add(CreateFighter("X-Man", xManPortrait, "Mystery Fighter", "🏺 Stone Type"));
    }

    Fighter CreateFighter(string name, Sprite inspectorSprite, string description, string fighterType)
    {
        Fighter fighter = new Fighter();
        fighter.name = name;
        fighter.description = description;
        fighter.fighterType = fighterType;

        if (useInspectorSprites && inspectorSprite != null)
        {
            fighter.portrait = inspectorSprite;
        }
        else
        {
            fighter.portrait = LoadFighterPortrait(name);
        }

        return fighter;
    }

    Sprite LoadFighterPortrait(string fighterName)
    {
        string[] resourcePaths = {
            $"Fighters/{fighterName}/Portrait",
            $"Fighters/{fighterName}",
            $"Portraits/{fighterName}",
            $"{fighterName}/Portrait",
            $"{fighterName}"
        };

        foreach (string path in resourcePaths)
        {
            Sprite sprite = Resources.Load<Sprite>(path);
            if (sprite != null)
            {
                return sprite;
            }
        }

        Debug.LogWarning($"⚠️ Could not find portrait for {fighterName} in Resources folder");
        return null;
    }

    void CreateCharacterSelectionPanel()
    {
        if (mainCanvas == null) return;

        GameObject panel = new GameObject("Character Selection Panel");
        panel.transform.SetParent(mainCanvas.transform, false);
        panel.SetActive(false);

        RectTransform panelRect = panel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.1f, 0.1f);
        panelRect.anchorMax = new Vector2(0.9f, 0.9f);
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Image panelBg = panel.AddComponent<Image>();
        panelBg.color = new Color(0.1f, 0.1f, 0.2f, 0.95f);

        characterSelectionPanel = panel;

        CreateTitle(panel);
        CreatePlayerSelectionAreas(panel);
        CreateCharacterGridArea(panel);
        CreateNavigationButtons(panel);
    }

    void CreateTitle(GameObject parent)
    {
        GameObject title = new GameObject("Title");
        title.transform.SetParent(parent.transform, false);

        RectTransform titleRect = title.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0, 0.9f);
        titleRect.anchorMax = new Vector2(1, 1);
        titleRect.offsetMin = new Vector2(20, 0);
        titleRect.offsetMax = new Vector2(-20, 0);

        TextMeshProUGUI titleText = title.AddComponent<TextMeshProUGUI>();
        titleText.text = "🥊 SELECT YOUR FIGHTERS";
        titleText.fontSize = 32;
        titleText.fontStyle = FontStyles.Bold;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.color = Color.white;
    }

    void CreatePlayerSelectionAreas(GameObject parent)
    {
        GameObject p1Area = CreatePlayerArea(parent, "Player 1",
            new Vector2(0.05f, 0.65f),
            new Vector2(0.45f, 0.9f),
            Color.cyan);

        player1Portrait = p1Area.transform.Find("Portrait").GetComponent<Image>();
        player1NameText = p1Area.transform.Find("Name Background/Name").GetComponent<TextMeshProUGUI>();
        player1TypeText = p1Area.transform.Find("Type Background/Type").GetComponent<TextMeshProUGUI>();
        player1Frame = p1Area;

        GameObject p2Area = CreatePlayerArea(parent, "Player 2",
            new Vector2(0.55f, 0.65f),
            new Vector2(0.95f, 0.9f),
            Color.magenta);

        player2Portrait = p2Area.transform.Find("Portrait").GetComponent<Image>();
        player2NameText = p2Area.transform.Find("Name Background/Name").GetComponent<TextMeshProUGUI>();
        player2TypeText = p2Area.transform.Find("Type Background/Type").GetComponent<TextMeshProUGUI>();
        player2Frame = p2Area;

        CreatePlayerIndicator(parent);
    }

    GameObject CreatePlayerArea(GameObject parent, string playerName, Vector2 anchorMin, Vector2 anchorMax, Color accentColor)
    {
        GameObject area = new GameObject($"{playerName} Area");
        area.transform.SetParent(parent.transform, false);

        RectTransform areaRect = area.AddComponent<RectTransform>();
        areaRect.anchorMin = anchorMin;
        areaRect.anchorMax = anchorMax;
        areaRect.offsetMin = Vector2.zero;
        areaRect.offsetMax = Vector2.zero;

        Image areaBg = area.AddComponent<Image>();
        areaBg.color = new Color(accentColor.r * 0.3f, accentColor.g * 0.3f, accentColor.b * 0.3f, 0.7f);

        GameObject portrait = new GameObject("Portrait");
        portrait.transform.SetParent(area.transform, false);

        RectTransform portraitRect = portrait.AddComponent<RectTransform>();
        portraitRect.anchorMin = new Vector2(0.02f, 0.3f);
        portraitRect.anchorMax = new Vector2(0.98f, 0.98f);
        portraitRect.offsetMin = Vector2.zero;
        portraitRect.offsetMax = Vector2.zero;

        Image portraitImage = portrait.AddComponent<Image>();
        portraitImage.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);

        GameObject labelBackground = new GameObject("Label Background");
        labelBackground.transform.SetParent(area.transform, false);

        RectTransform labelBgRect = labelBackground.AddComponent<RectTransform>();
        labelBgRect.anchorMin = new Vector2(0, 0.85f);
        labelBgRect.anchorMax = new Vector2(1, 1);
        labelBgRect.offsetMin = Vector2.zero;
        labelBgRect.offsetMax = Vector2.zero;

        Image labelBg = labelBackground.AddComponent<Image>();
        labelBg.color = new Color(0, 0, 0, 0.7f);

        GameObject label = new GameObject("Label");
        label.transform.SetParent(labelBackground.transform, false);

        RectTransform labelRect = label.AddComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        TextMeshProUGUI labelText = label.AddComponent<TextMeshProUGUI>();
        labelText.text = playerName;
        labelText.fontSize = 16;
        labelText.fontStyle = FontStyles.Bold;
        labelText.alignment = TextAlignmentOptions.Center;
        labelText.color = accentColor;

        GameObject nameBackground = new GameObject("Name Background");
        nameBackground.transform.SetParent(area.transform, false);

        RectTransform nameBgRect = nameBackground.AddComponent<RectTransform>();
        nameBgRect.anchorMin = new Vector2(0, 0.15f);
        nameBgRect.anchorMax = new Vector2(1, 0.3f);
        nameBgRect.offsetMin = Vector2.zero;
        nameBgRect.offsetMax = Vector2.zero;

        Image nameBg = nameBackground.AddComponent<Image>();
        nameBg.color = new Color(0, 0, 0, 0.7f);

        GameObject name = new GameObject("Name");
        name.transform.SetParent(nameBackground.transform, false);

        RectTransform nameRect = name.AddComponent<RectTransform>();
        nameRect.anchorMin = Vector2.zero;
        nameRect.anchorMax = Vector2.one;
        nameRect.offsetMin = Vector2.zero;
        nameRect.offsetMax = Vector2.zero;

        TextMeshProUGUI nameText = name.AddComponent<TextMeshProUGUI>();
        nameText.text = "Select Fighter";
        nameText.fontSize = 14;
        nameText.fontStyle = FontStyles.Bold;
        nameText.alignment = TextAlignmentOptions.Center;
        nameText.color = Color.white;

        GameObject typeBackground = new GameObject("Type Background");
        typeBackground.transform.SetParent(area.transform, false);

        RectTransform typeBgRect = typeBackground.AddComponent<RectTransform>();
        typeBgRect.anchorMin = new Vector2(0, 0);
        typeBgRect.anchorMax = new Vector2(1, 0.15f);
        typeBgRect.offsetMin = Vector2.zero;
        typeBgRect.offsetMax = Vector2.zero;

        Image typeBg = typeBackground.AddComponent<Image>();
        typeBg.color = new Color(0.2f, 0.2f, 0.3f, 0.8f);

        GameObject type = new GameObject("Type");
        type.transform.SetParent(typeBackground.transform, false);

        RectTransform typeRect = type.AddComponent<RectTransform>();
        typeRect.anchorMin = Vector2.zero;
        typeRect.anchorMax = Vector2.one;
        typeRect.offsetMin = Vector2.zero;
        typeRect.offsetMax = Vector2.zero;

        TextMeshProUGUI typeText = type.AddComponent<TextMeshProUGUI>();
        typeText.text = "Select Type";
        typeText.fontSize = 12;
        typeText.fontStyle = FontStyles.Bold;
        typeText.alignment = TextAlignmentOptions.Center;
        typeText.color = Color.yellow;

        return area;
    }

    void CreatePlayerIndicator(GameObject parent)
    {
        GameObject indicator = new GameObject("Player Indicator");
        indicator.transform.SetParent(parent.transform, false);

        RectTransform indicatorRect = indicator.AddComponent<RectTransform>();
        indicatorRect.anchorMin = new Vector2(0.35f, 0.61f);
        indicatorRect.anchorMax = new Vector2(0.65f, 0.64f);
        indicatorRect.offsetMin = Vector2.zero;
        indicatorRect.offsetMax = Vector2.zero;

        TextMeshProUGUI indicatorText = indicator.AddComponent<TextMeshProUGUI>();
        indicatorText.text = "👈 PLAYER 1 TURN";
        indicatorText.fontSize = 18;
        indicatorText.fontStyle = FontStyles.Bold;
        indicatorText.alignment = TextAlignmentOptions.Center;
        indicatorText.color = Color.yellow;

        indicator.AddComponent<PlayerTurnUpdater>().Setup(indicatorText, this);
    }

    void CreateCharacterGridArea(GameObject parent)
    {
        GameObject gridArea = new GameObject("Character Grid Area");
        gridArea.transform.SetParent(parent.transform, false);

        RectTransform gridRect = gridArea.AddComponent<RectTransform>();
        gridRect.anchorMin = new Vector2(0.05f, 0.25f);
        gridRect.anchorMax = new Vector2(0.95f, 0.6f);
        gridRect.offsetMin = Vector2.zero;
        gridRect.offsetMax = Vector2.zero;

        GridLayoutGroup grid = gridArea.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(140, 180);
        grid.spacing = new Vector2(15, 10);
        grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
        grid.startAxis = GridLayoutGroup.Axis.Horizontal;
        grid.childAlignment = TextAnchor.MiddleCenter;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 4;

        characterGrid = gridArea.transform;
    }

    void CreateNavigationButtons(GameObject parent)
    {
        GameObject backBtn = new GameObject("Back Button");
        backBtn.transform.SetParent(parent.transform, false);

        RectTransform backRect = backBtn.AddComponent<RectTransform>();
        backRect.anchorMin = new Vector2(0.1f, 0.02f);
        backRect.anchorMax = new Vector2(0.3f, 0.1f);
        backRect.offsetMin = Vector2.zero;
        backRect.offsetMax = Vector2.zero;

        Image backBg = backBtn.AddComponent<Image>();
        backBg.color = new Color(0.8f, 0.3f, 0.3f, 1f);

        backButton = backBtn.AddComponent<Button>();
        backButton.targetGraphic = backBg;

        GameObject backText = new GameObject("Text");
        backText.transform.SetParent(backBtn.transform, false);
        RectTransform backTextRect = backText.AddComponent<RectTransform>();
        backTextRect.anchorMin = Vector2.zero;
        backTextRect.anchorMax = Vector2.one;
        backTextRect.offsetMin = Vector2.zero;
        backTextRect.offsetMax = Vector2.zero;

        TextMeshProUGUI backTextComp = backText.AddComponent<TextMeshProUGUI>();
        backTextComp.text = "⬅️ BACK";
        backTextComp.fontSize = 16;
        backTextComp.fontStyle = FontStyles.Bold;
        backTextComp.alignment = TextAlignmentOptions.Center;
        backTextComp.color = Color.white;

        GameObject startBtn = new GameObject("Start Fight Button");
        startBtn.transform.SetParent(parent.transform, false);

        RectTransform startRect = startBtn.AddComponent<RectTransform>();
        startRect.anchorMin = new Vector2(0.7f, 0.02f);
        startRect.anchorMax = new Vector2(0.9f, 0.1f);
        startRect.offsetMin = Vector2.zero;
        startRect.offsetMax = Vector2.zero;

        Image startBg = startBtn.AddComponent<Image>();
        startBg.color = new Color(0.3f, 0.8f, 0.3f, 1f);

        startFightButton = startBtn.AddComponent<Button>();
        startFightButton.targetGraphic = startBg;

        GameObject startText = new GameObject("Text");
        startText.transform.SetParent(startBtn.transform, false);
        RectTransform startTextRect = startText.AddComponent<RectTransform>();
        startTextRect.anchorMin = Vector2.zero;
        startTextRect.anchorMax = Vector2.one;
        startTextRect.offsetMin = Vector2.zero;
        startTextRect.offsetMax = Vector2.zero;

        TextMeshProUGUI startTextComp = startText.AddComponent<TextMeshProUGUI>();
        startTextComp.text = "START FIGHT! ⚔️";
        startTextComp.fontSize = 14;
        startTextComp.fontStyle = FontStyles.Bold;
        startTextComp.alignment = TextAlignmentOptions.Center;
        startTextComp.color = Color.white;
    }

    void CreateCharacterButtons()
    {
        if (characterGrid == null) return;

        foreach (Fighter fighter in allFighters)
        {
            GameObject button = CreateCharacterButton(fighter);
            characterButtons.Add(button);
        }
    }

    GameObject CreateCharacterButton(Fighter fighter)
    {
        GameObject button = new GameObject($"Fighter_{fighter.name}");
        button.transform.SetParent(characterGrid, false);

        Image buttonBg = button.AddComponent<Image>();
        buttonBg.color = new Color(0.3f, 0.3f, 0.4f, 0.9f);

        Button buttonComp = button.AddComponent<Button>();
        buttonComp.targetGraphic = buttonBg;
        buttonComp.onClick.AddListener(() => SelectFighter(fighter));

        GameObject portrait = new GameObject("Portrait");
        portrait.transform.SetParent(button.transform, false);

        RectTransform portraitRect = portrait.AddComponent<RectTransform>();
        portraitRect.anchorMin = new Vector2(0.1f, 0.45f);
        portraitRect.anchorMax = new Vector2(0.9f, 0.9f);
        portraitRect.offsetMin = Vector2.zero;
        portraitRect.offsetMax = Vector2.zero;

        Image portraitImage = portrait.AddComponent<Image>();
        if (fighter.portrait != null)
        {
            portraitImage.sprite = fighter.portrait;
            portraitImage.color = Color.white;
        }
        else
        {
            portraitImage.color = new Color(0.6f, 0.6f, 0.7f, 1f);
        }

        GameObject name = new GameObject("Name");
        name.transform.SetParent(button.transform, false);

        RectTransform nameRect = name.AddComponent<RectTransform>();
        nameRect.anchorMin = new Vector2(0, 0.3f);
        nameRect.anchorMax = new Vector2(1, 0.45f);
        nameRect.offsetMin = Vector2.zero;
        nameRect.offsetMax = Vector2.zero;

        TextMeshProUGUI nameText = name.AddComponent<TextMeshProUGUI>();
        nameText.text = fighter.name;
        nameText.fontSize = 14;
        nameText.fontStyle = FontStyles.Bold;
        nameText.alignment = TextAlignmentOptions.Center;
        nameText.color = Color.white;

        GameObject type = new GameObject("Type");
        type.transform.SetParent(button.transform, false);

        RectTransform typeRect = type.AddComponent<RectTransform>();
        typeRect.anchorMin = new Vector2(0, 0.15f);
        typeRect.anchorMax = new Vector2(1, 0.3f);
        typeRect.offsetMin = Vector2.zero;
        typeRect.offsetMax = Vector2.zero;

        TextMeshProUGUI typeText = type.AddComponent<TextMeshProUGUI>();
        typeText.text = fighter.fighterType;
        typeText.fontSize = 11;
        typeText.fontStyle = FontStyles.Bold;
        typeText.alignment = TextAlignmentOptions.Center;

        if (fighter.fighterType.Contains("Stone"))
            typeText.color = Color.gray;
        else if (fighter.fighterType.Contains("Fire"))
            typeText.color = Color.red;
        else if (fighter.fighterType.Contains("Grass"))
            typeText.color = Color.green;
        else if (fighter.fighterType.Contains("Water"))
            typeText.color = Color.cyan;

        GameObject desc = new GameObject("Description");
        desc.transform.SetParent(button.transform, false);

        RectTransform descRect = desc.AddComponent<RectTransform>();
        descRect.anchorMin = new Vector2(0, 0);
        descRect.anchorMax = new Vector2(1, 0.15f);
        descRect.offsetMin = Vector2.zero;
        descRect.offsetMax = Vector2.zero;

        TextMeshProUGUI descText = desc.AddComponent<TextMeshProUGUI>();
        descText.text = fighter.description;
        descText.fontSize = 9;
        descText.alignment = TextAlignmentOptions.Center;
        descText.color = new Color(0.8f, 0.8f, 0.8f, 1f);

        return button;
    }

    void SetupPanel()
    {
        if (characterSelectionPanel == null) return;

        panelCanvasGroup = characterSelectionPanel.GetComponent<CanvasGroup>();
        if (panelCanvasGroup == null)
        {
            panelCanvasGroup = characterSelectionPanel.AddComponent<CanvasGroup>();
        }
    }

    void SetupButtons()
    {
        if (playButton == null)
        {
            GameObject playObj = GameObject.Find("Play");
            if (playObj != null)
            {
                playButton = playObj.GetComponent<Button>();
            }
        }

        if (playButton != null)
        {
            playButton.onClick.RemoveAllListeners();
            playButton.onClick.AddListener(ShowCharacterSelectionPanel);
        }

        if (backButton != null)
        {
            backButton.onClick.AddListener(() => HideCharacterSelectionPanel());
        }

        if (startFightButton != null)
        {
            startFightButton.onClick.AddListener(StartFight);
        }
    }

    public void ShowCharacterSelectionPanel()
    {
        if (isPanelOpen) return;

        isPanelOpen = true;
        characterSelectionPanel.SetActive(true);

        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.alpha = 1f;
            panelCanvasGroup.interactable = true;
            panelCanvasGroup.blocksRaycasts = true;
        }

        UpdateDisplay();
    }

    public void HideCharacterSelectionPanel(bool animate = true)
    {
        if (!isPanelOpen) return;

        isPanelOpen = false;

        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.alpha = 0f;
            panelCanvasGroup.interactable = false;
            panelCanvasGroup.blocksRaycasts = false;
        }

        characterSelectionPanel.SetActive(false);
    }

    public void SelectFighter(Fighter fighter)
    {
        PlaySound(selectSound);

        if (isSelectingPlayer1)
        {
            selectedPlayer1 = fighter;
            isSelectingPlayer1 = false;
        }
        else
        {
            selectedPlayer2 = fighter;
            isSelectingPlayer1 = true;
        }

        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        UpdatePlayerDisplay();
        UpdateButtonColors();
        UpdateStartButton();
    }

    void UpdatePlayerDisplay()
    {
        if (selectedPlayer1 != null)
        {
            player1Portrait.sprite = selectedPlayer1.portrait;
            player1Portrait.color = Color.white;
            player1NameText.text = selectedPlayer1.name;
            player1TypeText.text = selectedPlayer1.fighterType;

            if (selectedPlayer1.fighterType.Contains("Stone"))
                player1TypeText.color = Color.gray;
            else if (selectedPlayer1.fighterType.Contains("Fire"))
                player1TypeText.color = Color.red;
            else if (selectedPlayer1.fighterType.Contains("Grass"))
                player1TypeText.color = Color.green;
            else if (selectedPlayer1.fighterType.Contains("Water"))
                player1TypeText.color = Color.cyan;
        }
        else
        {
            player1Portrait.sprite = null;
            player1Portrait.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
            player1NameText.text = "Select Fighter";
            player1TypeText.text = "Select Type";
            player1TypeText.color = Color.yellow;
        }

        if (selectedPlayer2 != null)
        {
            player2Portrait.sprite = selectedPlayer2.portrait;
            player2Portrait.color = Color.white;
            player2NameText.text = selectedPlayer2.name;
            player2TypeText.text = selectedPlayer2.fighterType;

            if (selectedPlayer2.fighterType.Contains("Stone"))
                player2TypeText.color = Color.gray;
            else if (selectedPlayer2.fighterType.Contains("Fire"))
                player2TypeText.color = Color.red;
            else if (selectedPlayer2.fighterType.Contains("Grass"))
                player2TypeText.color = Color.green;
            else if (selectedPlayer2.fighterType.Contains("Water"))
                player2TypeText.color = Color.cyan;
        }
        else
        {
            player2Portrait.sprite = null;
            player2Portrait.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
            player2NameText.text = "Select Fighter";
            player2TypeText.text = "Select Type";
            player2TypeText.color = Color.yellow;
        }

        if (player1Frame != null)
        {
            player1Frame.GetComponent<Image>().color = isSelectingPlayer1 ?
                new Color(0, 1, 1, 0.8f) : new Color(0, 0.5f, 0.5f, 0.5f);
        }

        if (player2Frame != null)
        {
            player2Frame.GetComponent<Image>().color = !isSelectingPlayer1 ?
                new Color(1, 0, 1, 0.8f) : new Color(0.5f, 0, 0.5f, 0.5f);
        }
    }

    void UpdateButtonColors()
    {
        for (int i = 0; i < characterButtons.Count; i++)
        {
            Image buttonBg = characterButtons[i].GetComponent<Image>();
            Fighter fighter = allFighters[i];

            if (fighter == selectedPlayer1 || fighter == selectedPlayer2)
            {
                buttonBg.color = new Color(1f, 0.8f, 0.3f, 1f);
            }
            else
            {
                buttonBg.color = new Color(0.3f, 0.3f, 0.4f, 0.9f);
            }
        }
    }

    void UpdateStartButton()
    {
        bool canStart = selectedPlayer1 != null && selectedPlayer2 != null;
        startFightButton.interactable = canStart;

        Image startBg = startFightButton.GetComponent<Image>();
        startBg.color = canStart ? new Color(0.3f, 0.8f, 0.3f, 1f) : new Color(0.5f, 0.5f, 0.5f, 0.8f);
    }

    public void StartFight()
    {
        if (selectedPlayer1 == null || selectedPlayer2 == null) return;

        PlaySound(confirmSound);

        PlayerPrefs.SetString("SelectedPlayer1", selectedPlayer1.name);
        PlayerPrefs.SetString("SelectedPlayer2", selectedPlayer2.name);
        PlayerPrefs.Save();

        SceneManager.LoadScene("Stage Selection");
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public bool IsSelectingPlayer1()
    {
        return isSelectingPlayer1;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && isPanelOpen)
        {
            HideCharacterSelectionPanel();
        }
    }
}

public class PlayerTurnUpdater : MonoBehaviour
{
    private TextMeshProUGUI indicatorText;
    private CharacterSelectionPanel controller;

    public void Setup(TextMeshProUGUI text, CharacterSelectionPanel ctrl)
    {
        indicatorText = text;
        controller = ctrl;
    }

    void Update()
    {
        if (indicatorText != null && controller != null)
        {
            if (controller.IsSelectingPlayer1())
            {
                indicatorText.text = "👈 PLAYER 1 TURN";
                indicatorText.color = Color.cyan;
            }
            else
            {
                indicatorText.text = "PLAYER 2 TURN 👉";
                indicatorText.color = Color.magenta;
            }
        }
    }
}
