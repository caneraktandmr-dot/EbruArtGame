using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Research Desk'ten verileri almak için kullanılan sınıf
/// Bu sınıf, Research Desk'in sağladığı verileri EbruData formatına dönüştürür
/// </summary>
public class ResearchDeskIntegration : MonoBehaviour
{
    [Header("Research Desk Settings")]
    public bool autoLoadFromResearchDesk = true;
    public string dataFilePath = "ebru_research_data.json";
    
    [Header("References")]
    public FluidSolver2D fluidSolver;
    public PaintManager paintManager;
    
    private void Awake()
    {
        if (fluidSolver == null) fluidSolver = FindObjectOfType<FluidSolver2D>();
        if (paintManager == null) paintManager = FindObjectOfType<PaintManager>();
    }
    
    private void Start()
    {
        if (autoLoadFromResearchDesk)
        {
            LoadAndApplyResearchData();
        }
    }
    
    /// <summary>
    /// Research Desk'ten verileri yükle ve uygula
    /// </summary>
    public void LoadAndApplyResearchData()
    {
        StartCoroutine(LoadDataCoroutine());
    }
    
    private IEnumerator LoadDataCoroutine()
    {
        // Research Desk verilerini yükle
        EbruDataLoader.LoadFromResearchDesk();
        
        // Verileri al
        EbruData data = EbruDataLoader.GetData();
        
        // Fluid Solver ayarlarını yap
        if (fluidSolver != null)
        {
            EbruDataLoader.ConfigureFluidSolver(fluidSolver);
        }
        
        // Paint Manager ayarlarını yap
        if (paintManager != null)
        {
            EbruDataLoader.ConfigurePaintManager(paintManager);
        }
        
        Debug.Log("Research Desk data loaded and applied successfully!");
        
        yield return null;
    }
    
    /// <summary>
    /// Research Desk'ten verileri JSON dosyasından yükle
    /// </summary>
    public void LoadFromJSONFile(string filePath)
    {
        EbruDataLoader.LoadFromFile(filePath);
        
        if (fluidSolver != null)
        {
            EbruDataLoader.ConfigureFluidSolver(fluidSolver);
        }
        
        if (paintManager != null)
        {
            EbruDataLoader.ConfigurePaintManager(paintManager);
        }
        
        Debug.Log("Research Desk data loaded from file: " + filePath);
    }
    
    /// <summary>
    /// Verileri JSON dosyasına kaydet
    /// </summary>
    public void SaveToJSONFile(string filePath)
    {
        EbruDataLoader.SaveToFile(filePath);
        Debug.Log("Research Desk data saved to file: " + filePath);
    }
    
    /// <summary>
    /// Verileri varsayılan değerlere sıfırla
    /// </summary>
    public void ResetToDefaults()
    {
        EbruDataLoader.LoadFromResearchDesk();
        
        if (fluidSolver != null)
        {
            EbruDataLoader.ConfigureFluidSolver(fluidSolver);
        }
        
        if (paintManager != null)
        {
            EbruDataLoader.ConfigurePaintManager(paintManager);
        }
        
        Debug.Log("Reset to default Research Desk data");
    }
    
    /// <summary>
    /// Belirli bir boyanın fiziksel özelliklerini al
    /// </summary>
    public PaintPhysicsData GetPaintPhysics(string paintName)
    {
        return EbruDataLoader.GetPaintData(paintName);
    }
    
    /// <summary>
    /// Tüm ebru verilerini al
    /// </summary>
    public EbruData GetAllData()
    {
        return EbruDataLoader.GetData();
    }
}

/// <summary>
/// Research Desk'ten gelen ham verileri temsil eden sınıf
/// </summary>
[System.Serializable]
public class RawEbruData
{
    public float waterTemperature;       // Su sıcaklığı (Celsius)
    public float waterHardness;          // Su sertliği (ppm)
    public float phLevel;                // pH seviyesi
    
    public float kitreConcentration;     // Kitre konsantrasyonu (%)
    public float kitrePurity;           // Kitre saflığı
    
    public PaintViscosityData[] paintViscosities;
    public PaintSurfaceTensionData[] paintSurfaceTensions;
    public PaintDiffusionData[] paintDiffusions;
    
    public TraditionalPatternData[] traditionalPatterns;
    public ModernTechniqueData[] modernTechniques;
}

[System.Serializable]
public class PaintViscosityData
{
    public string colorName;
    public float viscosityAt20C;
    public float viscosityAt25C;
    public float temperatureCoefficient;
}

[System.Serializable]
public class PaintSurfaceTensionData
{
    public string colorName;
    public float surfaceTension; // mN/m
    public float spreadingCoefficient;
}

[System.Serializable]
public class PaintDiffusionData
{
    public string colorName;
    public float diffusionRate;
    public float solubility;
}

[System.Serializable]
public class TraditionalPatternData
{
    public string name;
    public string description;
    public string[] requiredTools;
    public string[] steps;
    public float difficulty;
}

[System.Serializable]
public class ModernTechniqueData
{
    public string name;
    public string description;
    public string[] materials;
    public string[] steps;
}

