using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Main game manager for Ebru Art Game
/// Handles game state, scene transitions, and coordination between systems
/// </summary>
public class EbruGameManager : MonoBehaviour
{
    public enum GameState
    {
        BathPreparation,  // Setting up water bath
        Painting,         // Applying paint to water
        PatternCreation,   // Creating patterns
        PaperTransfer,     // Transferring to paper
        Drying,            // Drying the artwork
        Completed          // Artwork complete
    }
    
    [Header("Game Settings")]
    public GameState currentState = GameState.BathPreparation;
    
    [Header("References")]
    public FluidSolver2D fluidSolver;
    public PaintManager paintManager;
    public PaperTransfer paperTransfer;
    public Camera mainCamera;
    
    [Header("Bath Settings")]
    [Tooltip("Water depth in meters. Research: 0.005-0.02 m (0.5-2 cm)")]
    [Range(0.005f, 0.02f)]
    public float waterDepth = 0.01f;
    
    [Tooltip("Kitre ratio. Research: 0.5-2% = 0.005-0.02")]
    [Range(0f, 0.02f)]
    public float kitreRatio = 0.01f;
    
    [Tooltip("Bile (oed) ratio. Research: 0.1-0.5% = 0.001-0.005")]
    [Range(0f, 0.005f)]
    public float bileRatio = 0.003f;
    
    [Tooltip("Temperature in Celsius. Research: 20-25°C optimal")]
    [Range(20f, 25f)]
    public float temperature = 22f;
    
    [Header("UI References")]
    public GameObject bathPreparationUI;
    public GameObject paintingUI;
    public GameObject patternUI;
    public GameObject transferUI;
    public GameObject dryingUI;
    public GameObject completeUI;
    
    private Vector3 cameraPaintingPosition;
    private Vector3 cameraTransferPosition;
    
    private void Awake()
    {
        // Find references if not set
        if (fluidSolver == null) fluidSolver = FindObjectOfType<FluidSolver2D>();
        if (paintManager == null) paintManager = FindObjectOfType<PaintManager>();
        if (paperTransfer == null) paperTransfer = FindObjectOfType<PaperTransfer>();
        if (mainCamera == null) mainCamera = Camera.main;
        
        // Store camera positions
        if (mainCamera != null)
        {
            cameraPaintingPosition = mainCamera.transform.position;
            cameraTransferPosition = mainCamera.transform.position + Vector3.back * 2f + Vector3.up * 1f;
        }
    }
    
    private void Start()
    {
        // Initialize game state
        SetGameState(currentState);
    }
    
    private void Update()
    {
        // Update game state based on conditions
        UpdateGameState();
        
        // Handle input based on state
        HandleInput();
    }
    
    private void UpdateGameState()
    {
        // Check for state transitions
        switch (currentState)
        {
            case GameState.BathPreparation:
                // Check if bath is ready
                if (IsBathReady())
                {
                    // Auto-transition to painting or wait for user
                }
                break;
                
            case GameState.Painting:
                // Check if user wants to proceed to paper transfer
                break;
                
            case GameState.PaperTransfer:
                if (paperTransfer != null && paperTransfer.GetState() == PaperTransfer.PaperState.Drying)
                {
                    SetGameState(GameState.Drying);
                }
                break;
                
            case GameState.Drying:
                if (paperTransfer != null && 
                    paperTransfer.GetState() == PaperTransfer.PaperState.Idle)
                {
                    SetGameState(GameState.Completed);
                }
                break;
        }
    }
    
