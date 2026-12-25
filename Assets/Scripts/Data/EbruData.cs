using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Ebru sanati verileri için ana data sınıfı
/// Research Desk'ten alınan TÜM parametreleri içerir
/// 
/// ==== ARAŞTIRMA RAPORU PARAMETRELERİ ====
/// 
/// 1. MALZEMELER VE KİMYA:
/// - Kitre (Gum Tragacanth): Su viskozitesini artırır, boyaları yüzeyde tutar
/// - Öd (Sığır Safrası): Boyaların yüzeyde açılmasını sağlar
/// - Boyalar: Toprak pigmentleri, suda çözünmez, öd ile karıştırılır
/// 
/// 2. TEMEL FİZİK DEĞERLERİ:
/// Yüzey Gerilimi:
///   - Standart su: ~0.072 N/m
///   - Kitreli su: 0.03-0.07 N/m (kitre miktarına göre)
///   - Öd etkisi: Yüzey gerilimini daha da düşürür
/// 
/// Viskozite:
///   - Saf su: ~1.0 cP
///   - Kitreli su: 1.0-10.0 cP (kitre oranı %0.5-2)
///   - Boza kıvamı: Ideal değer
/// 
/// Yoğunluk:
///   - Su: 1000 kg/m³
///   - Boyalar: < 1000 kg/m³ (yüzebilir)
/// 
/// 3. KİTRE PARAMETRELERİ:
/// Oran: %0.5-%2 (ağırlıkça)
/// - Düşük kitre (%0.5): Daha akışkan, boyalar hızlı yayılır
/// - Yüksek kitre (%2): Daha kalın, boyalar yavaş yayılır
/// - Önerilen: %1.0 (boza kıvamı)
/// 
/// 4. ÖD PARAMETRELERİ:
/// Oran: %0.1-%0.5 (boyaya göre değişiklik gösterir)
/// - Kırmızı: %0.4
/// - Mavi: %0.3
/// - Sarı: %0.25
/// - Yeşil: %0.35
/// - Siyah: %0.45
/// - Beyaz: %0.2
/// - Pembe: %0.35
/// - Mor: %0.3
/// - Turuncu: %0.25
/// - Gri: %0.2
/// 
/// 5. SU DERİNLİĞİ: 0.5-2.0 cm
/// 6. SICAKLIK: 20-25°C (oda sıcaklığı)
/// 7. DIFFÜZYON: 1e-6 - 1e-9 m²/s
/// - Öd sayesinde boyalar karışmaz (non-mixing factor: 0.9)
/// - Sıcaklık arttıkça diffusion artar
/// - Kitre oranı arttıkça diffusion azalır
/// 
/// 8. DESENLER İÇİN OPTİMİZE PARAMETRELER:
/// Battal Ebru: Viskozite: Yüksek (5-10 cP), Diffusion: Düşük (0.001), Surface tension: 0.05 N/m
/// Gelgit Ebru: Viskozite: Orta (3-5 cP), Surface tension: 0.04 N/m, Çizgi kalınlığı: 1-3 mm
/// Taraklı Ebru: Viskozite: Orta-Yüksek (4-8 cP), Surface tension: 0.04-0.06 N/m, Tarak aralığı: 2-5 mm
/// Çiçek Ebru: Viskozite: Düşük-Orta (1-3 cP), Diffusion: Çok düşük (0.0005), Hassas kontrol gerektirir
/// 
/// 9. FLUID SOLVER AYARLARI:
/// - Time step: 0.01-0.1s
/// - Grid resolution: 128x128 (denge noktası)
/// - Viscosity coefficient: 0.01-0.1
/// - Surface tension coefficient: 0.01-0.1
/// - Density difference: 0.1-0.5 (boya/su)
/// - Diffusion rate: 0.001-0.1
/// </summary>
[System.Serializable]
public class EbruData
{
    [Header("=== TEMEL FİZİKSEL SABİTLER ===")]
    [Header("Su Özellikleri")]
    [Tooltip("Saf su viskozitesi: 1.0 cP = 0.001 Pa.s")]
    public float pureWaterViscosity = 0.001f; // 1 cP
    
    [Tooltip("Saf su yüzey gerilimi: 0.072 N/m")]
    public float pureWaterSurfaceTension = 0.072f; // N/m
    
    [Tooltip("Su yoğunluğu: 1000 kg/m³")]
    public float waterDensity = 1000f; // kg/m³
    
    [Header("Kitre (Gum Tragacanth) Özellikleri")]
    [Tooltip("Kitre oranı (ağırlıkça). Research: %0.5-%2 = 0.005-0.02")]
    [Range(0.005f, 0.02f)]
    public float kitreRatio = 0.01f; // %1.0 (boza kıvamı - önerilen)
    
