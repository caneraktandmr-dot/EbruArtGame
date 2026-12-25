using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages paint colors and their physical properties for Ebru simulation
/// </summary>
public class PaintManager : MonoBehaviour
{
    [System.Serializable]
    public class PaintColor
    {
        public string name;
        public Color color;
        public float density = 1.2f; // Relative to water
        public float viscosity = 0.0015f; // Higher = thicker paint
        public float surfaceTension = 0.05f; // Surface tension coefficient
        public float diffusionRate = 0.0001f; // How much it spreads
        public float opacity = 1.0f; // Opacity on paper
        public bool isTraditional = true; // Is this a traditional ebru color
        [Range(0f, 0.005f)]
        public float bileRequirement = 0.003f; // Bile requirement for this paint (0.1-0.5% = 0.001-0.005)
    }
    
    [Header("Paint Colors")]
    public List<PaintColor> traditionalColors = new List<PaintColor>();
    public List<PaintColor> modernColors = new List<PaintColor>();
    
    [Header("Current Selection")]
    public int currentColorIndex = 0;
    public bool useTraditionalColors = true;
    
    [Header("Brush Settings")]
    public float brushSize = 0.5f;
    public float paintAmount = 1.0f;
    public BrushMode brushMode = BrushMode.Drip;
    
    public enum BrushMode
    {
        Drip,      // Drop paint at a point
        Drag,      // Drag paint in a line
        Swirl,     // Create swirling patterns
        Dropper    // Drop single drops
    }
    
    [Header("Ebru Parameters")]
    [Tooltip("Kitre ratio. Research: 0.5-2% = 0.005-0.02")]
    [Range(0f, 0.02f)]
    public float kitreRatio = 0.01f; // 0-1, amount of kitre in water
    
    [Tooltip("Bile (oed) ratio. Research: 0.1-0.5% = 0.001-0.005")]
    [Range(0f, 0.005f)]
    public float bileRatio = 0.003f; // 0-1, amount of bile in water
    
    [Tooltip("Water depth in meters. Research: 0.005-0.02 m (0.5-2 cm)")]
    [Range(0.005f, 0.02f)]
    public float waterDepth = 0.01f; // 0-1, depth of water in bath
    
    [Tooltip("Temperature in Celsius. Research: 20-25°C optimal")]
    [Range(20f, 25f)]
    public float temperature = 22f;
    
    private FluidSolver2D fluidSolver;
    private List<PaintDrop> activeDrops = new List<PaintDrop>();
    
    [System.Serializable]
    private class PaintDrop
    {
        public Vector2 position;
        public Color color;
        public float size;
        public float remainingAmount;
        public PaintColor paintType;
    }
    
    private void Awake()
    {
        fluidSolver = FindObjectOfType<FluidSolver2D>();
        
        // Initialize with default traditional colors if empty
        if (traditionalColors.Count == 0)
        {
            InitializeTraditionalColors();
        }
        
        if (modernColors.Count == 0)
        {
            InitializeModernColors();
        }
    }
    
