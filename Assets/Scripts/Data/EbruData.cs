using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Ebru sanati verileri için data sınıfı
/// Research Desk'ten alınan verileri temsil eder
/// 
/// Research-based parameters:
/// - Surface tension: 0.03-0.07 N/m (kitre etkisiyle düşürülmüş)
/// - Viscosity: 1.0-10.0 cP (kitre ile kalınlaştırılmış su)
/// - Kitre Oranı: %0.5-%2 (ağırlıkca)
/// - Öd Oranı: %0.1-%0.5
/// - Su Derinliği: 0.5-2.0 cm
/// - Sıcaklık: 20-25°C
/// </summary>
[System.Serializable]
public class EbruData
{
    [Header("Su Banyosu Parametreleri")]
    [Tooltip("Su viskozitesi. Research: 1.0-10.0 cP (kitre ile artırılmış)")]
    public float waterViscosity = 0.001f; // 1 cP = 0.001 Pa.s
    
    [Tooltip("Su yüzey gerilimi. Research: 0.03-0.07 N/m (kitre etkisiyle)")]
    public float waterSurfaceTension = 0.072f; // N/m
    
    [Tooltip("Su yoğunluğu")]
    public float waterDensity = 1000f; // kg/m³
    
    [Header("Kitre (Gum Tragacanth) Parametreleri")]
    [Tooltip("Kitre temel viskozitesi. Research: 1-10 cP")]
    public float kitreBaseViscosity = 0.01f; // 10 cP = 0.01 Pa.s
    
    [Tooltip("Kitre yüzey gerilim faktörü. Research: yüzey gerilimini 0.03-0.07 aralığına düşürür")]
    public float kitreSurfaceTensionMod = 0.04f; // N/m reduction
    
    [Tooltip("Kitre diffüzyon oranı")]
    public float kitreDiffusionRate = 0.00005f;
    
    [Tooltip("Kitre yoğunluğu")]
    public float kitreDensity = 1010f; // kg/m³
    
    [Header("Öd (Bile) Parametreleri")]
    [Tooltip("Öd oranı. Research: %0.1-%0.5 = 0.001-0.005")]
    public float bileRatio = 0.003f; // 0.3% by weight
    
    [Tooltip("Öd yüzey gerilim efekti. Research: boyaların karışmasını önler")]
    public float bileSurfaceTensionEffect = 0.03f; // N/m
    
    [Tooltip("Öd karışmazlık faktörü. Research: 0 = tam karışır, 1 = hiç karışmaz")]
    [Range(0f, 1f)]
    public float bileNonMixingFactor = 0.9f;
    
    [Header("Boya Parametreleri")]
    [Tooltip("Her renk için ayrı öd miktarı gerektirebilir")]
    public List<PaintPhysicsData> paintProperties = new List<PaintPhysicsData>();
    
    [Header("Fiziksel Sabitler")]
    public float gravity = -9.81f;
    public float airResistance = 0.01f;
    
    [Tooltip("Sıcaklık. Research: 20-25°C optimal")]
    [Range(20f, 25f)]
    public float temperature = 22f; // °C
    
    [Header("Simülasyon Ayarları")]
    [Tooltip("Önerilen çözünürlük. Research: 128x128")]
    public int recommendedResolution = 128;
    
    [Tooltip("Önerilen zaman adımı. Research: 0.01-0.1 s")]
    public float recommendedTimeStep = 0.05f;
    
    [Tooltip("Önerilen iterasyon sayısı")]
    public int recommendedIterations = 20;
    
    [Header("Bath Settings")]
    [Tooltip("Su derinliği. Research: 0.5-2.0 cm = 0.005-0.02 m")]
    [Range(0.005f, 0.02f)]
    public float waterDepth = 0.01f; // 1 cm
    
    [Header("Density Settings")]
    [Tooltip("Yoğunluk farkı. Research: 0.3 (boya/su)")]
    public float densityDifference = 0.3f;
    
    [Tooltip("Viskosite katsayısı. Research: 0.05")]
    public float viscosityCoefficient = 0.05f;
    
    [Tooltip("Yüzey gerilim katsayısı. Research: 0.03")]
    public float surfaceTensionCoefficient = 0.03f;
    
    [Tooltip("Difüzyon oranı. Research: 0.01")]
    public float diffusionRate = 0.01f;
}