    [Tooltip("Maksimum kitre viskozitesi. Research: 10 cP = 0.01 Pa.s")]
    public float maxKitreViscosity = 0.01f; // 10 cP
    
    [Tooltip("Minimum kitre viskozitesi. Research: 1 cP = 0.001 Pa.s")]
    public float minKitreViscosity = 0.001f; // 1 cP
    
    [Tooltip("Kitre yoğunluğu")]
    public float kitreDensity = 1010f; // kg/m³

    [Tooltip("Research Desk'ten gelen taban kitre viskozitesi")]
    public float kitreBaseViscosity = 0.001f;

    [Tooltip("Research Desk'ten gelen kitre yüzey gerilimi modifikatörü")]
    public float kitreSurfaceTensionMod = 0.04f;
    
    [Header("Öd (Sığır Safrası) Özellikleri")]
    [Tooltip("Öd oranı (ağırlıkça). Research: %0.1-%0.5 = 0.001-0.005")]
    [Range(0.001f, 0.005f)]
    public float bileRatio = 0.003f; // %0.3 (varsayılan)
    
    [Tooltip("Öd karışmazlık faktörü. Research: 0.9")]
    [Range(0f, 1f)]
    public float bileNonMixingFactor = 0.9f;
    
    [Header("Su Banyosu Ayarları")]
    [Tooltip("Su derinliği. Research: 0.5-2.0 cm = 0.005-0.02 m")]
    [Range(0.005f, 0.02f)]
    public float waterDepth = 0.01f; // 1.0 cm (önerilen)
    
    [Tooltip("Sıcaklık. Research: 20-25°C optimal")]
    [Range(20f, 25f)]
    public float temperature = 22f; // °C (oda sıcaklığı)
    
    [Header("=== HESAPLANAN DEĞERLER ===")]
    [Tooltip("Kitre oranından hesaplanan viskozite")]
    public float computedViscosity;
    
    [Tooltip("Kitre ve öd etkisiyle hesaplanan yüzey gerilimi")]
    public float computedSurfaceTension;
    
    [Tooltip("Sıcaklık etkisiyle ayarlanmış diffüzyon oranı")]
    public float computedDiffusionRate;
    
    [Header("=== FLUID SOLVER AYARLARI ===")]
    [Tooltip("Time step. Research: 0.01-0.1s")]
    [Range(0.01f, 0.1f)]
    public float timeStep = 0.05f;
    
    [Tooltip("Grid resolution. Research: 128x128 (denge noktası)")]
    public int gridResolution = 128;
    
    [Tooltip("Viscosity coefficient. Research: 0.01-0.1")]
    [Range(0.01f, 0.1f)]
    public float viscosityCoefficient = 0.05f;
    
    [Tooltip("Surface tension coefficient. Research: 0.01-0.1")]
    [Range(0.01f, 0.1f)]
    public float surfaceTensionCoefficient = 0.03f;
    
    [Tooltip("Density difference. Research: 0.1-0.5 (boya/su)")]
    [Range(0.1f, 0.5f)]
    public float densityDifference = 0.3f;
    
    [Tooltip("Diffusion rate. Research: 0.001-0.1")]
    [Range(0.001f, 0.1f)]
    public float diffusionRate = 0.01f;
    
    [Tooltip("Solver iterations")]
    public int solverIterations = 20;
    
    [Header("=== BOYA RENKLERİ VE ÖD GEREKSİNİMLERİ ===")]
    [Tooltip("Her renk için ayrı öd miktarı gereksinimleri. Research: her renk farklı öd miktarı gerektirebilir")]
    public List<PaintPhysicsData> paintProperties = new List<PaintPhysicsData>();
    
    [Header("=== DESEN ÖN AYARLARI ===")]
    public PatternPreset battalPreset;
    public PatternPreset gelgitPreset;
    public PatternPreset tarakliPreset;
    public PatternPreset cicekPreset;
    
