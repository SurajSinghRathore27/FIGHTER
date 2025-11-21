using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OptionsMenuController : MonoBehaviour
{
    [Header("UI References")]
    public Button optionsButton;           
    public GameObject optionsPanel;        
    public Button backButton;              

    [Header("Auto Setup")]
    public bool autoCreatePanel = true;    

    private CanvasGroup optionsPanelCanvasGroup;
    private Canvas mainCanvas;
    private bool isPanelOpen = false;

    
    private Slider masterVolumeSlider;
    private Slider musicVolumeSlider;
    private Slider sfxVolumeSlider;
    private Toggle fullscreenToggle;
    private TMP_Dropdown qualityDropdown;

    void Start()
    {
        SetupOptionsMenu();
    }

    void SetupOptionsMenu()
    {
        
        mainCanvas = FindObjectOfType<Canvas>();
        if (mainCanvas == null)
        {
            Debug.LogError("❌ No Canvas found in scene!");
            return;
        }

        
        AutoFindComponents();

          if (optionsPanel == null && autoCreatePanel)
        {
            CreateOptionsPanel();
        }

        SetupOptionsPanel();

        SetupButtonEvents();

        LoadSettings();
    }

    void AutoFindComponents()
    {
        if (optionsButton == null)
        {
            GameObject optionsObj = GameObject.Find("Options");
            if (optionsObj != null)
            {
                optionsButton = optionsObj.GetComponent<Button>();
            }
        }

        if (optionsPanel == null)
        {
            optionsPanel = GameObject.Find("Options Panel");
        }
    }

    void CreateOptionsPanel()
    {
        if (mainCanvas == null) return;

        GameObject panel = new GameObject("Options Panel");
        panel.transform.SetParent(mainCanvas.transform, false);

        RectTransform panelRect = panel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.anchoredPosition = Vector2.zero;
        panelRect.sizeDelta = new Vector2(500, 600);

        Image panelImage = panel.AddComponent<Image>();
        panelImage.color = new Color(0.1f, 0.1f, 0.1f, 0.9f);


        GameObject contentArea = new GameObject("Content Area");
        contentArea.transform.SetParent(panel.transform, false);

        RectTransform contentRect = contentArea.AddComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0, 0.15f);
        contentRect.anchorMax = new Vector2(1, 0.9f);
        contentRect.offsetMin = new Vector2(20, 10);
        contentRect.offsetMax = new Vector2(-20, -10);

        
        CreateTitle(panel);

        
        CreateVolumeSection(contentArea);
        CreateGraphicsSection(contentArea);
        CreateControlsSection(contentArea);

        
        CreateBackButton(panel);

        
        optionsPanel = panel;
    }

    void CreateTitle(GameObject parent)
    {
        GameObject title = new GameObject("Title");
        title.transform.SetParent(parent.transform, false);

        RectTransform titleRect = title.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0, 0.9f);
        titleRect.anchorMax = new Vector2(1, 1);
        titleRect.offsetMin = new Vector2(20, 0);
        titleRect.offsetMax = new Vector2(-20, -10);

        TextMeshProUGUI titleText = title.AddComponent<TextMeshProUGUI>();
        titleText.text = "⚙️ OPTIONS";
        titleText.fontSize = 28;
        titleText.fontStyle = FontStyles.Bold;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.color = Color.white;
    }

    void CreateVolumeSection(GameObject parent)
    {
        float yPos = 0.8f;

        CreateSectionTitle(parent, "🔊 AUDIO", yPos);
        yPos -= 0.1f;

        masterVolumeSlider = CreateVolumeSlider(parent, "Master Volume", yPos, "MasterVolume", 0.75f);
        yPos -= 0.15f;

        musicVolumeSlider = CreateVolumeSlider(parent, "Music Volume", yPos, "MusicVolume", 0.75f);
        yPos -= 0.15f;

        sfxVolumeSlider = CreateVolumeSlider(parent, "SFX Volume", yPos, "SFXVolume", 0.75f);
    }

    void CreateGraphicsSection(GameObject parent)
    {
        float yPos = 0.35f;

        CreateSectionTitle(parent, "🎨 GRAPHICS", yPos);
        yPos -= 0.1f;

        CreateQualityDropdown(parent, yPos);
        yPos -= 0.15f;

        fullscreenToggle = CreateToggle(parent, "Fullscreen", yPos, "Fullscreen", Screen.fullScreen);
    }

    void CreateControlsSection(GameObject parent)
    {
        float yPos = 0.05f;

        CreateSectionTitle(parent, "🎮 CONTROLS", yPos);
    }

    void CreateSectionTitle(GameObject parent, string text, float yPos)
    {
        GameObject titleObj = new GameObject($"Section_{text}");
        titleObj.transform.SetParent(parent.transform, false);

        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0, yPos - 0.05f);
        titleRect.anchorMax = new Vector2(1, yPos);
        titleRect.offsetMin = new Vector2(10, 0);
        titleRect.offsetMax = new Vector2(-10, 0);

        TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.text = text;
        titleText.fontSize = 20;
        titleText.fontStyle = FontStyles.Bold;
        titleText.alignment = TextAlignmentOptions.Left;
        titleText.color = new Color(0.8f, 0.9f, 1f, 1f);
    }

    Slider CreateVolumeSlider(GameObject parent, string labelText, float yPos, string prefKey, float defaultValue)
    {
        GameObject container = new GameObject($"Slider_{labelText}");
        container.transform.SetParent(parent.transform, false);

        RectTransform containerRect = container.AddComponent<RectTransform>();
        containerRect.anchorMin = new Vector2(0, yPos - 0.12f);
        containerRect.anchorMax = new Vector2(1, yPos);
        containerRect.offsetMin = new Vector2(20, 0);
        containerRect.offsetMax = new Vector2(-20, 0);

        GameObject label = new GameObject("Label");
        label.transform.SetParent(container.transform, false);

        RectTransform labelRect = label.AddComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0, 0.5f);
        labelRect.anchorMax = new Vector2(0.4f, 1);
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        TextMeshProUGUI labelTextComp = label.AddComponent<TextMeshProUGUI>();
        labelTextComp.text = labelText;
        labelTextComp.fontSize = 16;
        labelTextComp.alignment = TextAlignmentOptions.Left;
        labelTextComp.color = Color.white;

        GameObject sliderObj = new GameObject("Slider");
        sliderObj.transform.SetParent(container.transform, false);

        RectTransform sliderRect = sliderObj.AddComponent<RectTransform>();
        sliderRect.anchorMin = new Vector2(0.4f, 0.2f);
        sliderRect.anchorMax = new Vector2(0.9f, 0.8f);
        sliderRect.offsetMin = Vector2.zero;
        sliderRect.offsetMax = Vector2.zero;

        Image sliderBg = sliderObj.AddComponent<Image>();
        sliderBg.color = new Color(0.3f, 0.3f, 0.3f, 1f);

        Slider slider = sliderObj.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = PlayerPrefs.GetFloat(prefKey, defaultValue);

        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(sliderObj.transform, false);

        RectTransform handleRect = handle.AddComponent<RectTransform>();
        handleRect.anchorMin = new Vector2(0, 0);
        handleRect.anchorMax = new Vector2(0, 1);
        handleRect.sizeDelta = new Vector2(20, 0);

        Image handleImage = handle.AddComponent<Image>();
        handleImage.color = new Color(0.8f, 0.8f, 0.8f, 1f);

        slider.targetGraphic = handleImage;
        slider.handleRect = handleRect;

        GameObject valueDisplay = new GameObject("Value");
        valueDisplay.transform.SetParent(container.transform, false);

        RectTransform valueRect = valueDisplay.AddComponent<RectTransform>();
        valueRect.anchorMin = new Vector2(0.9f, 0.5f);
        valueRect.anchorMax = new Vector2(1, 1);
        valueRect.offsetMin = Vector2.zero;
        valueRect.offsetMax = Vector2.zero;

        TextMeshProUGUI valueText = valueDisplay.AddComponent<TextMeshProUGUI>();
        valueText.text = $"{(slider.value * 100):F0}%";
        valueText.fontSize = 14;
        valueText.alignment = TextAlignmentOptions.Center;
        valueText.color = Color.yellow;

        slider.onValueChanged.AddListener((value) => {
            valueText.text = $"{(value * 100):F0}%";
            SetVolumeLevel(prefKey, value);
        });

        return slider;
    }

    void CreateQualityDropdown(GameObject parent, float yPos)
    {
        GameObject container = new GameObject("Quality_Container");
        container.transform.SetParent(parent.transform, false);

        RectTransform containerRect = container.AddComponent<RectTransform>();
        containerRect.anchorMin = new Vector2(0, yPos - 0.12f);
        containerRect.anchorMax = new Vector2(1, yPos);
        containerRect.offsetMin = new Vector2(20, 0);
        containerRect.offsetMax = new Vector2(-20, 0);

        
        GameObject label = new GameObject("Label");
        label.transform.SetParent(container.transform, false);

        RectTransform labelRect = label.AddComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0, 0.5f);
        labelRect.anchorMax = new Vector2(0.4f, 1);
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        TextMeshProUGUI labelText = label.AddComponent<TextMeshProUGUI>();
        labelText.text = "Quality Level";
        labelText.fontSize = 16;
        labelText.alignment = TextAlignmentOptions.Left;
        labelText.color = Color.white;

        
        GameObject dropdownObj = new GameObject("Quality_Dropdown");
        dropdownObj.transform.SetParent(container.transform, false);

        RectTransform dropdownRect = dropdownObj.AddComponent<RectTransform>();
        dropdownRect.anchorMin = new Vector2(0.4f, 0.2f);
        dropdownRect.anchorMax = new Vector2(0.9f, 0.8f);
        dropdownRect.offsetMin = Vector2.zero;
        dropdownRect.offsetMax = Vector2.zero;

        Image dropdownBg = dropdownObj.AddComponent<Image>();
        dropdownBg.color = new Color(0.3f, 0.3f, 0.3f, 1f);

        qualityDropdown = dropdownObj.AddComponent<TMP_Dropdown>();
        qualityDropdown.ClearOptions();

        var qualityOptions = new System.Collections.Generic.List<string>();
        for (int i = 0; i < QualitySettings.names.Length; i++)
        {
            qualityOptions.Add(QualitySettings.names[i]);
        }
        qualityDropdown.AddOptions(qualityOptions);
        qualityDropdown.value = QualitySettings.GetQualityLevel();

        qualityDropdown.onValueChanged.AddListener(SetQuality);
    }

    Toggle CreateToggle(GameObject parent, string labelText, float yPos, string prefKey, bool defaultValue)
    {
        
        GameObject container = new GameObject($"Toggle_{labelText}");
        container.transform.SetParent(parent.transform, false);

        RectTransform containerRect = container.AddComponent<RectTransform>();
        containerRect.anchorMin = new Vector2(0, yPos - 0.12f);
        containerRect.anchorMax = new Vector2(1, yPos);
        containerRect.offsetMin = new Vector2(20, 0);
        containerRect.offsetMax = new Vector2(-20, 0);

        
        GameObject toggleObj = new GameObject("Toggle");
        toggleObj.transform.SetParent(container.transform, false);

        RectTransform toggleRect = toggleObj.AddComponent<RectTransform>();
        toggleRect.anchorMin = new Vector2(0, 0.3f);
        toggleRect.anchorMax = new Vector2(0.05f, 0.7f);
        toggleRect.offsetMin = Vector2.zero;
        toggleRect.offsetMax = Vector2.zero;

        Image toggleBg = toggleObj.AddComponent<Image>();
        toggleBg.color = new Color(0.3f, 0.3f, 0.3f, 1f);

        Toggle toggle = toggleObj.AddComponent<Toggle>();
        toggle.isOn = PlayerPrefs.GetInt(prefKey, defaultValue ? 1 : 0) == 1;

        
        GameObject checkmark = new GameObject("Checkmark");
        checkmark.transform.SetParent(toggleObj.transform, false);

        RectTransform checkRect = checkmark.AddComponent<RectTransform>();
        checkRect.anchorMin = Vector2.zero;
        checkRect.anchorMax = Vector2.one;
        checkRect.offsetMin = Vector2.zero;
        checkRect.offsetMax = Vector2.zero;

        Image checkImage = checkmark.AddComponent<Image>();
        checkImage.color = Color.green;

        toggle.graphic = checkImage;

        
        GameObject label = new GameObject("Label");
        label.transform.SetParent(container.transform, false);

        RectTransform labelRect = label.AddComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0.1f, 0.5f);
        labelRect.anchorMax = new Vector2(0.9f, 1);
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        TextMeshProUGUI labelTextComp = label.AddComponent<TextMeshProUGUI>();
        labelTextComp.text = labelText;
        labelTextComp.fontSize = 16;
        labelTextComp.alignment = TextAlignmentOptions.Left;
        labelTextComp.color = Color.white;

        
        toggle.onValueChanged.AddListener((value) => {
            SetToggleSetting(prefKey, value);
        });

        return toggle;
    }

    void CreateBackButton(GameObject parent)
    {
        GameObject cancelButton = new GameObject("Back");
        cancelButton.transform.SetParent(parent.transform, false);

        RectTransform cancelRect = cancelButton.AddComponent<RectTransform>();
        cancelRect.anchorMin = new Vector2(0.3f, 0.02f);
        cancelRect.anchorMax = new Vector2(0.7f, 0.12f);
        cancelRect.offsetMin = Vector2.zero;
        cancelRect.offsetMax = Vector2.zero;

        Image cancelImage = cancelButton.AddComponent<Image>();
        cancelImage.color = new Color(0.8f, 0.3f, 0.3f, 1f);

        Button cancelButtonComp = cancelButton.AddComponent<Button>();
        cancelButtonComp.targetGraphic = cancelImage;

       
        GameObject cancelText = new GameObject("Text");
        cancelText.transform.SetParent(cancelButton.transform, false);

        RectTransform cancelTextRect = cancelText.AddComponent<RectTransform>();
        cancelTextRect.anchorMin = Vector2.zero;
        cancelTextRect.anchorMax = Vector2.one;
        cancelTextRect.offsetMin = Vector2.zero;
        cancelTextRect.offsetMax = Vector2.zero;

        TextMeshProUGUI cancelTextComp = cancelText.AddComponent<TextMeshProUGUI>();
        cancelTextComp.text = "⬅️ BACK";
        cancelTextComp.fontSize = 18;
        cancelTextComp.fontStyle = FontStyles.Bold;
        cancelTextComp.alignment = TextAlignmentOptions.Center;
        cancelTextComp.color = Color.white;

        backButton = cancelButtonComp;
    }

    
    void SetVolumeLevel(string setting, float value)
    {
        PlayerPrefs.SetFloat(setting, value);

        switch (setting)
        {
            case "MasterVolume":
                AudioListener.volume = value;
                break;
            case "MusicVolume":
                
                break;
            case "SFXVolume":
                
                break;
        }
    }

    void SetQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex);
        PlayerPrefs.SetInt("QualityLevel", qualityIndex);
    }

    void SetToggleSetting(string setting, bool value)
    {
        PlayerPrefs.SetInt(setting, value ? 1 : 0);

        switch (setting)
        {
            case "Fullscreen":
                Screen.fullScreen = value;
                break;
        }
    }

    void LoadSettings()
    {
        
        AudioListener.volume = PlayerPrefs.GetFloat("MasterVolume", 0.75f);
        Screen.fullScreen = PlayerPrefs.GetInt("Fullscreen", Screen.fullScreen ? 1 : 0) == 1;
        QualitySettings.SetQualityLevel(PlayerPrefs.GetInt("QualityLevel", QualitySettings.GetQualityLevel()));
    }

    void SaveSettings()
    {
        PlayerPrefs.Save();
    }

    void SetupOptionsPanel()
    {
        if (optionsPanel == null)
        {
            Debug.LogError("❌ Options Panel still not found after setup!");
            return;
        }

        
        optionsPanelCanvasGroup = optionsPanel.GetComponent<CanvasGroup>();
        if (optionsPanelCanvasGroup == null)
        {
            optionsPanelCanvasGroup = optionsPanel.AddComponent<CanvasGroup>();
        }

        
        HideOptionsPanel(false);
    }

    void SetupButtonEvents()
    {
        if (optionsButton != null)
        {
            optionsButton.onClick.AddListener(ShowOptionsPanel);
        }
        else
        {
            Debug.LogError("❌ Options button not found!");
        }

        if (backButton != null)
        {
            backButton.onClick.AddListener(() => HideOptionsPanel());
        }
    }

    
    public void ShowOptionsPanel()
    {
        if (optionsPanel == null || isPanelOpen) return;

        isPanelOpen = true;
        optionsPanel.SetActive(true);

        if (optionsPanelCanvasGroup != null)
        {
            optionsPanelCanvasGroup.alpha = 1f;
            optionsPanelCanvasGroup.interactable = true;
            optionsPanelCanvasGroup.blocksRaycasts = true;
        }
    }

    public void HideOptionsPanel(bool animate = true)
    {
        if (optionsPanel == null) return;

        isPanelOpen = false;
        SaveSettings();

        if (optionsPanelCanvasGroup != null)
        {
            optionsPanelCanvasGroup.alpha = 0f;
            optionsPanelCanvasGroup.interactable = false;
            optionsPanelCanvasGroup.blocksRaycasts = false;
        }

        optionsPanel.SetActive(false);
    }

    
    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Escape) && isPanelOpen)
        {
            HideOptionsPanel();
        }
    }

    void OnDestroy()
    {
        SaveSettings();

        if (optionsButton != null)
            optionsButton.onClick.RemoveListener(ShowOptionsPanel);
        if (backButton != null)
            backButton.onClick.RemoveListener(() => HideOptionsPanel());
    }
}