    private void InitializeTraditionalColors()
    {
        // Traditional Ebru colors based on natural pigments
        traditionalColors = new List<PaintColor>
        {
            new PaintColor {
                name = "Kırmızı (Red)",
                color = new Color(0.85f, 0.15f, 0.15f),
                density = 1.15f,
                viscosity = 0.0012f,
                surfaceTension = 0.06f,
                diffusionRate = 0.00012f,
                opacity = 0.95f,
                isTraditional = true,
                bileRequirement = 0.004f // Red needs more bile
            },
            new PaintColor {
                name = "Mavi (Blue)",
                color = new Color(0.15f, 0.35f, 0.85f),
                density = 1.12f,
                viscosity = 0.0010f,
                surfaceTension = 0.05f,
                diffusionRate = 0.00015f,
                opacity = 0.90f,
                isTraditional = true,
                bileRequirement = 0.003f
            },
            new PaintColor {
                name = "Sarı (Yellow)",
                color = new Color(0.95f, 0.85f, 0.15f),
                density = 1.08f,
                viscosity = 0.0009f,
                surfaceTension = 0.045f,
                diffusionRate = 0.00018f,
                opacity = 0.85f,
                isTraditional = true,
                bileRequirement = 0.0025f // Yellow needs less bile
            },
            new PaintColor {
                name = "Yeşil (Green)",
                color = new Color(0.15f, 0.65f, 0.35f),
                density = 1.14f,
                viscosity = 0.0011f,
                surfaceTension = 0.055f,
                diffusionRate = 0.00013f,
                opacity = 0.92f,
                isTraditional = true,
                bileRequirement = 0.0035f
            },
            new PaintColor {
                name = "Siyah (Black)",
                color = new Color(0.10f, 0.10f, 0.10f),
                density = 1.25f,
                viscosity = 0.0018f,
                surfaceTension = 0.07f,
                diffusionRate = 0.00008f,
                opacity = 0.98f,
                isTraditional = true,
                bileRequirement = 0.0045f // Black needs more bile
            },
            new PaintColor {
                name = "Beyaz (White)",
                color = new Color(0.95f, 0.95f, 0.95f),
                density = 1.05f,
                viscosity = 0.0007f,
                surfaceTension = 0.04f,
                diffusionRate = 0.0002f,
                opacity = 0.8f,
                isTraditional = true,
                bileRequirement = 0.002f // White needs less bile
            }
        };
    }
    
    private void InitializeModernColors()
    {
        // Modern synthetic colors
        modernColors = new List<PaintColor>
        {
            new PaintColor {
                name = "Pembe (Pink)",
                color = new Color(0.95f, 0.5f, 0.75f),
                density = 1.1f,
                viscosity = 0.0010f,
                surfaceTension = 0.05f,
                diffusionRate = 0.00014f,
                opacity = 0.88f,
                isTraditional = false
            },
            new PaintColor {
                name = "Mor (Purple)",
                color = new Color(0.65f, 0.15f, 0.85f),
                density = 1.16f,
                viscosity = 0.0013f,
                surfaceTension = 0.06f,
                diffusionRate = 0.00010f,
                opacity = 0.92f,
                isTraditional = false
            },
            new PaintColor {
                name = "Turuncu (Orange)",
                color = new Color(0.95f, 0.55f, 0.15f),
                density = 1.11f,
                viscosity = 0.0009f,
                surfaceTension = 0.045f,
                diffusionRate = 0.00016f,
                opacity = 0.90f,
                isTraditional = false
            },
            new PaintColor {
                name = "Gri (Gray)",
                color = new Color(0.45f, 0.45f, 0.45f),
                density = 1.2f,
                viscosity = 0.0014f,
                surfaceTension = 0.065f,
                diffusionRate = 0.00009f,
                opacity = 0.95f,
                isTraditional = false
            }
        };
    }
    
    private void Update()
    {
        // Update active paint drops
        UpdateActiveDrops();
    }
    
    private void UpdateActiveDrops()
    {
        for (int i = activeDrops.Count - 1; i >= 0; i--)
        {
            PaintDrop drop = activeDrops[i];
            drop.remainingAmount -= Time.deltaTime * 0.5f;
            
            // Add paint to fluid solver
            if (fluidSolver != null && drop.remainingAmount > 0)
            {
                fluidSolver.AddPaint(
                    drop.position,
                    drop.color,
                    drop.remainingAmount * 0.1f,
                    drop.size
                );
            }
            
            if (drop.remainingAmount <= 0)
            {
                activeDrops.RemoveAt(i);
            }
            else
            {
                activeDrops[i] = drop;
            }
        }
    }
    
