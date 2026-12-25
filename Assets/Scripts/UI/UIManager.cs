using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// UI Manager for Ebru Art Game
/// Handles all UI interactions
/// 
/// ==== ARAŞTIRMA RAPORU PARAMETRELERİ ====
/// 
/// UI Controls for:
/// - Kitre Oranı: %0.5-%2 (ağırlıkça)
/// - Öd Oranı: %0.1-%0.5 (ağırlıkça)
/// - Su Derinliği: 0.5-2.0 cm
/// - Sıcaklık: 20-25°C
/// 
/// Desen Ön Ayarları:
/// - Battal: Yüksek viskozite, düşük diffusion
/// - Gelgit: Orta viskozite, orta yüzey gerilimi
/// - Taraklı: Orta-Yüksek viskozite
/// - Çiçek: Düşük-Orta viskozite, çok düşük diffusion
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("=== REFERENSLAR ===")]
    public EbruGameManager gameManager;
    public PaintManager paintManager;
    public PaperTransfer paperTransfer;
    
    [Header("=== BANYO HAZIRLAMA UI ===")]
    public Slider bathDepthSlider;
    public Slider kitreRatioSlider;
    public Slider bileRatioSlider;
    public Slider temperatureSlider;
    public TMP_Text depthValueText;
    public TMP_Text kitreValueText;
    public TMP_Text bileValueText;
    public TMP_Text temperatureValueText;
    public Button startPaintingButton;
    
    [Header("=== PAINTING UI ===")]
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
    
    [Header("=== BRUSH MODE UI ===")]
    public Button dripModeButton;
    public Button dragModeButton;
    public Button swirlModeButton;
    public Button dropperModeButton;
    private Button[] brushModeButtons;
    
    [Header("=== PATTERN UI ===")]
    public GameObject patternSelectionPanel;
    public Button battalPatternButton;
    public Button gelgitPatternButton;
    public Button taramaPatternButton;
    public Button serpmeliPatternButton;
    public Button cancelPatternButton;
    
    [Header("=== PATTERN PRESETS UI ===")]
    public Button battalPresetButton;
    public Button gelgitPresetButton;
    public Button tarakliPresetButton;
    public Button cicekPresetButton;
    public Button resetSettingsButton;
    
    [Header("=== TRANSFER UI ===")]
    public Slider contactTimeSlider;
    public Slider pressureSlider;
    public TMP_Text contactTimeValueText;
    public TMP_Text pressureValueText;
    public Toggle autoLiftToggle;
    public Button startTransferButton;
    public ProgressBar transferProgressBar;
    
    [Header("=== DRYING UI ===")]
    public ProgressBar dryingProgressBar;
    public Button saveArtworkButton;
    public Button restartButton;
    
    [Header("=== COMPLETE UI ===")]
    public Image artworkDisplayImage;
    public Button newArtworkButton;
    public Button exitButton;
    
    [Header("=== MESSAGES ===")]
    public GameObject messagePanel;
    public TMP_Text messageText;
    public Button messageOkButton;
    
    [Header("=== PHYSICS INFO UI ===")]
    public GameObject physicsInfoPanel;
    public TMP_Text viscosityValueText;
    public TMP_Text surfaceTensionValueText;
    public TMP_Text diffusionValueText;
    public Button togglePhysicsInfoButton;
    
    private bool showPatternPanel = false;
    private bool showPhysicsInfo = false;
    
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
        if (bathDepthSlider != null) bathDepthSlider.value = NormalizeWaterDepth(paintManager != null ? paintManager.waterDepth : 0.01f);
        if (kitreRatioSlider != null) kitreRatioSlider.value = paintManager != null ? paintManager.kitreRatio : 0.01f;
        if (bileRatioSlider != null) bileRatioSlider.value = paintManager != null ? paintManager.bileRatio : 0.003f;
        if (temperatureSlider != null) temperatureSlider.value = NormalizeTemperature(paintManager != null ? paintManager.temperature : 22f);
        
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
        if (physicsInfoPanel != null) physicsInfoPanel.SetActive(false);
    }
    
    /// <summary>
    /// Su derinliğini normalize eder (0-1 aralığına çevirir)
    /// </summary>
    private float NormalizeWaterDepth(float depth)
    {
        return Mathf.InverseLerp(0.005f, 0.02f, depth);
    }
    
    /// <summary>
    /// Normalize edilmiş su derinliğini gerçek değere çevirir
    /// </summary>
    private float DenormalizeWaterDepth(float normalized)
    {
        return Mathf.Lerp(0.005f, 0.02f, normalized);
    }
    
    /// <summary>
    /// Sıcaklığı normalize eder (0-1 aralığına çevirir)
    /// </summary>
    private float NormalizeTemperature(float temp)
    {
        return Mathf.InverseLerp(20f, 25f, temp);
    }
    
    /// <summary>
    /// Normalize edilmiş sıcaklığı gerçek değere çevirir
    /// </summary>
    private float DenormalizeTemperature(float normalized)
    {
        return Mathf.Lerp(20f, 25f, normalized);
    }
    
    private void SetupEventListeners()
    {
        // Bath preparation
        if (bathDepthSlider != null)
            bathDepthSlider.onValueChanged.AddListener(OnBathDepthChanged);
        if (kitreRatioSlider != null)
            kitreRatioSlider.onValueChanged.AddListener(OnKitreRatioChanged);
        if (bileRatioSlider != null)
            bileRatioSlider.onValueChanged.AddListener(OnBileRatioChanged);
        if (temperatureSlider != null)
            temperatureSlider.onValueChanged.AddListener(OnTemperatureChanged);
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
        
        // Pattern presets
        if (battalPresetButton != null)
            battalPresetButton.onClick.AddListener(() => OnPresetSelected(PaintManager.PatternType.Battal));
        if (gelgitPresetButton != null)
            gelgitPresetButton.onClick.AddListener(() => OnPresetSelected(PaintManager.PatternType.Gelgit));
        if (tarakliPresetButton != null)
            tarakliPresetButton.onClick.AddListener(() => OnPresetSelected(PaintManager.PatternType.Tarama));
        if (cicekPresetButton != null)
            cicekPresetButton.onClick.AddListener(() => OnPresetSelected(PaintManager.PatternType.Serpmeli));
        if (resetSettingsButton != null)
            resetSettingsButton.onClick.AddListener(OnResetSettingsClicked);
        
        // Physics info toggle
        if (togglePhysicsInfoButton != null)
            togglePhysicsInfoButton.onClick.AddListener(OnTogglePhysicsInfoClicked);
        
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
            depthValueText.text = string.Format("{0:F1} cm", DenormalizeWaterDepth(bathDepthSlider.value) * 100f);
        if (kitreRatioSlider != null && kitreValueText != null)
            kitreValueText.text = string.Format("{0:P1}", kitreRatioSlider.value * 100f / 2f); // Show as % of max (2%)
        if (bileRatioSlider != null && bileValueText != null)
            bileValueText.text = string.Format("{0:P1}", bileRatioSlider.value * 100f / 0.005f); // Show as % of max (0.5%)
        if (temperatureSlider != null && temperatureValueText != null)
            temperatureValueText.text = string.Format("{0:F1}°C", DenormalizeTemperature(temperatureSlider.value));
        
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
        
        // Update physics info
        UpdatePhysicsInfo();
        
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
    
    private void UpdatePhysicsInfo()
    {
        if (!showPhysicsInfo || physicsInfoPanel == null) return;
        
        FluidSolver2D solver = FindObjectOfType<FluidSolver2D>();
        if (solver == null) return;
        
        if (viscosityValueText != null)
            viscosityValueText.text = string.Format("Viskozite: {0:F4} Pa.s ({1:F1} cP)", 
                solver.GetComputedViscosity(), solver.GetComputedViscosity() * 1000f);
        
        if (surfaceTensionValueText != null)
            surfaceTensionValueText.text = string.Format("Yüzey Gerilimi: {0:F4} N/m", solver.GetComputedSurfaceTension());
        
        if (diffusionValueText != null)
            diffusionValueText.text = string.Format("Diffüzyon: {0:F6} m²/s", solver.GetComputedDiffusionRate());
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
        
        int currentMode = (int)paintManager.GetBrushMode();
        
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
        if (paintManager != null)
            paintManager.SetWaterDepth(DenormalizeWaterDepth(value));
    }
    
    private void OnKitreRatioChanged(float value)
    {
        if (paintManager != null)
            paintManager.SetKitreRatio(value);
    }
    
    private void OnBileRatioChanged(float value)
    {
        if (paintManager != null)
            paintManager.SetBileRatio(value);
    }
    
    private void OnTemperatureChanged(float value)
    {
        if (paintManager != null)
            paintManager.SetTemperature(DenormalizeTemperature(value));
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
    
    /// <summary>
    /// Desen ön ayarını uygular
    /// </summary>
    private void OnPresetSelected(PaintManager.PatternType patternType)
    {
        if (paintManager != null)
        {
            paintManager.ApplyPatternPreset(patternType);
            
            // UI sliderlarını güncelle
            if (kitreRatioSlider != null)
                kitreRatioSlider.value = paintManager.GetKitreRatio();
            if (bileRatioSlider != null)
                bileRatioSlider.value = paintManager.GetBileRatio();
            if (bathDepthSlider != null)
                bathDepthSlider.value = NormalizeWaterDepth(paintManager.GetWaterDepth());
            if (temperatureSlider != null)
                temperatureSlider.value = NormalizeTemperature(paintManager.GetTemperature());
            
            ShowMessage("Ön Ayar Uygulandı", GetPresetDescription(patternType));
        }
    }
    
    /// <summary>
    /// Ön ayar açıklaması döndürür
    /// </summary>
    private string GetPresetDescription(PaintManager.PatternType patternType)
    {
        switch (patternType)
        {
            case PaintManager.PatternType.Battal:
                return "Battal deseni için ayarlar uygulandı:\nYüksek viskozite (5-10 cP)\nDüşük diffusion\nYüzey gerilimi: 0.05 N/m";
            case PaintManager.PatternType.Gelgit:
                return "Gelgit deseni için ayarlar uygulandı:\nOrta viskozite (3-5 cP)\nYüzey gerilimi: 0.04 N/m\nÇizgi kalınlığı: 1-3 mm";
            case PaintManager.PatternType.Tarama:
                return "Taraklı deseni için ayarlar uygulandı:\nOrta-Yüksek viskozite (4-8 cP)\nYüzey gerilimi: 0.04-0.06 N/m\nTarak aralığı: 2-5 mm";
            case PaintManager.PatternType.Serpmeli:
                return "Çiçek deseni için ayarlar uygulandı:\nDüşük-Orta viskozite (1-3 cP)\nÇok düşük diffusion\nHassas kontrol gerektirir";
            default:
                return "Ön ayar uygulandı";
        }
    }
    
    private void OnResetSettingsClicked()
    {
        if (paintManager != null)
        {
            // Varsayılan ayarlara dön
            paintManager.SetBathParameters(0.01f, 0.003f, 0.01f, 22f);
            
            // UI sliderlarını güncelle
            if (kitreRatioSlider != null)
                kitreRatioSlider.value = 0.01f;
            if (bileRatioSlider != null)
                bileRatioSlider.value = 0.003f;
            if (bathDepthSlider != null)
                bathDepthSlider.value = NormalizeWaterDepth(0.01f);
            if (temperatureSlider != null)
                temperatureSlider.value = NormalizeTemperature(22f);
            
            ShowMessage("Ayarlar Sıfırlandı", "Tüm parametreler varsayılan değerlere sıfırlandı.");
        }
    }
    
    private void OnTogglePhysicsInfoClicked()
    {
        showPhysicsInfo = !showPhysicsInfo;
        if (physicsInfoPanel != null)
            physicsInfoPanel.SetActive(showPhysicsInfo);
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
    
    /// <summary>
    /// Mesaj paneli gösterir
    /// </summary>
    public void ShowMessage(string title, string message)
    {
        if (messagePanel == null) return;
        
        if (messageText != null)
            messageText.text = title + "\n\n" + message;
        
        messagePanel.SetActive(true);
    }
    
    /// <summary>
    /// Bilgi mesajı gösterir (kısa süreliğine)
    /// </summary>
    public void ShowInfoMessage(string message, float duration = 2f)
    {
        if (messagePanel == null) return;
        
        if (messageText != null)
            messageText.text = message;
        
        messagePanel.SetActive(true);
        
        // Otomatik olarak kapat
        Invoke("HideMessage", duration);
    }
    
    private void HideMessage()
    {
        if (messagePanel != null)
            messagePanel.SetActive(false);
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