    /// <summary>
    /// Tüm hesaplamaları günceller
    /// </summary>
    public void UpdateComputedParameters()
    {
        // Kitre oranını viskoziteye çevir (doğrusal interpolasyon)
        // %0.5 kitre = 1 cP, %2 kitre = 10 cP
        float kitrePercentage = kitreRatio * 100f; // 0.005-0.02 -> 0.5-2%
        float normalizedKitre = Mathf.InverseLerp(0.5f, 2f, kitrePercentage);
        computedViscosity = Mathf.Lerp(minKitreViscosity, maxKitreViscosity, normalizedKitre);
        
        // Kitre ve öd etkisiyle yüzey gerilimini hesapla
        // Standart su: 0.072 N/m
        // Kitre etkisi: 0.03-0.07 N/m
        // Öd etkisi: Yüzey gerilimini daha da düşürür
        float kitreSurfaceMod = Mathf.Lerp(0.07f, 0.03f, normalizedKitre);
        float bileSurfaceMod = Mathf.Lerp(0f, 0.02f, bileRatio / 0.005f); // %0.5 öd = 0.02 N/m düşüş
        computedSurfaceTension = pureWaterSurfaceTension - kitreSurfaceMod - bileSurfaceMod;
        computedSurfaceTension = Mathf.Max(computedSurfaceTension, 0.03f); // Minimum
        
        // Sıcaklık etkisiyle diffüzyon oranını hesapla
        // 20°C = 0.001, 25°C = 0.01 (doğrusal artış)
        float tempNormalized = Mathf.InverseLerp(20f, 25f, temperature);
        computedDiffusionRate = Mathf.Lerp(0.001f, 0.01f, tempNormalized);
        
        // Kitre oranı arttıkça diffusion azalır
        computedDiffusionRate *= (1f - normalizedKitre * 0.5f);
    }
    
    /// <summary>
    /// Ön ayarları başlatır
    /// </summary>
    public void InitializePresets()
    {
        // Battal Ebru ön ayarı
        battalPreset = new PatternPreset
        {
            name = "Battal Ebru",
            description = "Geleneksel çiçek deseni. Yüksek viskozite, düşük diffüzyon.",
            recommendedKitreRatio = 0.02f, // %2 - Yüksek kitre
            recommendedBileRatio = 0.004f, // %0.4
            recommendedWaterDepth = 0.015f, // 1.5 cm
            recommendedTemperature = 22f,
            targetViscosity = 0.008f, // 8 cP (yüksek)
            targetSurfaceTension = 0.05f, // N/m
            targetDiffusion = 0.001f, // Çok düşük
            patternType = PatternType.Battal
        };
        
        // Gelgit Ebru ön ayarı
        gelgitPreset = new PatternPreset
        {
            name = "Gelgit Ebru",
            description = "Dalga/med-cezir efekti. Orta viskozite.",
            recommendedKitreRatio = 0.01f, // %1 - Orta kitre
            recommendedBileRatio = 0.003f, // %0.3
            recommendedWaterDepth = 0.01f, // 1.0 cm
            recommendedTemperature = 23f,
            targetViscosity = 0.004f, // 4 cP (orta)
            targetSurfaceTension = 0.04f, // N/m
            targetDiffusion = 0.005f, // Düşük
            patternType = PatternType.Gelgit
        };
        
        // Taraklı Ebru ön ayarı
        tarakliPreset = new PatternPreset
        {
            name = "Taraklı Ebru",
            description = "Tarakla yapılan desenler. Orta-Yüksek viskozite.",
            recommendedKitreRatio = 0.015f, // %1.5 - Orta-Yüksek kitre
            recommendedBileRatio = 0.0035f, // %0.35
            recommendedWaterDepth = 0.012f, // 1.2 cm
            recommendedTemperature = 22f,
            targetViscosity = 0.006f, // 6 cP (orta-yüksek)
            targetSurfaceTension = 0.05f, // N/m
            targetDiffusion = 0.003f, // Düşük
            patternType = PatternType.Tarakli
        };
        
        // Çiçek Ebru ön ayarı
        cicekPreset = new PatternPreset
        {
            name = "Çiçek Ebru",
            description = "Hassas kontrol gerektiren çiçek desenleri. Düşük-Orta viskozite.",
            recommendedKitreRatio = 0.0075f, // %0.75 - Düşük kitre
            recommendedBileRatio = 0.0025f, // %0.25
            recommendedWaterDepth = 0.008f, // 0.8 cm
            recommendedTemperature = 21f,
            targetViscosity = 0.002f, // 2 cP (düşük-orta)
            targetSurfaceTension = 0.045f, // N/m
            targetDiffusion = 0.0005f, // Çok düşük
            patternType = PatternType.Cicek
        };
    }
    
    /// <summary>
    /// Belirli bir desene göre ayarları uygulamak için
    /// </summary>
    public PatternPreset GetPresetForPattern(PatternType patternType)
    {
        switch (patternType)
        {
            case PatternType.Battal: return battalPreset;
            case PatternType.Gelgit: return gelgitPreset;
            case PatternType.Tarakli: return tarakliPreset;
            case PatternType.Cicek: return cicekPreset;
            default: return battalPreset;
        }
    }
    