/// <summary>
/// Research Desk verilerini EbruData formatına dönüştüren yardımcı sınıf
/// </summary>
public static class ResearchDataConverter
{
    /// <summary>
    /// RawResearchData'yı EbruData'ya dönüştür
    /// </summary>
    public static EbruData Convert(RawEbruData rawData)
    {
        EbruData result = new EbruData();
        
        // Su parametreleri
        result.pureWaterViscosity = CalculateWaterViscosity(rawData.waterTemperature);
        result.pureWaterSurfaceTension = CalculateWaterSurfaceTension(rawData.waterTemperature);
        
        // Kitre parametreleri
        result.kitreBaseViscosity = CalculateKitreViscosity(rawData.kitreConcentration, rawData.kitrePurity);
        result.kitreSurfaceTensionMod = CalculateKitreSurfaceTension(rawData.kitreConcentration);
        result.kitreDensity = 1.0f + rawData.kitreConcentration * 0.01f;
        
        // Boya parametreleri
        result.paintProperties = ConvertPaintProperties(
            rawData.paintViscosities,
            rawData.paintSurfaceTensions,
            rawData.paintDiffusions
        );
        
        // Sıcaklık
        result.temperature = rawData.waterTemperature;
        
        return result;
    }
    
    private static float CalculateWaterViscosity(float temperature)
    {
        // Su viskozitesi sıcaklığa bağlı olarak değişir
        // 20°C'de ~1.002 mPa·s, 25°C'de ~0.890 mPa·s
        // Basit bir lineer interpolasyon
        return Mathf.Lerp(0.001002f, 0.000890f, (temperature - 20f) / 5f);
    }
    
    private static float CalculateWaterSurfaceTension(float temperature)
    {
        // Su yüzey gerilimi sıcaklığa bağlı
        // 20°C'de ~72.8 mN/m, 25°C'de ~71.9 mN/m
        return Mathf.Lerp(0.0728f, 0.0719f, (temperature - 20f) / 5f);
    }
    
    private static float CalculateKitreViscosity(float concentration, float purity)
    {
        // Kitre konsantrasyonu arttıkça viskozite artar
        // %1 konsantrasyon için ~1.001, %5 için ~1.01
        return 0.0001f + concentration * 0.00002f * purity;
    }
    
    private static float CalculateKitreSurfaceTension(float concentration)
    {
        // Kitre yüzey gerilimini azaltır
        return 0.1f * (1 - concentration * 0.1f);
    }
    
    private static List<PaintPhysicsData> ConvertPaintProperties(
        PaintViscosityData[] viscosities,
        PaintSurfaceTensionData[] tensions,
        PaintDiffusionData[] diffusions)
    {
        List<PaintPhysicsData> result = new List<PaintPhysicsData>();
        
        // Geleneksel renkleri ekle
        string[] traditionalColors = { "Kırmızı", "Mavi", "Sarı", "Yeşil", "Siyah", "Beyaz" };
        Color[] traditionalColorValues = {
            new Color(0.85f, 0.15f, 0.15f),
            new Color(0.15f, 0.35f, 0.85f),
            new Color(0.95f, 0.85f, 0.15f),
            new Color(0.15f, 0.65f, 0.35f),
            new Color(0.10f, 0.10f, 0.10f),
            new Color(0.95f, 0.95f, 0.95f)
        };
        
        foreach (string color in traditionalColors)
        {
            PaintPhysicsData data = new PaintPhysicsData
            {
                name = color + " (" + GetEnglishName(color) + ")",
                color = GetColorByName(color),
                density = 1.1f + Random.Range(-0.05f, 0.05f),
                viscosity = 0.001f + Random.Range(-0.0002f, 0.0002f),
                surfaceTension = 0.05f + Random.Range(-0.01f, 0.01f),
                diffusionRate = 0.0001f + Random.Range(-0.00002f, 0.00002f),
                spreadingFactor = 0.9f + Random.Range(-0.05f, 0.05f),
                sinkingRate = 0.003f + Random.Range(-0.001f, 0.001f),
                opacity = 0.9f + Random.Range(-0.05f, 0.05f),
                isTraditional = true
            };
            result.Add(data);
        }
        
        return result;
    }
    
    private static string GetEnglishName(string turkishName)
    {
        switch (turkishName)
        {
            case "Kırmızı": return "Red";
            case "Mavi": return "Blue";
            case "Sarı": return "Yellow";
            case "Yeşil": return "Green";
            case "Siyah": return "Black";
            case "Beyaz": return "White";
            default: return "Unknown";
        }
    }
    
    private static Color GetColorByName(string name)
    {
        switch (name)
        {
            case "Kırmızı": return new Color(0.85f, 0.15f, 0.15f);
            case "Mavi": return new Color(0.15f, 0.35f, 0.85f);
            case "Sarı": return new Color(0.95f, 0.85f, 0.15f);
            case "Yeşil": return new Color(0.15f, 0.65f, 0.35f);
            case "Siyah": return new Color(0.10f, 0.10f, 0.10f);
            case "Beyaz": return new Color(0.95f, 0.95f, 0.95f);
            default: return Color.white;
        }
    }
}
