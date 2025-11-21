using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

[System.Serializable]
public class BattleStage
{
    public string stageName;
    public string sceneFileName;
    public string description;
    public Color themeColor;
    public Sprite stageImage;
}

public class StageSelectionPanel : MonoBehaviour
{
    [Header("Stage Preview Images - ASSIGN IN INSPECTOR")]
    public Sprite lavaStageImage;
    public Sprite stoneageStageImage;
    public Sprite grasslandsStageImage;
    public Sprite beachStageImage;

    [Header("Audio")]
    public AudioClip selectSound;
    public AudioSource audioSource;

    private List<BattleStage> allStages = new List<BattleStage>();
    private Canvas mainCanvas;

    void Start()
    {
        SetupStageSelection();
    }

    void SetupStageSelection()
    {
        mainCanvas = FindObjectOfType<Canvas>();

        if (mainCanvas == null)
        {
            Debug.LogError("❌ No Canvas found in scene!");
            return;
        }

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        CreateStageData();
        CreateCompleteUI();
    }

    void CreateStageData()
    {
        allStages.Clear();

        allStages.Add(new BattleStage
        {
            stageName = "🌋 Lava Arena",
            sceneFileName = "Lava",
            description = "Fight among molten lava flows!",
            themeColor = new Color(1f, 0.3f, 0f, 1f),
            stageImage = lavaStageImage
        });

        allStages.Add(new BattleStage
        {
            stageName = "🏛️ Stone Age",
            sceneFileName = "Stoneage",
            description = "Battle in ancient stone ruins!",
            themeColor = new Color(0.6f, 0.5f, 0.3f, 1f),
            stageImage = stoneageStageImage
        });

        allStages.Add(new BattleStage
        {
            stageName = "🌿 Grasslands",
            sceneFileName = "Grasslands",
            description = "Fight in lush green fields!",
            themeColor = new Color(0.2f, 0.8f, 0.2f, 1f),
            stageImage = grasslandsStageImage
        });

        allStages.Add(new BattleStage
        {
            stageName = "🏖️ Beach Paradise",
            sceneFileName = "Beach",
            description = "Clash on sandy shores!",
            themeColor = new Color(0.2f, 0.6f, 1f, 1f),
            stageImage = beachStageImage
        });
    }

    void CreateCompleteUI()
    {
        GameObject mainPanel = new GameObject("Stage Selection Panel");
        mainPanel.transform.SetParent(mainCanvas.transform, false);

        RectTransform mainRect = mainPanel.AddComponent<RectTransform>();
        mainRect.anchorMin = new Vector2(0.05f, 0.05f);
        mainRect.anchorMax = new Vector2(0.95f, 0.95f);
        mainRect.offsetMin = Vector2.zero;
        mainRect.offsetMax = Vector2.zero;

        Image mainBg = mainPanel.AddComponent<Image>();
        mainBg.color = new Color(0.1f, 0.1f, 0.2f, 0.95f);

        CreateTitle(mainPanel);
        CreateStageButtons(mainPanel);
        CreateBackButton(mainPanel);
    }

    void CreateTitle(GameObject parent)
    {
        GameObject titleBg = new GameObject("Title Background");
        titleBg.transform.SetParent(parent.transform, false);

        RectTransform titleBgRect = titleBg.AddComponent<RectTransform>();
        titleBgRect.anchorMin = new Vector2(0, 0.88f);
        titleBgRect.anchorMax = new Vector2(1, 1f);
        titleBgRect.offsetMin = new Vector2(10, 10);
        titleBgRect.offsetMax = new Vector2(-10, -10);

        Image titleBgImage = titleBg.AddComponent<Image>();
        titleBgImage.color = new Color(0.1f, 0.1f, 0.3f, 0.8f);

        GameObject title = new GameObject("Title Text");
        title.transform.SetParent(titleBg.transform, false);

        RectTransform titleRect = title.AddComponent<RectTransform>();
        titleRect.anchorMin = Vector2.zero;
        titleRect.anchorMax = Vector2.one;
        titleRect.offsetMin = Vector2.zero;
        titleRect.offsetMax = Vector2.zero;

        TextMeshProUGUI titleText = title.AddComponent<TextMeshProUGUI>();
        titleText.text = "🏟️ CHOOSE YOUR BATTLEFIELD";
        titleText.fontSize = 32;
        titleText.fontStyle = FontStyles.Bold;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.color = Color.white;
    }