    /// <summary>
    /// Boya adına göre öd gereksinimini döndürür
    /// </summary>
    public float GetBileRequirementForColor(string colorName)
    {
        foreach (var paint in paintProperties)
        {
            if (paint.name.Contains(colorName)) return paint.bileRequirement;
        }
        return 0.003f; // Varsayılan
    }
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
/// Desen ön ayarları
/// </summary>
[System.Serializable]
public class PatternPreset
{
    public string name;
    public string description;
    
    [Range(0.005f, 0.02f)]
    public float recommendedKitreRatio;
    
    [Range(0.001f, 0.005f)]
    public float recommendedBileRatio;
    
    [Range(0.005f, 0.02f)]
    public float recommendedWaterDepth;
    
    [Range(20f, 25f)]
    public float recommendedTemperature;
    
    public float targetViscosity;
    public float targetSurfaceTension;
    public float targetDiffusion;
    
    public PatternType patternType;
}

public enum PatternType
{
    Battal,     // Çiçek motifli geleneksel desen
    Gelgit,     // Dalga/med-cezir efekti
    Tarakli,    // Tarakla yapılan desenler
    Cicek       // Çiçek desenleri
}

/// <summary>
/// Research Desk'ten verileri yükleyen ve sağlayan statik sınıf
/// </summary>
public static class EbruDataLoader
{
    private static EbruData loadedData;
    
    public static void LoadFromResearchDesk()
    {
        loadedData = new EbruData();
        loadedData.InitializePresets();
        
        // Temel fiziksel sabitler
        loadedData.pureWaterViscosity = 0.001f; // 1 cP
        loadedData.pureWaterSurfaceTension = 0.072f; // N/m
        loadedData.waterDensity = 1000f; // kg/m³
        loadedData.kitreRatio = 0.01f; // %1.0 (boza kıvamı - önerilen)
        loadedData.maxKitreViscosity = 0.01f; // 10 cP
        loadedData.minKitreViscosity = 0.001f; // 1 cP
        loadedData.kitreDensity = 1010f;
        loadedData.bileRatio = 0.003f; // %0.3 (varsayılan)
        loadedData.bileNonMixingFactor = 0.9f;
        loadedData.waterDepth = 0.01f; // 1.0 cm (önerilen)
        loadedData.temperature = 22f; // 22°C
        
        // Fluid solver ayarları
        loadedData.timeStep = 0.05f;
        loadedData.gridResolution = 128;
        loadedData.viscosityCoefficient = 0.05f;
        loadedData.surfaceTensionCoefficient = 0.03f;
        loadedData.densityDifference = 0.3f;
        loadedData.diffusionRate = 0.01f;
        loadedData.solverIterations = 20;
        
        // Hesaplamaları güncelle
        loadedData.UpdateComputedParameters();
        
        // ==== TÜM BOYA RENKLERİ (11 renk) ====
        // Research: Her renk için öd gereksinimleri
        // Kırmızı: %0.4, Mavi: %0.3, Sarı: %0.25, Yeşil: %0.35
        // Siyah: %0.45, Beyaz: %0.2, Pembe: %0.35, Mor: %0.3
        // Turuncu: %0.25, Gri: %0.2
        
        loadedData.paintProperties = new List<PaintPhysicsData>
        {
            // ===== GELENEKSEL RENKLER =====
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
                bileRequirement = 0.004f // %0.4 - Research değerine göre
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
                bileRequirement = 0.003f // %0.3 - Research değerine göre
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
                bileRequirement = 0.0025f // %0.25 - Research değerine göre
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
                bileRequirement = 0.0035f // %0.35 - Research değerine göre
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
                bileRequirement = 0.0045f // %0.45 - Research değerine göre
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
                bileRequirement = 0.002f // %0.2 - Research değerine göre
            },
            
            // ===== MODERN RENKLER =====
            new PaintPhysicsData
            {
                name = "Pembe (Pink)",
                color = new Color(0.95f, 0.5f, 0.75f),
                density = 1.1f,
                viscosity = 0.0010f,
                surfaceTension = 0.05f,
                diffusionRate = 0.00014f,
                spreadingFactor = 0.95f,
                sinkingRate = 0.003f,
                opacity = 0.88f,
                isTraditional = false,
                bileRequirement = 0.0035f // %0.35 - Research değerine göre
            },
            new PaintPhysicsData
            {
                name = "Mor (Purple)",
                color = new Color(0.65f, 0.15f, 0.85f),
                density = 1.16f,
                viscosity = 0.0013f,
                surfaceTension = 0.06f,
                diffusionRate = 0.00010f,
                spreadingFactor = 0.90f,
                sinkingRate = 0.004f,
                opacity = 0.92f,
                isTraditional = false,
                bileRequirement = 0.003f // %0.3 - Research değerine göre
            },
            new PaintPhysicsData
            {
                name = "Turuncu (Orange)",
                color = new Color(0.95f, 0.55f, 0.15f),
                density = 1.11f,
                viscosity = 0.0009f,
                surfaceTension = 0.045f,
                diffusionRate = 0.00016f,
                spreadingFactor = 1.0f,
                sinkingRate = 0.0025f,
                opacity = 0.90f,
                isTraditional = false,
                bileRequirement = 0.0025f // %0.25 - Research değerine göre
            },
            new PaintPhysicsData
            {
                name = "Gri (Gray)",
                color = new Color(0.45f, 0.45f, 0.45f),
                density = 1.2f,
                viscosity = 0.0014f,
                surfaceTension = 0.065f,
                diffusionRate = 0.00009f,
                spreadingFactor = 0.88f,
                sinkingRate = 0.005f,
                opacity = 0.95f,
                isTraditional = false,
                bileRequirement = 0.002f // %0.2 - Research değerine göre
            }
        };
    }
    
