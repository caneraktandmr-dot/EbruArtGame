using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages paint colors and their physical properties for Ebru simulation
/// 
/// ==== ARAŞTIRMA RAPORU PARAMETRELERİ ====
/// 
/// ÖD (Sığır Safrası) Gereksinimleri:
/// - Kırmızı: %0.4 = 0.004
/// - Mavi: %0.3 = 0.003
/// - Sarı: %0.25 = 0.0025
/// - Yeşil: %0.35 = 0.0035
/// - Siyah: %0.45 = 0.0045
/// - Beyaz: %0.2 = 0.002
/// - Pembe: %0.35 = 0.0035
/// - Mor: %0.3 = 0.003
/// - Turuncu: %0.25 = 0.0025
/// - Gri: %0.2 = 0.002
/// 
/// Desen Parametreleri:
/// Battal Ebru: Viskozite: Yüksek (5-10 cP), Diffusion: Düşük (0.001), Surface tension: 0.05 N/m
/// Gelgit Ebru: Viskozite: Orta (3-5 cP), Surface tension: 0.04 N/m, Çizgi kalınlığı: 1-3 mm
/// Taraklı Ebru: Viskozite: Orta-Yüksek (4-8 cP), Surface tension: 0.04-0.06 N/m, Tarak aralığı: 2-5 mm
/// Çiçek Ebru: Viskozite: Düşük-Orta (1-3 cP), Diffusion: Çok düşük (0.0005), Hassas kontrol gerektirir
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
        
        [Tooltip("Öd (Bile) miktarı gereksinimi. Research: her renk farklı öd miktarı gerektirebilir")]
        [Range(0f, 0.005f)]
        public float bileRequirement = 0.003f; // Bile requirement for this paint (0.1-0.5% = 0.001-0.005)
    }
    
    [Header("=== PAINT COLORS ===")]
    [Tooltip("Geleneksel Ebru renkleri")]
    public List<PaintColor> traditionalColors = new List<PaintColor>();
    
    [Tooltip("Modern sentetik renkler")]
    public List<PaintColor> modernColors = new List<PaintColor>();
    
    [Header("=== CURRENT SELECTION ===")]
    [Tooltip("Şu an seçili renk indeksi")]
    public int currentColorIndex = 0;
    
    [Tooltip("Geleneksel renkler mi kullanılıyor?")]
    public bool useTraditionalColors = true;
    
    [Header("=== BRUSH SETTINGS ===")]
    [Tooltip("Fırça boyutu")]
    public float brushSize = 0.5f;
    
    [Tooltip("Boya miktarı")]
    public float paintAmount = 1.0f;
    
    [Tooltip("Fırça modu")]
    public BrushMode brushMode = BrushMode.Drip;
    
    /// <summary>
    /// Fırça modları
    /// </summary>
    public enum BrushMode
    {
        Drip,      // Drop paint at a point
        Drag,      // Drag paint in a line
        Swirl,     // Create swirling patterns
        Dropper    // Drop single drops
    }
    
    [Header("=== EBRO PARAMETERS ===")]
    [Tooltip("Kitre oranı (ağırlıkça). Research: 0.5-2% = 0.005-0.02")]
    [Range(0f, 0.02f)]
    public float kitreRatio = 0.01f; // %1.0 (boza kıvamı - önerilen)
    
    [Tooltip("Öd (Bile) oranı (ağırlıkça). Research: 0.1-0.5% = 0.001-0.005")]
    [Range(0f, 0.005f)]
    public float bileRatio = 0.003f; // %0.3 (varsayılan)
    
    [Tooltip("Su derinliği (metre). Research: 0.5-2.0 cm = 0.005-0.02 m")]
    [Range(0.005f, 0.02f)]
    public float waterDepth = 0.01f; // 1.0 cm (önerilen)
    
    [Tooltip("Sıcaklık (°C). Research: 20-25°C optimal")]
    [Range(20f, 25f)]
    public float temperature = 22f;
    
    [Header("=== PATTERN PRESETS ===")]
    [Tooltip("Battal deseni için ön ayar")]
    public bool useBattalPreset = false;
    
    [Tooltip("Gelgit deseni için ön ayar")]
    public bool useGelgitPreset = false;
    
    [Tooltip("Taraklı deseni için ön ayar")]
    public bool useTarakliPreset = false;
    
    [Tooltip("Çiçek deseni için ön ayar")]
    public bool useCicekPreset = false;
    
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
    
    /// <summary>
    /// Desen tipleri
    /// </summary>
    public enum PatternType
    {
        Battal,     // Classic floral pattern
        Gelgit,     // Tide/wave pattern
        Tarama,     // Combed pattern
        Serpmeli    // Wavy pattern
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
        
        // Başlangıçta varsayılan ayarları uygula
        ApplyDefaultSettings();
    }
    
    /// <summary>
    /// Varsayılan ayarları uygular
    /// </summary>
    private void ApplyDefaultSettings()
    {
        // Fluid solver varsa ayarları uygula
        if (fluidSolver != null)
        {
            fluidSolver.SetKitreRatio(kitreRatio);
            fluidSolver.SetBileRatio(bileRatio);
            fluidSolver.SetWaterDepth(waterDepth);
            fluidSolver.SetTemperature(temperature);
        }
    }
    
    /// <summary>
    /// Geleneksel Ebru renklerini başlatır
    /// Research: Her renk için öd gereksinimleri
    /// </summary>
    private void InitializeTraditionalColors()
    {
        // Traditional Ebru colors based on natural pigments
        // Research: Her renk farklı öd miktarı gerektirebilir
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
                bileRequirement = 0.004f // %0.4 - Research değerine göre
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
                bileRequirement = 0.003f // %0.3 - Research değerine göre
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
                bileRequirement = 0.0025f // %0.25 - Research değerine göre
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
                bileRequirement = 0.0035f // %0.35 - Research değerine göre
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
                bileRequirement = 0.0045f // %0.45 - Research değerine göre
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
                bileRequirement = 0.002f // %0.2 - Research değerine göre
            }
        };
    }
    
    /// <summary>
    /// Modern sentetik renkleri başlatır
    /// </summary>
    private void InitializeModernColors()
    {
        // Modern synthetic colors
        // Research: Her renk farklı öd miktarı gerektirebilir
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
                isTraditional = false,
                bileRequirement = 0.0035f // %0.35 - Research değerine göre
            },
            new PaintColor {
                name = "Mor (Purple)",
                color = new Color(0.65f, 0.15f, 0.85f),
                density = 1.16f,
                viscosity = 0.0013f,
                surfaceTension = 0.06f,
                diffusionRate = 0.00010f,
                opacity = 0.92f,
                isTraditional = false,
                bileRequirement = 0.003f // %0.3 - Research değerine göre
            },
            new PaintColor {
                name = "Turuncu (Orange)",
                color = new Color(0.95f, 0.55f, 0.15f),
                density = 1.11f,
                viscosity = 0.0009f,
                surfaceTension = 0.045f,
                diffusionRate = 0.00016f,
                opacity = 0.90f,
                isTraditional = false,
                bileRequirement = 0.0025f // %0.25 - Research değerine göre
            },
            new PaintColor {
                name = "Gri (Gray)",
                color = new Color(0.45f, 0.45f, 0.45f),
                density = 1.2f,
                viscosity = 0.0014f,
                surfaceTension = 0.065f,
                diffusionRate = 0.00009f,
                opacity = 0.95f,
                isTraditional = false,
                bileRequirement = 0.002f // %0.2 - Research değerine göre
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
    /// Şu an seçili boya rengini döndürür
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
            diffusionRate = 0.0001f,
            bileRequirement = 0.003f
        };
    }
    
    /// <summary>
    /// Belirli bir renk adına göre bile gereksinimini döndürür
    /// </summary>
    public float GetBileRequirementForColor(string colorName)
    {
        foreach (var color in traditionalColors)
        {
            if (color.name.Contains(colorName)) return color.bileRequirement;
        }
        foreach (var color in modernColors)
        {
            if (color.name.Contains(colorName)) return color.bileRequirement;
        }
        return 0.003f; // Varsayılan
    }
    
    /// <summary>
    /// Boya ekler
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
                    brushSize * 0.5f,
                    GetColorIndex(paint.name)
                );
                break;
            
            case BrushMode.Drag:
                // Continuous line
                fluidSolver.AddPaint(
                    worldPosition,
                    paint.color,
                    paintAmount * pressure * paint.density * 0.3f,
                    brushSize,
                    GetColorIndex(paint.name)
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
                        brushSize * 0.4f,
                        GetColorIndex(paint.name)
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
    /// Renk adına göre indeks döndürür
    /// </summary>
    private int GetColorIndex(string colorName)
    {
        // Geleneksel renkleri kontrol et
        for (int i = 0; i < traditionalColors.Count; i++)
        {
            if (traditionalColors[i].name == colorName) return i;
        }
        
        // Modern renkleri kontrol et
        for (int i = 0; i < modernColors.Count; i++)
        {
            if (modernColors[i].name == colorName) return i + traditionalColors.Count;
        }
        
        return 0;
    }
    
    /// <summary>
    /// Fırça kuvvetini uygular (sürükleme)
    /// </summary>
    public void ApplyBrushForce(Vector2 worldPosition, Vector2 direction, float pressure = 1.0f)
    {
        if (fluidSolver == null) return;
        
        PaintColor paint = GetCurrentColor();
        
        // Kuvveti boyanın viskozitesine göre ölçekle
        float forceScale = pressure * paint.viscosity * 10f;
        Vector2 force = direction.normalized * forceScale;
        
        fluidSolver.AddForce(worldPosition, force, brushSize);
    }
    
    /// <summary>
    /// Geleneksel bir ebru deseni oluşturur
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
    
    /// <summary>
    /// Battal deseni oluşturur
    /// Research: Yüksek viskozite (5-10 cP), Düşük diffusion (0.001), Surface tension: 0.05 N/m
    /// </summary>
    private void CreateBattalPattern(Vector2 center, float size)
    {
        // Battal is a traditional floral pattern
        // Research: Yüksek viskozite, düşük diffüzyon
        
        // Desen için özel ayarları uygula
        ApplyBattalPreset();
        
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
                
                fluidSolver.AddPaint(pos, color.color, paintAmount * 0.5f * color.density, brushSize * 0.8f, GetColorIndex(color.name));
            }
        }
        
        // Center dot
        fluidSolver.AddPaint(center, colors[0].color, paintAmount * 0.8f * colors[0].density, brushSize * 0.5f, GetColorIndex(colors[0].name));
    }
    
    /// <summary>
    /// Battal deseni için ön ayarları uygular
    /// </summary>
    private void ApplyBattalPreset()
    {
        // Research: Battal Ebru
        // - Viskozite: Yüksek (5-10 cP)
        // - Diffusion: Düşük (0.001)
        // - Surface tension: 0.05 N/m
        
        SetBathParameters(0.02f, 0.004f, 0.015f, 22f); // %2 kitre, %0.4 öd, 1.5 cm, 22°C
    }
    
    /// <summary>
    /// Gelgit deseni oluşturur
    /// Research: Orta viskozite (3-5 cP), Surface tension: 0.04 N/m, Çizgi kalınlığı: 1-3 mm
    /// </summary>
    private void CreateGelgitPattern(Vector2 center, float size)
    {
        // Gelgit (Tide) pattern - concentric circles
        // Research: Orta viskozite, orta yüzey gerilimi
        
        ApplyGelgitPreset();
        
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
                
                fluidSolver.AddPaint(pos, color.color, paintAmount * 0.4f * color.density, brushSize * 0.6f, GetColorIndex(color.name));
            }
        }
    }
    
    /// <summary>
    /// Gelgit deseni için ön ayarları uygular
    /// </summary>
    private void ApplyGelgitPreset()
    {
        // Research: Gelgit Ebru
        // - Viskozite: Orta (3-5 cP)
        // - Surface tension: 0.04 N/m
        // - Çizgi kalınlığı: 1-3 mm
        
        SetBathParameters(0.01f, 0.003f, 0.01f, 23f); // %1 kitre, %0.3 öd, 1.0 cm, 23°C
    }
    
    /// <summary>
    /// Tarama deseni oluşturur
    /// Research: Orta-Yüksek viskozite (4-8 cP), Surface tension: 0.04-0.06 N/m, Tarak aralığı: 2-5 mm
    /// </summary>
    private void CreateTaramaPattern(Vector2 center, float size)
    {
        // Tarama (Combed) pattern - parallel lines
        // Research: Orta-Yüksek viskozite, orta-yüksek yüzey gerilimi
        
        ApplyTarakliPreset();
        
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
                
                fluidSolver.AddPaint(pos, color.color, paintAmount * 0.6f * color.density, brushSize * 0.8f, GetColorIndex(color.name));
            }
        }
    }
    
    /// <summary>
    /// Taraklı deseni için ön ayarları uygular
    /// </summary>
    private void ApplyTarakliPreset()
    {
        // Research: Taraklı Ebru
        // - Viskozite: Orta-Yüksek (4-8 cP)
        // - Surface tension: 0.04-0.06 N/m
        // - Tarak aralığı: 2-5 mm
        
        SetBathParameters(0.015f, 0.0035f, 0.012f, 22f); // %1.5 kitre, %0.35 öd, 1.2 cm, 22°C
    }
    
    /// <summary>
    /// Serpmeli deseni oluşturur
    /// Research: Düşük-Orta viskozite (1-3 cP), Diffusion: Çok düşük (0.0005), Hassas kontrol gerektirir
    /// </summary>
    private void CreateSerpmeliPattern(Vector2 center, float size)
    {
        // Serpmeli (Wavy) pattern
        // Research: Düşük-Orta viskozite, çok düşük diffüzyon
        
        ApplyCicekPreset();
        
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
                
                fluidSolver.AddPaint(pos, color.color, paintAmount * 0.5f * color.density, brushSize * 0.7f, GetColorIndex(color.name));
            }
        }
    }
    
    /// <summary>
    /// Çiçek deseni için ön ayarları uygular
    /// </summary>
    private void ApplyCicekPreset()
    {
        // Research: Çiçek Ebru
        // - Viskozite: Düşük-Orta (1-3 cP)
        // - Diffusion: Çok düşük (0.0005)
        // - Hassas kontrol gerektirir
        
        SetBathParameters(0.0075f, 0.0025f, 0.008f, 21f); // %0.75 kitre, %0.25 öd, 0.8 cm, 21°C
    }
    
    /// <summary>
    /// Desenler için geleneksel renklerin bir alt kümesini döndürür
    /// </summary>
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
    /// Banyo parametrelerini ayarlar (kitre oranı, öd oranı, su derinliği, sıcaklık)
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
    /// Belirli bir desene göre ön ayarı uygular
    /// </summary>
    public void ApplyPatternPreset(PatternType patternType)
    {
        switch (patternType)
        {
            case PatternType.Battal:
                ApplyBattalPreset();
                break;
            case PatternType.Gelgit:
                ApplyGelgitPreset();
                break;
            case PatternType.Tarama:
                ApplyTarakliPreset();
                break;
            case PatternType.Serpmeli:
                ApplyCicekPreset();
                break;
        }
    }
    
    /// <summary>
    /// Öd oranını ayarlar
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
    /// Sıcaklığı ayarlar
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
    /// Kitre oranını ayarlar
    /// </summary>
    public void SetKitreRatio(float ratio)
    {
        kitreRatio = Mathf.Clamp(ratio, 0f, 0.02f);
        if (fluidSolver != null)
        {
            fluidSolver.SetKitreRatio(kitreRatio);
        }
    }
    
    /// <summary>
    /// Su derinliğini ayarlar
    /// </summary>
    public void SetWaterDepth(float depth)
    {
        waterDepth = Mathf.Clamp(depth, 0.005f, 0.02f);
        if (fluidSolver != null)
        {
            fluidSolver.SetWaterDepth(waterDepth);
        }
    }
    
    /// <summary>
    /// Şu anki öd oranını döndürür
    /// </summary>
    public float GetBileRatio() { return bileRatio; }
    
    /// <summary>
    /// Şu anki sıcaklığı döndürür
    /// </summary>
    public float GetTemperature() { return temperature; }
    
    /// <summary>
    /// Şu anki kitre oranını döndürür
    /// </summary>
    public float GetKitreRatio() { return kitreRatio; }
    
    /// <summary>
    /// Şu anki su derinliğini döndürür
    /// </summary>
    public float GetWaterDepth() { return waterDepth; }
    
    /// <summary>
    /// Fırça modunu ayarlar
    /// </summary>
    public void SetBrushMode(int modeIndex)
    {
        brushMode = (BrushMode)Mathf.Clamp(modeIndex, 0, 3);
    }
    
    /// <summary>
    /// Fırça boyutunu ayarlar
    /// </summary>
    public void SetBrushSize(float size)
    {
        brushSize = Mathf.Clamp(size, 0.1f, 5f);
    }
    
    /// <summary>
    /// Boya miktarını ayarlar
    /// </summary>
    public void SetPaintAmount(float amount)
    {
        paintAmount = Mathf.Clamp(amount, 0.1f, 5f);
    }
    
    /// <summary>
    /// Renk setini değiştirir (geleneksel/modern)
    /// </summary>
    public void ToggleColorSet()
    {
        useTraditionalColors = !useTraditionalColors;
        currentColorIndex = 0;
    }
    
    /// <summary>
    /// Sonraki renge geçer
    /// </summary>
    public void NextColor()
    {
        int maxIndex = useTraditionalColors ? traditionalColors.Count : modernColors.Count;
        currentColorIndex = (currentColorIndex + 1) % maxIndex;
    }
    
    /// <summary>
    /// Önceki renge geçer
    /// </summary>
    public void PreviousColor()
    {
        int maxIndex = useTraditionalColors ? traditionalColors.Count : modernColors.Count;
        currentColorIndex = (currentColorIndex - 1 + maxIndex) % maxIndex;
    }
    
    /// <summary>
    /// Tüm geleneksel renklerin listesini döndürür
    /// </summary>
    public List<PaintColor> GetTraditionalColors()
    {
        return traditionalColors;
    }
    
    /// <summary>
    /// Tüm modern renklerin listesini döndürür
    /// </summary>
    public List<PaintColor> GetModernColors()
    {
        return modernColors;
    }
    
    /// <summary>
    /// Şu anki renk indeksini döndürür
    /// </summary>
    public int GetCurrentColorIndex()
    {
        return currentColorIndex;
    }
    
    /// <summary>
    /// Geleneksel renkler kullanılıp kullanılmadığını döndürür
    /// </summary>
    public bool GetUsingTraditionalColors()
    {
        return useTraditionalColors;
    }
    
    /// <summary>
    /// Şu anki renk indeksini ayarlar
    /// </summary>
    public void SetCurrentColorIndex(int index)
    {
        int maxIndex = useTraditionalColors ? traditionalColors.Count : modernColors.Count;
        currentColorIndex = Mathf.Clamp(index, 0, maxIndex - 1);
    }
    
    /// <summary>
    /// Fırça modunu döndürür
    /// </summary>
    public BrushMode GetBrushMode()
    {
        return brushMode;
    }
    
    /// <summary>
    /// Fırça boyutunu döndürür
    /// </summary>
    public float GetBrushSize()
    {
        return brushSize;
    }
    
    /// <summary>
    /// Boya miktarını döndürür
    /// </summary>
    public float GetPaintAmount()
    {
        return paintAmount;
    }
}
