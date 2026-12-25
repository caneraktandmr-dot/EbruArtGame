using UnityEngine;

/// <summary>
/// Handles paper transfer in Ebru art
/// When paper touches the water surface, it picks up the paint patterns
/// </summary>
public class PaperTransfer : MonoBehaviour
{
    [Header("Paper Settings")]
    public float paperWidth = 5f;
    public float paperHeight = 5f;
    public float transferSpeed = 2f; // Speed of lowering/lifting paper
    public float absorptionRate = 1.0f; // How quickly paper absorbs paint
    public float paperThickness = 0.05f; // Physical thickness of paper
    
    [Header("Transfer Properties")]
    public float pressureMultiplier = 1.0f; // More pressure = more paint transfer
    public float contactTime = 1.0f; // Time paper stays on surface
    public bool autoLift = true; // Automatically lift paper after contact time
    
    [Header("Visual Settings")]
    public Material paperMaterial;
    public Color paperColor = new Color(0.95f, 0.9f, 0.85f); // Off-white paper
    
    private FluidSolver2D fluidSolver;
    private PaintManager paintManager;
    
    private enum PaperState
    {
        Idle,           // Paper is above, not touching
        Lowering,       // Paper is moving down
        InContact,      // Paper is on water surface
        Lifting,        // Paper is moving up
        Drying          // Paper is lifted and drying
    }
    
    private PaperState currentState = PaperState.Idle;
    private float stateTimer = 0f;
    private Vector3 startPosition;
    private Vector3 targetPosition;
    
    private Texture2D capturedPattern; // The pattern captured on the paper
    private Renderer paperRenderer;
    
    [Header("Drying Settings")]
    public float dryingTime = 3f; // Time for paper to dry
    public float drySpeed = 0.5f; // How quickly colors dry/fade
    
    private void Awake()
    {
        fluidSolver = FindObjectOfType<FluidSolver2D>();
        paintManager = FindObjectOfType<PaintManager>();
        paperRenderer = GetComponent<Renderer>();
        
        if (paperRenderer == null)
        {
            paperRenderer = GetComponentInChildren<Renderer>();
        }
        
        startPosition = transform.position;
        targetPosition = startPosition;
        
        // Create initial paper texture
        UpdatePaperTexture();
    }
    
    private void Start()
    {
        // Adjust paper size based on settings
        Vector3 scale = transform.localScale;
        scale.x = paperWidth;
        scale.y = paperThickness;
        scale.z = paperHeight;
        transform.localScale = scale;
    }
    
    private void Update()
    {
        stateTimer += Time.deltaTime;
        
        switch (currentState)
        {
            case PaperState.Idle:
                break;
            
            case PaperState.Lowering:
                LowerPaper();
                break;
            
            case PaperState.InContact:
                if (autoLift && stateTimer >= contactTime)
                {
                    StartLifting();
                }
                else
                {
                    TransferPaint();
                }
                break;
            
            case PaperState.Lifting:
                LiftPaper();
                break;
            
            case PaperState.Drying:
                DryPaper();
                break;
        }
    }
    
    private void LowerPaper()
    {
        float lowerAmount = transferSpeed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            lowerAmount
        );
        