    public static void LoadFromFile(string filePath)
    {
        try
        {
            string json = System.IO.File.ReadAllText(filePath);
            loadedData = JsonUtility.FromJson<EbruData>(json);
            if (loadedData != null)
            {
                loadedData.InitializePresets();
                loadedData.UpdateComputedParameters();
            }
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
    
    /// <summary>
    /// Tüm geleneksel renkleri döndürür
    /// </summary>
    public static List<PaintPhysicsData> GetTraditionalPaints()
    {
        if (loadedData == null) LoadFromResearchDesk();
        return loadedData.paintProperties.FindAll(p => p.isTraditional);
    }
    
    /// <summary>
    /// Tüm modern renkleri döndürür
    /// </summary>
    public static List<PaintPhysicsData> GetModernPaints()
    {
        if (loadedData == null) LoadFromResearchDesk();
        return loadedData.paintProperties.FindAll(p => !p.isTraditional);
    }
    
    /// <summary>
    /// Belirli bir desene göre ön ayarları alır
    /// </summary>
    public static PatternPreset GetPatternPreset(PatternType patternType)
    {
        if (loadedData == null) LoadFromResearchDesk();
        return loadedData.GetPresetForPattern(patternType);
    }
    
    /// <summary>
    /// Belirli bir desene göre sistem ayarlarını yapar
    /// </summary>
    public static void ApplyPatternPreset(PatternType patternType, FluidSolver2D solver, PaintManager paintManager)
    {
        PatternPreset preset = GetPatternPreset(patternType);
        
        if (solver != null)
        {
            solver.SetKitreRatio(preset.recommendedKitreRatio);
            solver.SetBileRatio(preset.recommendedBileRatio);
            solver.SetWaterDepth(preset.recommendedWaterDepth);
            solver.SetTemperature(preset.recommendedTemperature);
        }
        
        if (paintManager != null)
        {
            paintManager.SetBathParameters(
                preset.recommendedKitreRatio,
                preset.recommendedBileRatio,
                preset.recommendedWaterDepth,
                preset.recommendedTemperature
            );
        }
    }
    
    public static void ConfigureFluidSolver(FluidSolver2D solver)
    {
        if (solver == null) return;
        EbruData data = GetData();
        solver.viscosity = data.computedViscosity;
        solver.surfaceTension = data.computedSurfaceTension;
        solver.diffusion = data.computedDiffusionRate;
        solver.timeStep = data.timeStep;
        solver.viscosityCoefficient = data.viscosityCoefficient;
        solver.surfaceTensionCoefficient = data.surfaceTensionCoefficient;
        solver.densityDiff = data.densityDifference;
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
                    isTraditional = paint.isTraditional,
                    bileRequirement = paint.bileRequirement
                });
            }
        }
        return result;
    }
    
    public static List<PaintManager.PaintColor> ConvertToModernPaintManagerColors()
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
                    isTraditional = paint.isTraditional,
                    bileRequirement = paint.bileRequirement
                });
            }
        }
        return result;
    }
    
    public static void ConfigurePaintManager(PaintManager manager)
    {
        if (manager == null) return;
        manager.traditionalColors = ConvertToPaintManagerColors();
        manager.modernColors = ConvertToModernPaintManagerColors();
    }
}
