using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// UI Manager for Ebru Art Game
/// Handles all UI interactions
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("References")]
    public EbruGameManager gameManager;
    public PaintManager paintManager;
    public PaperTransfer paperTransfer;
    
    [Header("Bath Preparation UI")]
    public Slider bathDepthSlider;
    public Slider kitreRatioSlider;
    public TMP_Text depthValueText;
    public TMP_Text kitreValueText;
    public Button startPaintingButton;
    
    [Header("Painting UI")]
    public Slider brushSizeSlider;
    public Slider paintAmountSlider;
    public TMP_Text brushSizeValueText;
    public TMP_Text paintAmountValueText;
    public TMP_Text currentColorText;
    public Image colorPreviewImage;
    public Button traditionalColorsButton;
    public Button modernColorsButton;
    public Button previousColorButton;
    public Button nextColorButton;
    public Button createPatternButton;
    public Button transferButton;
    
    [Header("Brush Mode UI")]
    public Button dripModeButton;
    public Button dragModeButton;
    public Button swirlModeButton;
    public Button dropperModeButton;
    private Button[] brushModeButtons;
    
    [Header("Pattern UI")]
    public GameObject patternSelectionPanel;
    public Button battalPatternButton;
    public Button gelgitPatternButton;
    public Button taramaPatternButton;
    public Button serpmeliPatternButton;
    public Button cancelPatternButton;
    
    [Header("Transfer UI")]
    public Slider contactTimeSlider;
    public Slider pressureSlider;
    public TMP_Text contactTimeValueText;
    public TMP_Text pressureValueText;
    public Toggle autoLiftToggle;
    public Button startTransferButton;
    public ProgressBar transferProgressBar;
    
    [Header("Drying UI")]
    public ProgressBar dryingProgressBar;
    public Button saveArtworkButton;
    public Button restartButton;
    
    [Header("Complete UI")]
    public Image artworkDisplayImage;
    public Button newArtworkButton;
    public Button exitButton;
    
    [Header("Messages")]
    public GameObject messagePanel;
    public TMP_Text messageText;
    public Button messageOkButton;
    
    private bool showPatternPanel = false;
    
    private void Awake()
    {
        // Find references if not set
        if (gameManager == null) gameManager = FindObjectOfType<EbruGameManager>();
        if (paintManager == null) paintManager = FindObjectOfType<PaintManager>();
        if (paperTransfer == null) paperTransfer = FindObjectOfType<PaperTransfer>();
        
        // Setup brush mode buttons
        brushModeButtons = new Button[] {
            dripModeButton,
            dragModeButton,
            swirlModeButton,
            dropperModeButton
        };
    }
    
    private void Start()
    {
        // Initialize UI
        InitializeUI();
        
        // Setup event listeners
        SetupEventListeners();
    }
    
    private void Update()
    {
        // Update UI based on game state
        UpdateUI();
    }
    
    private void InitializeUI()
    {
        // Bath preparation defaults
        if (bathDepthSlider != null) bathDepthSlider.value = gameManager != null ? gameManager.waterDepth : 0.7f;
        if (kitreRatioSlider != null) kitreRatioSlider.value = gameManager != null ? gameManager.kitreRatio : 0.5f;
        
        // Painting defaults
        if (brushSizeSlider != null) brushSizeSlider.value = paintManager != null ? paintManager.brushSize : 0.5f;
        if (paintAmountSlider != null) paintAmountSlider.value = paintManager != null ? paintManager.paintAmount : 1.0f;
        
        // Transfer defaults
        if (contactTimeSlider != null) contactTimeSlider.value = paperTransfer != null ? paperTransfer.contactTime : 1.0f;
        if (pressureSlider != null) pressureSlider.value = paperTransfer != null ? paperTransfer.pressureMultiplier : 1.0f;
        
        UpdateColorDisplay();
        UpdateBrushModeButtons();
        
        // Hide panels initially
        if (patternSelectionPanel != null) patternSelectionPanel.SetActive(false);
        if (messagePanel != null) messagePanel.SetActive(false);
    }
    
    private void SetupEventListeners()
    {
        // Bath preparation
        if (bathDepthSlider != null)
            bathDepthSlider.onValueChanged.AddListener(OnBathDepthChanged);
        if (kitreRatioSlider != null)
            kitreRatioSlider.onValueChanged.AddListener(OnKitreRatioChanged);
        if (startPaintingButton != null)
            startPaintingButton.onClick.AddListener(OnStartPaintingClicked);
        
        // Painting
        if (brushSizeSlider != null)
            brushSizeSlider.onValueChanged.AddListener(OnBrushSizeChanged);
        if (paintAmountSlider != null)
            paintAmountSlider.onValueChanged.AddListener(OnPaintAmountChanged);
        if (traditionalColorsButton != null)
            traditionalColorsButton.onClick.AddListener(OnTraditionalColorsClicked);
        if (modernColorsButton != null)
            modernColorsButton.onClick.AddListener(OnModernColorsClicked);
        if (previousColorButton != null)
            previousColorButton.onClick.AddListener(OnPreviousColorClicked);
        if (nextColorButton != null)
            nextColorButton.onClick.AddListener(OnNextColorClicked);
        if (createPatternButton != null)
            createPatternButton.onClick.AddListener(OnCreatePatternClicked);
        if (transferButton != null)
            transferButton.onClick.AddListener(OnTransferClicked);
        
        // Brush modes
        if (dripModeButton != null)
            dripModeButton.onClick.AddListener(() => OnBrushModeClicked(0));
        if (dragModeButton != null)
            dragModeButton.onClick.AddListener(() => OnBrushModeClicked(1));
        if (swirlModeButton != null)
            swirlModeButton.onClick.AddListener(() => OnBrushModeClicked(2));
        if (dropperModeButton != null)
            dropperModeButton.onClick.AddListener(() => OnBrushModeClicked(3));
        
        // Patterns
        if (battalPatternButton != null)
            battalPatternButton.onClick.AddListener(() => OnPatternSelected(0));
        if (gelgitPatternButton != null)
            gelgitPatternButton.onClick.AddListener(() => OnPatternSelected(1));
        if (taramaPatternButton != null)
            taramaPatternButton.onClick.AddListener(() => OnPatternSelected(2));
        if (serpmeliPatternButton != null)
            serpmeliPatternButton.onClick.AddListener(() => OnPatternSelected(3));
        if (cancelPatternButton != null)
            cancelPatternButton.onClick.AddListener(OnCancelPatternClicked);
        
        // Transfer
        if (contactTimeSlider != null)
            contactTimeSlider.onValueChanged.AddListener(OnContactTimeChanged);
        if (pressureSlider != null)
            pressureSlider.onValueChanged.AddListener(OnPressureChanged);
        if (autoLiftToggle != null)
            autoLiftToggle.onValueChanged.AddListener(OnAutoLiftChanged);
        if (startTransferButton != null)
            startTransferButton.onClick.AddListener(OnStartTransferClicked);
        
        // Drying
        if (saveArtworkButton != null)
            saveArtworkButton.onClick.AddListener(OnSaveArtworkClicked);
        if (restartButton != null)
            restartButton.onClick.AddListener(OnRestartClicked);
        
        // Complete
        if (newArtworkButton != null)
            newArtworkButton.onClick.AddListener(OnNewArtworkClicked);
        if (exitButton != null)
            exitButton.onClick.AddListener(OnExitClicked);
        
        // Message
        if (messageOkButton != null)
            messageOkButton.onClick.AddListener(OnMessageOkClicked);
    }
    
    private void UpdateUI()
    {
        if (gameManager == null) return;
        
        EbruGameManager.GameState state = gameManager.GetCurrentState();
        
        // Update value displays
        if (bathDepthSlider != null && depthValueText != null)
            depthValueText.text = Mathf.Round(bathDepthSlider.value * 100).ToString() + "%";
        if (kitreRatioSlider != null && kitreValueText != null)
            kitreValueText.text = Mathf.Round(kitreRatioSlider.value * 100).ToString() + "%";
        
        if (brushSizeSlider != null && brushSizeValueText != null)
            brushSizeValueText.text = brushSizeSlider.value.ToString("F2");
        if (paintAmountSlider != null && paintAmountValueText != null)
            paintAmountValueText.text = paintAmountSlider.value.ToString("F2");
        
        if (contactTimeSlider != null && contactTimeValueText != null)
            contactTimeValueText.text = contactTimeSlider.value.ToString("F1") + "s";
        if (pressureSlider != null && pressureValueText != null)
            pressureValueText.text = pressureSlider.value.ToString("F1");
        
        // Update transfer progress
        if (paperTransfer != null && transferProgressBar != null)
        {
            transferProgressBar.value = paperTransfer.GetProgress();
        }
        
        // Update drying progress
        if (paperTransfer != null && dryingProgressBar != null)
        {
            dryingProgressBar.value = paperTransfer.GetProgress();
        }
        
        // Update artwork display
        if (paperTransfer != null && artworkDisplayImage != null)
        {
            Texture2D pattern = paperTransfer.GetCapturedPattern();
            if (pattern != null)
            {
                artworkDisplayImage.sprite = Sprite.Create(
                    pattern,
                    new Rect(0, 0, pattern.width, pattern.height),
                    Vector2.one * 0.5f
                );
            }
        }
    }
    
    private void UpdateColorDisplay()
    {
        if (paintManager == null) return;
        
        PaintManager.PaintColor currentColor = paintManager.GetCurrentColor();
        
        if (currentColorText != null)
            currentColorText.text = currentColor.name;
        
        if (colorPreviewImage != null)
            colorPreviewImage.color = currentColor.color;
    }
    
    private void UpdateBrushModeButtons()
    {
        if (paintManager == null) return;
        
        int currentMode = (int)paintManager.brushMode;
        
        for (int i = 0; i < brushModeButtons.Length; i++)
        {
            if (brushModeButtons[i] != null)
            {
                // Highlight active button
                ColorBlock colors = brushModeButtons[i].colors;
                colors.normalColor = (i == currentMode) ? Color.white : new Color(0.7f, 0.7f, 0.7f);
                brushModeButtons[i].colors = colors;
            }
        }
    }
    
    // Event handlers
    
    private void OnBathDepthChanged(float value)
    {
        if (gameManager != null)
            gameManager.SetBathDepth(value);
    }
    
    private void OnKitreRatioChanged(float value)
    {
        if (gameManager != null)
            gameManager.SetKitreRatio(value);
    }
    
    private void OnStartPaintingClicked()
    {
        if (gameManager != null)
            gameManager.StartPainting();
    }
    
    private void OnBrushSizeChanged(float value)
    {
        if (paintManager != null)
            paintManager.SetBrushSize(value);
    }
    
    private void OnPaintAmountChanged(float value)
    {
        if (paintManager != null)
            paintManager.SetPaintAmount(value);
    }
    
    private void OnTraditionalColorsClicked()
    {
        if (paintManager != null)
        {
            paintManager.ToggleColorSet();
            if (!paintManager.GetUsingTraditionalColors())
                paintManager.ToggleColorSet(); // Force traditional
            UpdateColorDisplay();
        }
    }
    
    private void OnModernColorsClicked()
    {
        if (paintManager != null)
        {
            paintManager.ToggleColorSet();
            if (paintManager.GetUsingTraditionalColors())
                paintManager.ToggleColorSet(); // Force modern
            UpdateColorDisplay();
        }
    }
    
    private void OnPreviousColorClicked()
    {
        if (paintManager != null)
        {
            paintManager.PreviousColor();
            UpdateColorDisplay();
        }
    }
    
    private void OnNextColorClicked()
    {
        if (paintManager != null)
        {
            paintManager.NextColor();
            UpdateColorDisplay();
        }
    }
    
    private void OnCreatePatternClicked()
    {
        showPatternPanel = true;
        if (patternSelectionPanel != null)
            patternSelectionPanel.SetActive(true);
    }
    
    private void OnPatternSelected(int patternIndex)
    {
        showPatternPanel = false;
        if (patternSelectionPanel != null)
            patternSelectionPanel.SetActive(false);
        
        if (gameManager != null)
            gameManager.CreateTraditionalPattern(patternIndex);
    }
    
    private void OnCancelPatternClicked()
    {
        showPatternPanel = false;
        if (patternSelectionPanel != null)
            patternSelectionPanel.SetActive(false);
    }
    
    private void OnBrushModeClicked(int modeIndex)
    {
        if (paintManager != null)
        {
            paintManager.SetBrushMode(modeIndex);
            UpdateBrushModeButtons();
        }
    }
    
    private void OnTransferClicked()
    {
        if (gameManager != null)
            gameManager.StartPaperTransfer();
    }
    
    private void OnContactTimeChanged(float value)
    {
        if (paperTransfer != null)
            paperTransfer.SetContactTime(value);
    }
    
    private void OnPressureChanged(float value)
    {
        if (paperTransfer != null)
            paperTransfer.SetPressure(value);
    }
    
    private void OnAutoLiftChanged(bool value)
    {
        if (paperTransfer != null)
            paperTransfer.SetAutoLift(value);
    }
    
    private void OnStartTransferClicked()
    {
        if (paperTransfer != null)
            paperTransfer.StartTransfer();
    }
    
    private void OnSaveArtworkClicked()
    {
        if (gameManager != null)
            gameManager.SaveArtwork();
        
        ShowMessage("Başarılı!", "Eseriniz kaydedildi.");
    }
    
    private void OnRestartClicked()
    {
        if (gameManager != null)
            gameManager.RestartGame();
    }
    
    private void OnNewArtworkClicked()
    {
        if (gameManager != null)
            gameManager.ResetScene();
    }
    
    private void OnExitClicked()
    {
        // Exit application
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
    
    private void OnMessageOkClicked()
    {
        if (messagePanel != null)
            messagePanel.SetActive(false);
    }
    
    public void ShowMessage(string title, string message)
    {
        if (messagePanel == null) return;
        
        if (messageText != null)
            messageText.text = title + "\n\n" + message;
        
        messagePanel.SetActive(true);
    }
}

/// <summary>
/// Simple progress bar component
/// </summary>
[System.Serializable]
public class ProgressBar
{
    public Image fillImage;
    
    public float value
    {
        get { return fillImage != null ? fillImage.fillAmount : 0f; }
        set
        {
            if (fillImage != null)
                fillImage.fillAmount = Mathf.Clamp01(value);
        }
    }
}