    /// <summary>
    /// Get current selected paint color
    /// </summary>
    public PaintColor GetCurrentColor()
    {
        if (useTraditionalColors && traditionalColors.Count > 0)
        {
            currentColorIndex = Mathf.Clamp(currentColorIndex, 0, traditionalColors.Count - 1);
            return traditionalColors[currentColorIndex];
        }
        else if (modernColors.Count > 0)
        {
            currentColorIndex = Mathf.Clamp(currentColorIndex, 0, modernColors.Count - 1);
            return modernColors[currentColorIndex];
        }
        
        // Fallback
        return new PaintColor
        {
            name = "Default",
            color = Color.red,
            density = 1.2f,
            viscosity = 0.001f,
            surfaceTension = 0.05f,
            diffusionRate = 0.0001f
        };
    }
    
    /// <summary>
    /// Add paint at a world position
    /// </summary>
    public void AddPaint(Vector2 worldPosition, float pressure = 1.0f)
    {
        if (fluidSolver == null)
        {
            fluidSolver = FindObjectOfType<FluidSolver2D>();
            if (fluidSolver == null) return;
        }
        
        PaintColor paint = GetCurrentColor();
        
        switch (brushMode)
        {
            case BrushMode.Drip:
                // Single drip
                fluidSolver.AddPaint(
                    worldPosition,
                    paint.color,
                    paintAmount * pressure * paint.density,
                    brushSize * 0.5f
                );
                break;
            
            case BrushMode.Drag:
                // Continuous line
                fluidSolver.AddPaint(
                    worldPosition,
                    paint.color,
                    paintAmount * pressure * paint.density * 0.3f,
                    brushSize
                );
                break;
            
            case BrushMode.Swirl:
                // Create swirling pattern
                for (int i = 0; i < 5; i++)
                {
                    float angle = Random.Range(0f, Mathf.PI * 2f);
                    float offset = Random.Range(0.1f, 0.3f) * brushSize;
                    Vector2 offsetPos = worldPosition + new Vector2(
                        Mathf.Cos(angle) * offset,
                        Mathf.Sin(angle) * offset
                    );
                    fluidSolver.AddPaint(
                        offsetPos,
                        paint.color,
                        paintAmount * pressure * paint.density * 0.2f,
                        brushSize * 0.4f
                    );
                }
                break;
            
            case BrushMode.Dropper:
                // Create a paint drop that gradually spreads
                PaintDrop newDrop = new PaintDrop
                {
                    position = worldPosition,
                    color = paint.color,
                    size = brushSize,
                    remainingAmount = paintAmount * pressure * paint.density,
                    paintType = paint
                };
                activeDrops.Add(newDrop);
                break;
        }
    }
    
    /// <summary>
    /// Apply brush force (dragging)
    /// </summary>
    public void ApplyBrushForce(Vector2 worldPosition, Vector2 direction, float pressure = 1.0f)
    {
        if (fluidSolver == null) return;
        
        PaintColor paint = GetCurrentColor();
        
        // Scale force based on paint viscosity
        float forceScale = pressure * paint.viscosity * 10f;
        Vector2 force = direction.normalized * forceScale;
        
        fluidSolver.AddForce(worldPosition, force, brushSize);
    }
    
    /// <summary>
    /// Create a traditional ebru pattern
    /// </summary>
    public void CreatePattern(PatternType pattern, Vector2 center, float size = 5f)
    {
        switch (pattern)
        {
            case PatternType.Battal:
                CreateBattalPattern(center, size);
                break;
            case PatternType.Gelgit:
                CreateGelgitPattern(center, size);
                break;
            case PatternType.Tarama:
                CreateTaramaPattern(center, size);
                break;
            case PatternType.Serpmeli:
                CreateSerpmeliPattern(center, size);
                break;
        }
    }
    
    public enum PatternType
    {
        Battal,     // Classic floral pattern
        Gelgit,     // Tide/wave pattern
        Tarama,     // Combed pattern
        Serpmeli    // Wavy pattern
    }
    