    private void HandleInput()
    {
        if (currentState != GameState.Painting) return;
        
        // Handle painting input
        if (Input.GetMouseButton(0))
        {
            // Left click - add paint
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            {
                if (paintManager != null)
                {
                    paintManager.AddPaint(
                        new Vector2(hit.point.x, hit.point.z),
                        1.0f
                    );
                }
            }
        }
        
        if (Input.GetMouseButton(1))
        {
            // Right click - drag paint
            if (Input.GetMouseButtonDown(1))
            {
                // Start drag
            }
            else
            {
                Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, 100f))
                {
                    if (paintManager != null)
                    {
                        // Get drag direction from mouse movement
                        Vector2 mouseDelta = new Vector2(
                            Input.GetAxis("Mouse X"),
                            Input.GetAxis("Mouse Y")
                        );
                        
                        paintManager.ApplyBrushForce(
                            new Vector2(hit.point.x, hit.point.z),
                            mouseDelta,
                            1.0f
                        );
                    }
                }
            }
        }
    }
    
    /// <summary>
    /// Set game state
    /// </summary>
    public void SetGameState(GameState newState)
    {
        // Exit current state
        ExitState(currentState);
        
        // Enter new state
        currentState = newState;
        EnterState(currentState);
    }
    
    private void ExitState(GameState state)
    {
        // Clean up when exiting a state
        switch (state)
        {
            case GameState.BathPreparation:
                HideAllUI();
                break;
                
            case GameState.Painting:
                HideAllUI();
                break;
                
            case GameState.PatternCreation:
                HideAllUI();
                break;
                
            case GameState.PaperTransfer:
                HideAllUI();
                break;
                
            case GameState.Drying:
                HideAllUI();
                break;
                
            case GameState.Completed:
                HideAllUI();
                break;
        }
    }
    
    private void EnterState(GameState state)
    {
        switch (state)
        {
            case GameState.BathPreparation:
                if (bathPreparationUI != null) bathPreparationUI.SetActive(true);
                SetCameraForBath();
                break;
                
            case GameState.Painting:
                if (paintingUI != null) paintingUI.SetActive(true);
                SetCameraForPainting();
                break;
                
            case GameState.PatternCreation:
                if (patternUI != null) patternUI.SetActive(true);
                SetCameraForPainting();
                break;
                
            case GameState.PaperTransfer:
                if (transferUI != null) transferUI.SetActive(true);
                SetCameraForTransfer();
                
                // Start paper transfer
                if (paperTransfer != null)
                {
                    paperTransfer.StartTransfer();
                }
                break;
                
            case GameState.Drying:
                if (dryingUI != null) dryingUI.SetActive(true);
                SetCameraForTransfer();
                break;
                
            case GameState.Completed:
                if (completeUI != null) completeUI.SetActive(true);
                SetCameraForPainting();
                break;
        }
    }
    
    private void HideAllUI()
    {
        if (bathPreparationUI != null) bathPreparationUI.SetActive(false);
        if (paintingUI != null) paintingUI.SetActive(false);
        if (patternUI != null) patternUI.SetActive(false);
        if (transferUI != null) transferUI.SetActive(false);
        if (dryingUI != null) dryingUI.SetActive(false);
        if (completeUI != null) completeUI.SetActive(false);
    }
    
    private void SetCameraForBath()
    {
        if (mainCamera == null) return;
        
        // Position camera to view the bath
        mainCamera.transform.position = cameraPaintingPosition + Vector3.up * 2f;
        mainCamera.transform.rotation = Quaternion.Euler(45f, 0f, 0f);
    }
    
    private void SetCameraForPainting()
    {
        if (mainCamera == null) return;
        
        mainCamera.transform.position = cameraPaintingPosition;
        mainCamera.transform.rotation = Quaternion.Euler(30f, 0f, 0f);
    }
    
    private void SetCameraForTransfer()
    {
        if (mainCamera == null) return;
        
        mainCamera.transform.position = cameraTransferPosition;
        mainCamera.transform.LookAt(Vector3.zero);
    }
    
    private bool IsBathReady()
    {
        // Bath is ready if we have valid settings
        return waterDepth > 0.1f && kitreRatio >= 0f;
    }
    
    /// <summary>
    /// Setup water bath with given parameters
    /// </summary>
    public void SetupBath(float depth, float kitre, float bile = 0.003f, float temp = 22f)
    {
        waterDepth = Mathf.Clamp(depth, 0.005f, 0.02f);
        kitreRatio = Mathf.Clamp(kitre, 0f, 0.02f);
        bileRatio = Mathf.Clamp(bile, 0f, 0.005f);
        temperature = Mathf.Clamp(temp, 20f, 25f);
        
        if (paintManager != null)
        {
            paintManager.SetBathParameters(kitreRatio, bileRatio, waterDepth, temperature);
        }
        
        if (fluidSolver != null)
        {
            fluidSolver.SetKitreRatio(kitreRatio);
            fluidSolver.SetBileRatio(bileRatio);
            fluidSolver.SetWaterDepth(waterDepth);
            fluidSolver.SetTemperature(temperature);
        }
    }
    
    /// <summary>
    /// Start painting phase
    /// </summary>
    public void StartPainting()
    {
        SetGameState(GameState.Painting);
    }
    
    /// <summary>
    /// Create a traditional pattern
    /// </summary>
    public void CreateTraditionalPattern(int patternIndex)
    {
        if (paintManager == null) return;
        
        PaintManager.PatternType pattern = (PaintManager.PatternType)patternIndex;
        paintManager.CreatePattern(pattern, Vector3.zero, 5f);
    }
    
    /// <summary>
    /// Start paper transfer
    /// </summary>
    public void StartPaperTransfer()
    {
        SetGameState(GameState.PaperTransfer);
    }
    
    /// <summary>
    /// Reset the scene
    /// </summary>
    public void ResetScene()
    {
        // Reset all systems
        if (fluidSolver != null)
        {
            // Would need a reset method in FluidSolver2D
        }
        
        if (paintManager != null)
        {
            // Reset paint manager
        }
        
        if (paperTransfer != null)
        {
            paperTransfer.ResetPaper();
        }
        
        SetGameState(GameState.BathPreparation);
    }
    
    /// <summary>
    /// Restart the game
    /// </summary>
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    /// <summary>
    /// Save the artwork (would save the captured pattern)
    /// </summary>
    public void SaveArtwork()
    {
        if (paperTransfer != null && paperTransfer.GetCapturedPattern() != null)
        {
            Texture2D pattern = paperTransfer.GetCapturedPattern();
            
            // Save to file
            byte[] bytes = pattern.EncodeToPNG();
            string fileName = System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + "_EbruArt.png";
            string savePath = System.IO.Path.Combine(Application.persistentDataPath, fileName);
            System.IO.File.WriteAllBytes(savePath, bytes);
            
            Debug.Log("Artwork saved to: " + savePath);
        }
    }
    
    /// <summary>
    /// Get current game state
    /// </summary>
    public GameState GetCurrentState()
    {
        return currentState;
    }
    
    /// <summary>
    /// Set bath depth
    /// </summary>
    public void SetBathDepth(float depth)
    {
        waterDepth = Mathf.Clamp(depth, 0.005f, 0.02f);
        SetupBath(waterDepth, kitreRatio, bileRatio, temperature);
    }
    
    /// <summary>
    /// Set kitre ratio
    /// </summary>
    public void SetKitreRatio(float ratio)
    {
        kitreRatio = Mathf.Clamp(ratio, 0f, 0.02f);
        SetupBath(waterDepth, kitreRatio, bileRatio, temperature);
    }
    
    /// <summary>
    /// Set bile ratio
    /// </summary>
    public void SetBileRatio(float ratio)
    {
        bileRatio = Mathf.Clamp(ratio, 0f, 0.005f);
        SetupBath(waterDepth, kitreRatio, bileRatio, temperature);
    }
    
    /// <summary>
    /// Set temperature
    /// </summary>
    public void SetTemperature(float temp)
    {
        temperature = Mathf.Clamp(temp, 20f, 25f);
        SetupBath(waterDepth, kitreRatio, bileRatio, temperature);
    }
    
    /// <summary>
    /// Get current bile ratio
    /// </summary>
    public float GetBileRatio() { return bileRatio; }
    
    /// <summary>
    /// Get current temperature
    /// </summary>
    public float GetTemperature() { return temperature; }
    
    /// <summary>
    /// Proceed to next state
    /// </summary>
    public void NextState()
    {
        switch (currentState)
        {
            case GameState.BathPreparation:
                SetGameState(GameState.Painting);
                break;
            case GameState.Painting:
            case GameState.PatternCreation:
                SetGameState(GameState.PaperTransfer);
                break;
            case GameState.PaperTransfer:
            case GameState.Drying:
                SetGameState(GameState.Completed);
                break;
            case GameState.Completed:
                ResetScene();
                break;
        }
    }
    
    /// <summary>
    /// Go to previous state
    /// </summary>
    public void PreviousState()
    {
        switch (currentState)
        {
            case GameState.BathPreparation:
                break;
            case GameState.Painting:
            case GameState.PatternCreation:
                SetGameState(GameState.BathPreparation);
                break;
            case GameState.PaperTransfer:
                SetGameState(GameState.Painting);
                break;
            case GameState.Drying:
                SetGameState(GameState.PaperTransfer);
                if (paperTransfer != null)
                {
                    paperTransfer.ResetPaper();
                }
                break;
            case GameState.Completed:
                SetGameState(GameState.Drying);
                break;
        }
    }
}