/// <summary>
/// Her bir boyanın fiziksel özellikleri
/// Research: Her renk farklı öd miktarı gerektirebilir
/// </summary>
[System.Serializable]
public class PaintPhysicsData
{
    public string name; // Boya adı
    public Color color; // Boya rengi
    [Tooltip("Yoğunluk (su = 1.0). Research: 1.05-1.25")]
    public float density = 1.2f;
    [Tooltip("Viskozite. Research: boyalar sudan daha kalın")]
    public float viscosity = 0.0015f;
    [Tooltip("Yüzey gerilimi. Research: renge göre değişir")]
    public float surfaceTension = 0.05f;
    [Tooltip("Diffüzyon oranı. Research: boyaların yayılma hızı")]
    public float diffusionRate = 0.0001f;
    [Tooltip("Yayılma faktörü")]
    public float spreadingFactor = 1.0f;
    [Tooltip("Batma hızı")]
    public float sinkingRate = 0.01f;
    [Tooltip("Opaklık")]
    public float opacity = 1.0f;
    [Tooltip("Geleneksel mi?")]
    public bool isTraditional = true;
    [Tooltip("Öd miktarı gereksinimi. Research: her renk farklı öd miktarı gerektirebilir")]
    [Range(0f, 0.005f)]
    public float bileRequirement = 0.003f; // 0.3% bile for this paint
}

/// <summary>
/// Research Desk'ten verileri yükleyen ve sağlayan statik sınıf
/// </summary>
public static class EbruDataLoader
{
    private static EbruData loadedData;
    
    public static void LoadFromResearchDesk()
    {
        loadedData = new EbruData
        {
            waterViscosity = 0.001f, // 1 cP
            waterSurfaceTension = 0.072f, // N/m
            waterDensity = 1000f,
            
            kitreBaseViscosity = 0.01f, // 10 cP
            kitreSurfaceTensionMod = 0.04f,
            kitreDiffusionRate = 0.00005f,
            kitreDensity = 1010f,
            
            bileRatio = 0.003f, // 0.3%
            bileSurfaceTensionEffect = 0.03f,
            bileNonMixingFactor = 0.9f,
            
            temperature = 22f,
            waterDepth = 0.01f, // 1 cm
            densityDifference = 0.3f,
            viscosityCoefficient = 0.05f,
            surfaceTensionCoefficient = 0.03f,
            diffusionRate = 0.01f,
            recommendedResolution = 128,
            recommendedTimeStep = 0.05f,
            recommendedIterations = 20,
            
            paintProperties = new List<PaintPhysicsData>
            {
                // Traditional colors with bile requirements
                new PaintPhysicsData
                {
                    name = "Kırmızı (Red)",
                    color = new Color(0.85f, 0.15f, 0.15f),
                    density = 1.15f,
                    viscosity = 0.0012f,
                    surfaceTension = 0.06f,
                    diffusionRate = 0.00012f,
                    spreadingFactor = 0.95f,
                    sinkingRate = 0.005f,
                    opacity = 0.95f,
                    isTraditional = true,
                    bileRequirement = 0.004f // Red needs more bile
                },
                new PaintPhysicsData
                {
                    name = "Mavi (Blue)",
                    color = new Color(0.15f, 0.35f, 0.85f),
                    density = 1.12f,
                    viscosity = 0.0010f,
                    surfaceTension = 0.05f,
                    diffusionRate = 0.00015f,
                    spreadingFactor = 0.98f,
                    sinkingRate = 0.003f,
                    opacity = 0.90f,
                    isTraditional = true,
                    bileRequirement = 0.003f
                },
                new PaintPhysicsData
                {
                    name = "Sarı (Yellow)",
                    color = new Color(0.95f, 0.85f, 0.15f),
                    density = 1.08f,
                    viscosity = 0.0009f,
                    surfaceTension = 0.045f,
                    diffusionRate = 0.00018f,
                    spreadingFactor = 1.05f,
                    sinkingRate = 0.002f,
                    opacity = 0.85f,
                    isTraditional = true,
                    bileRequirement = 0.0025f // Yellow needs less bile
                },
                new PaintPhysicsData
                {
                    name = "Yeşil (Green)",
                    color = new Color(0.15f, 0.65f, 0.35f),
                    density = 1.14f,
                    viscosity = 0.0011f,
                    surfaceTension = 0.055f,
                    diffusionRate = 0.00013f,
                    spreadingFactor = 0.92f,
                    sinkingRate = 0.004f,
                    opacity = 0.92f,
                    isTraditional = true,
                    bileRequirement = 0.0035f
                },
                new PaintPhysicsData
                {
                    name = "Siyah (Black)",
                    color = new Color(0.10f, 0.10f, 0.10f),
                    density = 1.25f,
                    viscosity = 0.0018f,
                    surfaceTension = 0.07f,
                    diffusionRate = 0.00008f,
                    spreadingFactor = 0.85f,
                    sinkingRate = 0.006f,
                    opacity = 0.98f,
                    isTraditional = true,
                    bileRequirement = 0.0045f // Black needs more bile
                },
                new PaintPhysicsData
                {
                    name = "Beyaz (White)",
                    color = new Color(0.95f, 0.95f, 0.95f),
                    density = 1.05f,
                    viscosity = 0.0007f,
                    surfaceTension = 0.04f,
                    diffusionRate = 0.0002f,
                    spreadingFactor = 1.1f,
                    sinkingRate = 0.001f,
                    opacity = 0.8f,
                    isTraditional = true,
                    bileRequirement = 0.002f // White needs less bile
                }
            }
        };
    }