    private void CreateBattalPattern(Vector2 center, float size)
    {
        // Battal is a traditional floral pattern
        int petalCount = 6;
        float petalAngle = 2 * Mathf.PI / petalCount;
        
        PaintColor[] colors = GetTraditionalColorsForPattern();
        
        for (int i = 0; i < petalCount; i++)
        {
            float angle = i * petalAngle;
            Vector2 petalCenter = center + new Vector2(
                Mathf.Cos(angle) * size * 0.5f,
                Mathf.Sin(angle) * size * 0.5f
            );
            
            // Each petal uses a different color
            PaintColor color = colors[i % colors.Length];
            
            // Create petal shape
            for (int j = 0; j < 10; j++)
            {
                float petalAngle2 = angle + (Random.Range(-0.3f, 0.3f));
                float petalRadius = Random.Range(0.2f, 0.6f) * size;
                Vector2 pos = petalCenter + new Vector2(
                    Mathf.Cos(petalAngle2) * petalRadius * Random.Range(0.8f, 1.2f),
                    Mathf.Sin(petalAngle2) * petalRadius * Random.Range(0.8f, 1.2f)
                );
                
                fluidSolver.AddPaint(pos, color.color, paintAmount * 0.5f * color.density, brushSize * 0.8f);
            }
        }
        
        // Center dot
        fluidSolver.AddPaint(center, colors[0].color, paintAmount * 0.8f * colors[0].density, brushSize * 0.5f);
    }
    
    private void CreateGelgitPattern(Vector2 center, float size)
    {
        // Gelgit (Tide) pattern - concentric circles
        PaintColor[] colors = GetTraditionalColorsForPattern();
        
        for (int i = 0; i < 5; i++)
        {
            float radius = (i + 1) * size * 0.2f;
            PaintColor color = colors[i % colors.Length];
            
            // Create circle
            for (int j = 0; j < 20; j++)
            {
                float angle = Random.Range(0f, Mathf.PI * 2f);
                float distance = radius * Random.Range(0.9f, 1.1f);
                Vector2 pos = center + new Vector2(
                    Mathf.Cos(angle) * distance,
                    Mathf.Sin(angle) * distance
                );
                
                fluidSolver.AddPaint(pos, color.color, paintAmount * 0.4f * color.density, brushSize * 0.6f);
            }
        }
    }
    
    private void CreateTaramaPattern(Vector2 center, float size)
    {
        // Tarama (Combed) pattern - parallel lines
        PaintColor[] colors = GetTraditionalColorsForPattern();
        
        float lineSpacing = size * 0.2f;
        float lineWidth = brushSize * 2f;
        
        for (int i = 0; i < 5; i++)
        {
            PaintColor color = colors[i % colors.Length];
            float offset = (i - 2) * lineSpacing;
            
            // Create horizontal line
            for (int j = 0; j < 15; j++)
            {
                Vector2 pos = center + new Vector2(
                    Random.Range(-size * 0.4f, size * 0.4f),
                    offset + Random.Range(-lineWidth * 0.4f, lineWidth * 0.4f)
                );
                
                fluidSolver.AddPaint(pos, color.color, paintAmount * 0.6f * color.density, brushSize * 0.8f);
            }
        }
    }
    
    private void CreateSerpmeliPattern(Vector2 center, float size)
    {
        // Serpmeli (Wavy) pattern
        PaintColor[] colors = GetTraditionalColorsForPattern();
        
        for (int i = 0; i < 4; i++)
        {
            PaintColor color = colors[i % colors.Length];
            float offset = (i - 1.5f) * size * 0.2f;
            
            // Create wavy line
            for (int j = 0; j < 20; j++)
            {
                float t = j / 19f;
                float x = (t - 0.5f) * size * 0.8f;
                float y = offset + Mathf.Sin(t * Mathf.PI * 4f) * size * 0.15f;
                
                Vector2 pos = center + new Vector2(x, y);
                
                fluidSolver.AddPaint(pos, color.color, paintAmount * 0.5f * color.density, brushSize * 0.7f);
            }
        }
    }
    