    void CreateStageButtons(GameObject parent)
    {
        GameObject gridContainer = new GameObject("Stage Grid");
        gridContainer.transform.SetParent(parent.transform, false);

        RectTransform gridRect = gridContainer.AddComponent<RectTransform>();
        gridRect.anchorMin = new Vector2(0.05f, 0.18f);
        gridRect.anchorMax = new Vector2(0.95f, 0.85f);
        gridRect.offsetMin = Vector2.zero;
        gridRect.offsetMax = Vector2.zero;

        GridLayoutGroup grid = gridContainer.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(320, 220);
        grid.spacing = new Vector2(25, 20);
        grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
        grid.startAxis = GridLayoutGroup.Axis.Horizontal;
        grid.childAlignment = TextAnchor.MiddleCenter;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 2;

        foreach (BattleStage stage in allStages)
        {
            CreateSingleStageButton(gridContainer, stage);
        }
    }

    void CreateSingleStageButton(GameObject parent, BattleStage stage)
    {
        GameObject button = new GameObject($"Stage_{stage.sceneFileName}");
        button.transform.SetParent(parent.transform, false);

        Image buttonBg = button.AddComponent<Image>();
        buttonBg.color = new Color(0.2f, 0.2f, 0.3f, 0.9f);

        Button buttonComp = button.AddComponent<Button>();
        buttonComp.targetGraphic = buttonBg;
        buttonComp.onClick.AddListener(() => SelectStage(stage));

        GameObject preview = new GameObject("Preview");
        preview.transform.SetParent(button.transform, false);

        RectTransform previewRect = preview.AddComponent<RectTransform>();
        previewRect.anchorMin = new Vector2(0.05f, 0.35f);
        previewRect.anchorMax = new Vector2(0.95f, 0.9f);
        previewRect.offsetMin = Vector2.zero;
        previewRect.offsetMax = Vector2.zero;

        Image previewImage = preview.AddComponent<Image>();

        if (stage.stageImage != null)
        {
            previewImage.sprite = stage.stageImage;
            previewImage.color = Color.white;
            previewImage.preserveAspect = true; 
        }
        else
        {
            previewImage.color = stage.themeColor;
            Debug.Log($"⚠️ No image assigned for {stage.stageName} - using theme color");
        }

        GameObject nameBackground = new GameObject("Name Background");
        nameBackground.transform.SetParent(button.transform, false);

        RectTransform nameBgRect = nameBackground.AddComponent<RectTransform>();
        nameBgRect.anchorMin = new Vector2(0, 0.18f);
        nameBgRect.anchorMax = new Vector2(1, 0.35f);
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
        nameText.text = stage.stageName;
        nameText.fontSize = 16;
        nameText.fontStyle = FontStyles.Bold;
        nameText.alignment = TextAlignmentOptions.Center;
        nameText.color = Color.white;

        GameObject descBackground = new GameObject("Description Background");
        descBackground.transform.SetParent(button.transform, false);

        RectTransform descBgRect = descBackground.AddComponent<RectTransform>();
        descBgRect.anchorMin = new Vector2(0, 0);
        descBgRect.anchorMax = new Vector2(1, 0.18f);
        descBgRect.offsetMin = Vector2.zero;
        descBgRect.offsetMax = Vector2.zero;

        Image descBg = descBackground.AddComponent<Image>();
        descBg.color = new Color(0, 0, 0, 0.5f);

        GameObject desc = new GameObject("Description");
        desc.transform.SetParent(descBackground.transform, false);

        RectTransform descRect = desc.AddComponent<RectTransform>();
        descRect.anchorMin = Vector2.zero;
        descRect.anchorMax = Vector2.one;
        descRect.offsetMin = Vector2.zero;
        descRect.offsetMax = Vector2.zero;

        TextMeshProUGUI descText = desc.AddComponent<TextMeshProUGUI>();
        descText.text = stage.description;
        descText.fontSize = 10;
        descText.alignment = TextAlignmentOptions.Center;
        descText.color = new Color(0.8f, 0.8f, 0.8f, 1f);
    }

    void CreateBackButton(GameObject parent)
    {
        GameObject backBtn = new GameObject("Back Button");
        backBtn.transform.SetParent(parent.transform, false);

        RectTransform backRect = backBtn.AddComponent<RectTransform>();
        backRect.anchorMin = new Vector2(0.05f, 0.02f);
        backRect.anchorMax = new Vector2(0.25f, 0.15f);
        backRect.offsetMin = Vector2.zero;
        backRect.offsetMax = Vector2.zero;

        Image backBg = backBtn.AddComponent<Image>();
        backBg.color = new Color(0.8f, 0.3f, 0.3f, 1f);

        Button backButton = backBtn.AddComponent<Button>();
        backButton.targetGraphic = backBg;
        backButton.onClick.AddListener(GoBackToCharacterSelection);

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
    }

    public void SelectStage(BattleStage stage)
    {
        PlaySound(selectSound);

        PlayerPrefs.SetString("SelectedStage", stage.sceneFileName);
        PlayerPrefs.Save();

        SceneManager.LoadScene(stage.sceneFileName);
    }

    public void GoBackToCharacterSelection()
    {
        PlaySound(selectSound);
        SceneManager.LoadScene("Main Menu");
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GoBackToCharacterSelection();
        }
    }
}