        // Check if reached target
        if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
        {
            currentState = PaperState.InContact;
            stateTimer = 0f;
            
            // Start capturing pattern
            StartCapturingPattern();
        }
    }
    
    private void StartLifting()
    {
        targetPosition = startPosition;
        currentState = PaperState.Lifting;
        stateTimer = 0f;
    }
    
    private void LiftPaper()
    {
        float liftAmount = transferSpeed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            liftAmount
        );
        
        // Check if reached top
        if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
        {
            currentState = PaperState.Drying;
            stateTimer = 0f;
        }
    }
    
    private void TransferPaint()
    {
        if (fluidSolver == null) return;
        
        // Sample paint from multiple points on the paper
        int sampleCount = 20;
        
        for (int i = 0; i < sampleCount; i++)
        {
            // Random position on paper
            Vector2 localPos = new Vector2(
                Random.Range(-paperWidth * 0.45f, paperWidth * 0.45f),
                Random.Range(-paperHeight * 0.45f, paperHeight * 0.45f)
            );
            
            Vector2 worldPos = transform.position + new Vector3(localPos.x, 0, localPos.y);
            
            // Get density at this position
            float density = fluidSolver.GetDensityAtPosition(new Vector2(worldPos.x, worldPos.z));
            Vector2 velocity = fluidSolver.GetVelocityAtPosition(new Vector2(worldPos.x, worldPos.z));
            
            // Transfer paint to paper
            if (density > 0)
            {
                // Remove paint from fluid (with absorption rate)
                fluidSolver.AddPaint(
                    new Vector2(worldPos.x, worldPos.z),
                    Color.clear,
                    -density * absorptionRate * Time.deltaTime * pressureMultiplier,
                    0.1f
                );
            }
        }
        
        // Update paper texture
        UpdatePaperTexture();
    }
    
    private void StartCapturingPattern()
    {
        // Capture the current fluid state to paper
        if (fluidSolver != null)
        {
            capturedPattern = CaptureFluidToTexture();
        }
    }
    
    private Texture2D CaptureFluidToTexture()
    {
        Texture2D fluidTexture = fluidSolver.GetDisplayTexture();
        if (fluidTexture == null) return null;
        
        // Create a new texture for the paper
        Texture2D paperTexture = new Texture2D(
            fluidTexture.width,
            fluidTexture.height,
            TextureFormat.RGBA32,
            false
        );
        
        // Copy fluid texture
        paperTexture.SetPixels(fluidTexture.GetPixels());
        paperTexture.Apply();
        
        return paperTexture;
    }
    
    private void UpdatePaperTexture()
    {
        if (paperRenderer == null || paperMaterial == null) return;
        
        if (capturedPattern != null)
        {
            // Apply captured pattern to paper material
            paperMaterial.mainTexture = capturedPattern;
            paperRenderer.material = paperMaterial;
        }
        else
        {
            // Create a plain paper texture
            Texture2D plainTexture = new Texture2D(128, 128);
            for (int x = 0; x < plainTexture.width; x++)
            {
                for (int y = 0; y < plainTexture.height; y++)
                {
                    // Add subtle noise for paper texture
                    float noise = Mathf.PerlinNoise(
                        x * 0.1f,
                        y * 0.1f
                    ) * 0.05f;
                    
                    Color baseColor = paperColor;
                    float brightness = 0.95f + noise;
                    plainTexture.SetPixel(x, y, new Color(
                        baseColor.r * brightness,
                        baseColor.g * brightness,
                        baseColor.b * brightness
                    ));
                }
            }
            plainTexture.Apply();
            
            paperMaterial.mainTexture = plainTexture;
            paperRenderer.material = paperMaterial;
        }
    }
    
    private void DryPaper()
    {
        if (stateTimer >= dryingTime)
        {
            // Drying complete
            currentState = PaperState.Idle;
            return;
        }
        
        float dryProgress = stateTimer / dryingTime;
        
        // Apply drying effect to captured pattern
        if (capturedPattern != null)
        {
            Color[] pixels = capturedPattern.GetPixels();
            
            for (int i = 0; i < pixels.Length; i++)
            {
                // Fade colors slightly as they dry
                float fadeFactor = 1 - drySpeed * Time.deltaTime;
                
                // Also desaturate slightly
                float gray = pixels[i].grayscale * 0.1f * drySpeed * Time.deltaTime;
                
                pixels[i] = new Color(
                    pixels[i].r * fadeFactor + gray,
                    pixels[i].g * fadeFactor + gray,
                    pixels[i].b * fadeFactor + gray,
                    pixels[i].a
                );
            }
            
            capturedPattern.SetPixels(pixels);
            capturedPattern.Apply();
            
            UpdatePaperTexture();
        }
    }
    
    /// <summary>
    /// Start lowering paper onto water
    /// </summary>
    public void StartTransfer()
    {
        if (currentState != PaperState.Idle && currentState != PaperState.Drying) return;
        
        // Calculate target position (water surface level)
        if (fluidSolver != null)
        {
            // Water surface is at fluidSolver's Y position
            Vector3 fluidPos = fluidSolver.transform.position;
            targetPosition = new Vector3(
                startPosition.x,
                fluidPos.y + paperThickness * 0.5f, // Slightly above water
                startPosition.z
            );
        }
        else
        {
            targetPosition = startPosition - Vector3.up * 0.1f;
        }
        
        currentState = PaperState.Lowering;
        stateTimer = 0f;
        capturedPattern = null;
    }
    
    /// <summary>
    /// Manually lift paper (before auto-lift)
    /// </summary>
    public void LiftPaperManual()
    {
        if (currentState != PaperState.InContact) return;
        
        StartLifting();
    }
    
    /// <summary>
    /// Reset paper to initial state
    /// </summary>
    public void ResetPaper()
    {
        currentState = PaperState.Idle;
        stateTimer = 0f;
        transform.position = startPosition;
        capturedPattern = null;
        UpdatePaperTexture();
    }
    
    /// <summary>
    /// Get current state of paper
    /// </summary>
    public PaperState GetState()
    {
        return currentState;
    }
    
    /// <summary>
    /// Get progress of current operation (0-1)
    /// </summary>
    public float GetProgress()
    {
        switch (currentState)
        {
            case PaperState.Idle:
            case PaperState.Drying:
                return 0f;
            
            case PaperState.Lowering:
                float lowerDist = Vector3.Distance(startPosition, targetPosition);
                float currentLowerDist = Vector3.Distance(startPosition, transform.position);
                return 1 - (currentLowerDist / lowerDist);
            
            case PaperState.InContact:
                return stateTimer / contactTime;
            
            case PaperState.Lifting:
                float liftDist = Vector3.Distance(targetPosition, startPosition);
                float currentLiftDist = Vector3.Distance(transform.position, startPosition);
                return currentLiftDist / liftDist;
            
            default:
                return 0f;
        }
    }
    
    /// <summary>
    /// Get captured pattern texture
    /// </summary>
    public Texture2D GetCapturedPattern()
    {
        return capturedPattern;
    }
    
    /// <summary>
    /// Set paper size
    /// </summary>
    public void SetPaperSize(float width, float height)
    {
        paperWidth = Mathf.Max(0.1f, width);
        paperHeight = Mathf.Max(0.1f, height);
        
        Vector3 scale = transform.localScale;
        scale.x = paperWidth;
        scale.z = paperHeight;
        transform.localScale = scale;
    }
    
    /// <summary>
    /// Set contact time
    /// </summary>
    public void SetContactTime(float time)
    {
        contactTime = Mathf.Max(0.1f, time);
    }
    
    /// <summary>
    /// Set pressure multiplier
    /// </summary>
    public void SetPressure(float pressure)
    {
        pressureMultiplier = Mathf.Clamp(pressure, 0.1f, 5f);
    }
    
    /// <summary>
    /// Set auto-lift option
    /// </summary>
    public void SetAutoLift(bool enabled)
    {
        autoLift = enabled;
    }
}