    public static void LoadFromFile(string filePath)
    {
        try
        {
            string json = System.IO.File.ReadAllText(filePath);
            loadedData = JsonUtility.FromJson<EbruData>(json);
            Debug.Log("EbruData loaded from file: " + filePath);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to load EbruData: " + e.Message);
            LoadFromResearchDesk();
        }
    }
    
    public static void SaveToFile(string filePath)
    {
        if (loadedData == null) LoadFromResearchDesk();
        try
        {
            string json = JsonUtility.ToJson(loadedData, true);
            System.IO.File.WriteAllText(filePath, json);
            Debug.Log("EbruData saved to file: " + filePath);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to save EbruData: " + e.Message);
        }
    }
    
    public static EbruData GetData()
    {
        if (loadedData == null) LoadFromResearchDesk();
        return loadedData;
    }
    
    public static PaintPhysicsData GetPaintData(string paintName)
    {
        if (loadedData == null) LoadFromResearchDesk();
        foreach (var paint in loadedData.paintProperties)
        {
            if (paint.name == paintName) return paint;
        }
        return null;
    }
    
    public static List<PaintManager.PaintColor> ConvertToPaintManagerColors()
    {
        if (loadedData == null) LoadFromResearchDesk();
        List<PaintManager.PaintColor> result = new List<PaintManager.PaintColor>();
        foreach (var paint in loadedData.paintProperties)
        {
            if (paint.isTraditional)
            {
                result.Add(new PaintManager.PaintColor
                {
                    name = paint.name,
                    color = paint.color,
                    density = paint.density,
                    viscosity = paint.viscosity,
                    surfaceTension = paint.surfaceTension,
                    diffusionRate = paint.diffusionRate,
                    opacity = paint.opacity,
                    isTraditional = paint.isTraditional
                });
            }
        }
        return result;
    }
    
    public static List<PaintManager.PaintColor> ConvertToModernColors()
    {
        if (loadedData == null) LoadFromResearchDesk();
        List<PaintManager.PaintColor> result = new List<PaintManager.PaintColor>();
        foreach (var paint in loadedData.paintProperties)
        {
            if (!paint.isTraditional)
            {
                result.Add(new PaintManager.PaintColor
                {
                    name = paint.name,
                    color = paint.color,
                    density = paint.density,
                    viscosity = paint.viscosity,
                    surfaceTension = paint.surfaceTension,
                    diffusionRate = paint.diffusionRate,
                    opacity = paint.opacity,
                    isTraditional = paint.isTraditional
                });
            }
        }
        return result;
    }
    
    public static void ConfigureFluidSolver(FluidSolver2D solver)
    {
        if (solver == null) return;
        EbruData data = GetData();
        solver.viscosity = data.waterViscosity;
        solver.surfaceTension = data.waterSurfaceTension;
        solver.diffusion = data.diffusionRate;
        solver.kitreRatio = data.kitreBaseViscosity / 10f; // Convert from absolute to ratio
        solver.bileRatio = data.bileRatio;
        solver.viscosityCoefficient = data.viscosityCoefficient;
        solver.surfaceTensionCoefficient = data.surfaceTensionCoefficient;
        solver.densityDiff = data.densityDifference;
    }
    
    public static void ConfigurePaintManager(PaintManager manager)
    {
        if (manager == null) return;
        manager.traditionalColors = ConvertToPaintManagerColors();
        manager.modernColors = ConvertToModernColors();
    }
}