    private PaintColor[] GetTraditionalColorsForPattern()
    {
        // Select a subset of traditional colors for patterns
        if (traditionalColors.Count >= 4)
        {
            return new PaintColor[] {
                traditionalColors[0],
                traditionalColors[1],
                traditionalColors[2],
                traditionalColors[3]
            };
        }
        return traditionalColors.ToArray();
    }
    
    /// <summary>
    /// Set bath parameters (kitre ratio, bile ratio, water depth, temperature)
    /// </summary>
    public void SetBathParameters(float kitre, float bile, float depth, float temp = 22f)
    {
        kitreRatio = Mathf.Clamp(kitre, 0f, 0.02f);
        bileRatio = Mathf.Clamp(bile, 0f, 0.005f);
        waterDepth = Mathf.Clamp(depth, 0.005f, 0.02f);
        temperature = Mathf.Clamp(temp, 20f, 25f);
        
        if (fluidSolver != null)
        {
            fluidSolver.SetKitreRatio(kitreRatio);
            fluidSolver.SetBileRatio(bileRatio);
            fluidSolver.SetWaterDepth(waterDepth);
            fluidSolver.SetTemperature(temperature);
        }
    }
    
    /// <summary>
    /// Set bile ratio
    /// </summary>
    public void SetBileRatio(float ratio)
    {
        bileRatio = Mathf.Clamp(ratio, 0f, 0.005f);
        if (fluidSolver != null)
        {
            fluidSolver.SetBileRatio(bileRatio);
        }
    }
    
    /// <summary>
    /// Set temperature
    /// </summary>
    public void SetTemperature(float temp)
    {
        temperature = Mathf.Clamp(temp, 20f, 25f);
        if (fluidSolver != null)
        {
            fluidSolver.SetTemperature(temperature);
        }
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
    /// Set brush mode
    /// </summary>
    public void SetBrushMode(int modeIndex)
    {
        brushMode = (BrushMode)Mathf.Clamp(modeIndex, 0, 3);
    }
    
    /// <summary>
    /// Set brush size
    /// </summary>
    public void SetBrushSize(float size)
    {
        brushSize = Mathf.Clamp(size, 0.1f, 5f);
    }
    
    /// <summary>
    /// Set paint amount
    /// </summary>
    public void SetPaintAmount(float amount)
    {
        paintAmount = Mathf.Clamp(amount, 0.1f, 5f);
    }
    
    /// <summary>
    /// Switch between traditional and modern colors
    /// </summary>
    public void ToggleColorSet()
    {
        useTraditionalColors = !useTraditionalColors;
        currentColorIndex = 0;
    }
    
    /// <summary>
    /// Select next color
    /// </summary>
    public void NextColor()
    {
        int maxIndex = useTraditionalColors ? traditionalColors.Count : modernColors.Count;
        currentColorIndex = (currentColorIndex + 1) % maxIndex;
    }
    
    /// <summary>
    /// Select previous color
    /// </summary>
    public void PreviousColor()
    {
        int maxIndex = useTraditionalColors ? traditionalColors.Count : modernColors.Count;
        currentColorIndex = (currentColorIndex - 1 + maxIndex) % maxIndex;
    }
    
    /// <summary>
    /// Get list of traditional colors
    /// </summary>
    public List<PaintColor> GetTraditionalColors()
    {
        return traditionalColors;
    }
    
    /// <summary>
    /// Get list of modern colors
    /// </summary>
    public List<PaintColor> GetModernColors()
    {
        return modernColors;
    }
    
    /// <summary>
    /// Get current color index
    /// </summary>
    public int GetCurrentColorIndex()
    {
        return currentColorIndex;
    }
    
    /// <summary>
    /// Get whether using traditional colors
    /// </summary>
    public bool GetUsingTraditionalColors()
    {
        return useTraditionalColors;
    }
    
    /// <summary>
    /// Set current color by index
    /// </summary>
    public void SetCurrentColorIndex(int index)
    {
        int maxIndex = useTraditionalColors ? traditionalColors.Count : modernColors.Count;
        currentColorIndex = Mathf.Clamp(index, 0, maxIndex - 1);
    }
}
