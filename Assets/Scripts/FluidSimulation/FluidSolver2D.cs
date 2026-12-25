using UnityEngine;

/// <summary>
/// 2D Fluid Solver for Ebru (Marbling) Simulation
/// Based on Stable Fluids method with additions for surface tension, paint behavior,
/// and traditional Ebru physics (kitre, bile/od)
/// 
/// ==== ARAŞTIRMA RAPORU PARAMETRELERİ ====
/// 
/// Research-based parameters from traditional Ebru art:
/// - Surface tension: 0.03-0.07 N/m (reduced by kitre)
/// - Viscosity: 1.0-10.0 cP (increased by kitre)
/// - Kitre ratio: 0.5-2% (by weight) = 0.005-0.02
/// - Bile ratio: 0.1-0.5% (by weight) = 0.001-0.005
/// - Water depth: 0.5-2.0 cm = 0.005-0.02 m
/// - Temperature: 20-25°C
/// 
/// Physics Formulas:
/// - Kitre oranı viskoziteye: %0.5 kitre = 1 cP, %2 kitre = 10 cP (doğrusal interpolasyon)
/// - Öd oranı yüzey gerilimine: Öd, yüzey gerilimini düşürür (karışmazlık sağlar)
/// - Sıcaklık diffüzyona: 20°C = minimum, 25°C = maximum diffusion
/// - Kitre oranı diffüzyona: Daha fazla kitre = daha az diffusion
/// 
/// Pattern Presets:
/// - Battal: Yüksek viskozite (5-10 cP), Düşük diffusion (0.001), Surface tension: 0.05 N/m
/// - Gelgit: Orta viskozite (3-5 cP), Surface tension: 0.04 N/m
/// - Taraklı: Orta-Yüksek viskozite (4-8 cP), Surface tension: 0.04-0.06 N/m
/// - Çiçek: Düşük-Orta viskozite (1-3 cP), Çok düşük diffusion (0.0005)
/// </summary>
public class FluidSolver2D : MonoBehaviour
{
    [Header("=== SIMÜLASYON AYARLARI ===")]
    [Tooltip("Çözünürlük. Research: 128x128 (denge noktası)")]
    public int resolution = 128;
    
    [Tooltip("Simülasyon ölçeği")]
    public float simulationScale = 10f;
    
    [Tooltip("Zaman adımı. Research: 0.01-0.1s")]
    [Range(0.01f, 0.1f)]
    public float timeStep = 0.05f;
    
    [Tooltip("Solver iterasyon sayısı")]
    public int solverIterations = 20;
    
    [Header("=== SU BANYOSU ÖZELLİKLERİ ===")]
    [Tooltip("Saf su viskozitesi. Research: 0.001 Pa.s = 1 cP")]
    public float waterViscosity = 0.001f;
    
    [Tooltip("Saf su yüzey gerilimi. Research: 0.072 N/m")]
    public float waterSurfaceTension = 0.072f;
    
    [Tooltip("Su yoğunluğu. Research: 1000 kg/m³")]
    public float waterDensity = 1000f;
    
    [Header("=== KİTRE (Gum Tragacanth) AYARLARI ===")]
    [Tooltip("Kitre oranı (ağırlıkça). Research: 0.5-2% = 0.005-0.02")]
    [Range(0f, 0.02f)]
    public float kitreRatio = 0.01f; // %1.0 (boza kıvamı - önerilen)
    
    [Tooltip("Maksimum kitre viskozitesi. Research: 10 cP = 0.01 Pa.s")]
    public float maxKitreViscosity = 0.01f; // 10 cP
    
    [Tooltip("Minimum kitre viskozitesi. Research: 1 cP = 0.001 Pa.s")]
    public float minKitreViscosity = 0.001f; // 1 cP
    
    [Tooltip("Kitre yoğunluğu")]
    public float kitreDensity = 1010f; // kg/m³
    
    [Tooltip("Kitre yüzey gerilim modifikatörü")]
    public float kitreSurfaceTensionMod = 0.04f;
    
    [Header("=== ÖD (Sığır Safrası) AYARLARI ===")]
    [Tooltip("Öd oranı (ağırlıkça). Research: 0.1-0.5% = 0.001-0.005")]
    [Range(0f, 0.005f)]
    public float bileRatio = 0.003f; // %0.3 (varsayılan)
    
    [Tooltip("Öd karışmazlık faktörü. Research: 0.9")]
    [Range(0f, 1f)]
    public float bileNonMixingFactor = 0.9f;
    
    [Tooltip("Öd yüzey gerilim efekti")]
    public float bileSurfaceTensionEffect = 0.02f; // %0.5 öd = 0.02 N/m düşüş
    
    [Header("=== BOYA ÖZELLİKLERİ ===")]
    [Tooltip("Boya viskozite çarpanı")]
    public float paintViscosityMultiplier = 1.5f;
    
    [Tooltip("Boya yüzey gerilimi")]
    public float paintSurfaceTension = 0.05f;
    
    [Tooltip("Boya yoğunluğu (su = 1.0)")]
    public float paintDensity = 1.2f;
    
    [Header("=== DIFFÜZYON AYARLARI ===")]
    [Tooltip("Temel diffüzyon oranı. Research: 0.001-0.1")]
    public float diffusion = 0.01f;
    
    [Tooltip("Yoğunluk diffüzyonu")]
    public float densityDiffusion = 0.0f;
    
    [Header("=== BATH AYARLARI ===")]
    [Tooltip("Su derinliği (metre). Research: 0.5-2.0 cm = 0.005-0.02 m")]
    [Range(0.005f, 0.02f)]
    public float waterDepth = 0.01f; // 1.0 cm (önerilen)
    
    [Tooltip("Sıcaklık (°C). Research: 20-25°C optimal")]
    [Range(20f, 25f)]
    public float temperature = 22f;
    
    [Header("=== SAYISAL KATSAYICILAR ===")]
    [Tooltip("Viskozite katsayısı. Research: 0.01-0.1")]
    [Range(0.01f, 0.1f)]
    public float viscosityCoefficient = 0.05f;
    
    [Tooltip("Yüzey gerilim katsayısı. Research: 0.01-0.1")]
    [Range(0.01f, 0.1f)]
    public float surfaceTensionCoefficient = 0.03f;
    
    [Tooltip("Yoğunluk farkı. Research: 0.1-0.5 (boya/su)")]
    [Range(0.1f, 0.5f)]
    public float densityDiff = 0.3f;
    
    [Header("=== DEBUG ===")]
    public bool showDebugInfo = false;
    public bool pauseSimulation = false;

    // Private fields for fluid simulation
    private float[,] velocityX;
    private float[,] velocityY;
    private float[,] velocityXPrev;
    private float[,] velocityYPrev;
    private float[,] density;
    private float[,] densityPrev;
    private float[,] paintType;
    private float[,] paintTypePrev;
    private float[,] pressure;
    private float[,] divergence;
    private float[,] curl;

    private Texture2D displayTexture;
    private bool needsTextureUpdate = true;

    // Computed parameters (hesaplanan değerler)
    private float computedViscosity;
    private float computedSurfaceTension;
    private float computedDiffusionRate;
    private float temperatureFactor;
    private float depthFactor;

    private int N => resolution;
    private float dx => simulationScale / N;
    
    // Public properties for computed values
    public float ComputedViscosity => computedViscosity;
    public float ComputedSurfaceTension => computedSurfaceTension;
    public float ComputedDiffusionRate => computedDiffusionRate;

    public float viscosity
    {
        get { return computedViscosity; }
        set { computedViscosity = value; }
    }

    public float surfaceTension
    {
        get { return computedSurfaceTension; }
        set { computedSurfaceTension = value; }
    }

    private void Awake()
    {
        InitializeSimulation();
        UpdateComputedParameters();
    }

    /// <summary>
    /// Simülasyonu başlatır
    /// </summary>
    private void InitializeSimulation()
    {
        velocityX = new float[N, N];
        velocityY = new float[N, N];
        velocityXPrev = new float[N, N];
        velocityYPrev = new float[N, N];
        density = new float[N, N];
        densityPrev = new float[N, N];
        paintType = new float[N, N];
        paintTypePrev = new float[N, N];
        pressure = new float[N, N];
        divergence = new float[N, N];
        curl = new float[N, N];
        
        displayTexture = new Texture2D(N, N, TextureFormat.RGBA32, false);
        displayTexture.filterMode = FilterMode.Bilinear;
        displayTexture.wrapMode = TextureWrapMode.Clamp;
        
        System.Array.Clear(velocityX, 0, velocityX.Length);
        System.Array.Clear(velocityY, 0, velocityY.Length);
        System.Array.Clear(density, 0, density.Length);
        System.Array.Clear(paintType, 0, paintType.Length);
    }

    /// <summary>
    /// Kitre oranını viskoziteye çevir
    /// Research: %0.5 kitre = 1 cP, %2 kitre = 10 cP
    /// </summary>
    private float CalculateViscosityFromKitre(float kitreRatio)
    {
        // Kitre oranını yüzdeye çevir
        float kitrePercentage = kitreRatio * 100f; // 0.005-0.02 -> 0.5-2%
        
        // Doğrusal interpolasyon: 0.5% = 1 cP, 2% = 10 cP
        // Formula: viscosity = min + (max - min) * (percentage - minPct) / (maxPct - minPct)
        float normalized = Mathf.InverseLerp(0.5f, 2f, kitrePercentage);
        float viscosity_cP = Mathf.Lerp(1f, 10f, normalized);
        
        // cP'den Pa.s'e çevir (1 cP = 0.001 Pa.s)
        return viscosity_cP * 0.001f;
    }

    /// <summary>
    /// Öd ve kitre etkisiyle yüzey gerilimini hesapla
    /// Research: Standart su = 0.072 N/m, Kitreli su = 0.03-0.07 N/m, Öd = düşürür
    /// </summary>
    private float CalculateSurfaceTension(float kitreRatio, float bileRatio)
    {
        // Kitre etkisi: %0.5 kitre -> 0.07 N/m, %2 kitre -> 0.03 N/m
        float kitrePercentage = kitreRatio * 100f;
        float kitreSurfaceMod = Mathf.Lerp(0.07f, 0.03f, Mathf.InverseLerp(0.5f, 2f, kitrePercentage));
        
        // Öd etkisi: %0.1 öd -> 0.0 N/m düşüş, %0.5 öd -> 0.02 N/m düşüş
        float bilePercentage = bileRatio * 100f;
        float bileSurfaceMod = Mathf.Lerp(0f, 0.02f, Mathf.InverseLerp(0.1f, 0.5f, bilePercentage));
        
        // Son hesap: Standart su - kitre etkisi - öd etkisi
        float surfaceTension = waterSurfaceTension - kitreSurfaceMod - bileSurfaceMod;
        
        // Minimum sınırla
        return Mathf.Max(surfaceTension, 0.03f);
    }

    /// <summary>
    /// Sıcaklık etkisiyle diffüzyon oranını hesapla
    /// Research: 20°C = minimum, 25°C = maximum, Kitre arttıkça diffusion azalır
    /// </summary>
    private float CalculateDiffusionRate(float temperature, float kitreRatio)
    {
        // Sıcaklık normalizasyonu: 20°C = 0, 25°C = 1
        float tempNormalized = Mathf.InverseLerp(20f, 25f, temperature);
        
        // Sıcaklığa göre diffüzyon: 20°C = 0.001, 25°C = 0.01
        float tempDiffusion = Mathf.Lerp(0.001f, 0.01f, tempNormalized);
        
        // Kitre etkisi: %0.5 kitre = maksimum diffusion, %2 kitre = minimum diffusion
        // Kitre arttıkça diffusion %50 azalır
        float kitrePercentage = kitreRatio * 100f;
        float kitreDiffusionFactor = Mathf.Lerp(1f, 0.5f, Mathf.InverseLerp(0.5f, 2f, kitrePercentage));
        
        return tempDiffusion * kitreDiffusionFactor * diffusion;
    }

    /// <summary>
    /// Tüm hesaplanan parametreleri günceller
    /// </summary>
    public void UpdateComputedParameters()
    {
        // Kitre oranını viskoziteye çevir
        computedViscosity = CalculateViscosityFromKitre(kitreRatio);
        
        // Öd ve kitre etkisiyle yüzey gerilimini hesapla
        computedSurfaceTension = CalculateSurfaceTension(kitreRatio, bileRatio);
        
        // Sıcaklık ve kitre etkisiyle diffüzyon oranını hesapla
        computedDiffusionRate = CalculateDiffusionRate(temperature, kitreRatio);
        
        // Sıcaklık faktörü (hızlandırma/yalıtım)
        temperatureFactor = 1f + 0.05f * (temperature - 22f);
        
        // Derinlik faktörü (su derinliğine göre yavaşlatma)
        depthFactor = Mathf.Lerp(1.2f, 0.8f, Mathf.InverseLerp(0.005f, 0.02f, waterDepth));
    }

    /// <summary>
    /// Belirli bir desene göre parametreleri ayarlar
    /// </summary>
    public void ApplyPatternPreset(PatternPreset preset)
    {
        if (preset == null) return;
        
        kitreRatio = preset.recommendedKitreRatio;
        bileRatio = preset.recommendedBileRatio;
        waterDepth = preset.recommendedWaterDepth;
        temperature = preset.recommendedTemperature;
        
        UpdateComputedParameters();
    }

    private void Update()
    {
        if (pauseSimulation) return;
        StepSimulation();
        if (needsTextureUpdate)
        {
            UpdateDisplayTexture();
            needsTextureUpdate = false;
        }
    }

    /// <summary>
    /// Simülasyonu bir adım ilerletir
    /// </summary>
    public void StepSimulation()
    {
        // Önceki durumları kaydet
        System.Array.Copy(velocityX, velocityXPrev, velocityX.Length);
        System.Array.Copy(velocityY, velocityYPrev, velocityY.Length);
        System.Array.Copy(density, densityPrev, density.Length);
        System.Array.Copy(paintType, paintTypePrev, paintType.Length);

        // Fizik adımları
        AddExternalForces();
        ApplyViscosity();
        ApplySurfaceTension();
        Project();
        ApplyBoundaryConditions();
        Advection();
        ApplyDensityDiffusion();
        ApplyBoundaryConditions();

        needsTextureUpdate = true;
    }

    /// <summary>
    /// Dış kuvvetleri ekler (yerçekimi, vs.)
    /// </summary>
    private void AddExternalForces()
    {
        for (int i = 0; i < N; i++)
        {
            for (int j = 0; j < N; j++)
            {
                // Yerçekimi etkisi (boyalar batıyorsa)
                velocityY[i, j] += -0.001f * density[i, j] * Time.deltaTime / timeStep * depthFactor;
            }
        }
    }

    /// <summary>
    /// Viskoziteyi uygular (Stable Fluids method)
    /// </summary>
    private void ApplyViscosity()
    {
        float vis = computedViscosity * viscosityCoefficient * depthFactor;
        
        for (int iter = 0; iter < solverIterations; iter++)
        {
            for (int i = 1; i < N - 1; i++)
            {
                for (int j = 1; j < N - 1; j++)
                {
                    velocityX[i, j] = (velocityXPrev[i, j] +
                        vis * (velocityXPrev[i+1, j] + velocityXPrev[i-1, j] +
                               velocityXPrev[i, j+1] + velocityXPrev[i, j-1])) /
                        (1 + 4 * vis);
                    velocityY[i, j] = (velocityYPrev[i, j] +
                        vis * (velocityYPrev[i+1, j] + velocityYPrev[i-1, j] +
                               velocityYPrev[i, j+1] + velocityYPrev[i, j-1])) /
                        (1 + 4 * vis);
                }
            }
            ApplyVelocityBoundaryConditions();
        }
    }

    /// <summary>
    /// Yüzey gerilimini uygular
    /// </summary>
    private void ApplySurfaceTension()
    {
        float tension = computedSurfaceTension * surfaceTensionCoefficient;
        
        for (int i = 1; i < N - 1; i++)
        {
            for (int j = 1; j < N - 1; j++)
            {
                // Eğriliği hesapla (curvature)
                float curvature = GetCurvature(i, j);
                
                // Yüzey gerilim kuvvetini hesapla
                // F = tension * curvature * density
                float forceScale = tension * curvature * density[i, j];
                
                // Kuvveti uygula
                velocityX[i, j] += -forceScale * (velocityX[i+1, j] - velocityX[i-1, j] +
                                              velocityX[i, j+1] - velocityX[i, j-1]) * 0.5f * Time.deltaTime;
                velocityY[i, j] += -forceScale * (velocityY[i+1, j] - velocityY[i-1, j] +
                                              velocityY[i, j+1] - velocityY[i, j-1]) * 0.5f * Time.deltaTime;
            }
        }
    }

    /// <summary>
    /// Eğriliği hesaplar (curvature calculation)
    /// </summary>
    private float GetCurvature(int i, int j)
    {
        // İkinci türevleri hesapla
        float d2x = velocityX[i+1, j] - 2 * velocityX[i, j] + velocityX[i-1, j];
        float d2y = velocityY[i, j+1] - 2 * velocityY[i, j] + velocityY[i, j-1];
        
        // Eğrilik (curvature) = sqrt(d2x² + d2y²)
        return Mathf.Sqrt(d2x * d2x + d2y * d2y);
    }

    /// <summary>
    /// Basınç projeksiyonunu uygular (divergence-free velocity field)
    /// </summary>
    private void Project()
    {
        // Divergence hesapla
        for (int i = 1; i < N - 1; i++)
        {
            for (int j = 1; j < N - 1; j++)
            {
                divergence[i, j] = -0.5f * dx / timeStep *
                    ((velocityX[i+1, j] - velocityX[i-1, j]) +
                     (velocityY[i, j+1] - velocityY[i, j-1]));
            }
        }
        
        // Basınç hesapla (Poisson equation)
        for (int iter = 0; iter < solverIterations; iter++)
        {
            for (int i = 1; i < N - 1; i++)
            {
                for (int j = 1; j < N - 1; j++)
                {
                    pressure[i, j] = (divergence[i, j] +
                        pressure[i+1, j] + pressure[i-1, j] +
                        pressure[i, j+1] + pressure[i, j-1]) / 4f;
                }
            }
            ApplyPressureBoundaryConditions();
        }
        
        // Basıncı velocity'e uygula
        for (int i = 1; i < N - 1; i++)
        {
            for (int j = 1; j < N - 1; j++)
            {
                velocityX[i, j] -= 0.5f * timeStep / dx * (pressure[i+1, j] - pressure[i-1, j]);
                velocityY[i, j] -= 0.5f * timeStep / dx * (pressure[i, j+1] - pressure[i, j-1]);
            }
        }
    }

    /// <summary>
    /// Basınç sınır koşullarını uygular
    /// </summary>
    private void ApplyPressureBoundaryConditions()
    {
        for (int i = 0; i < N; i++)
        {
            pressure[i, 0] = pressure[i, 1];
            pressure[i, N-1] = pressure[i, N-2];
        }
        for (int j = 0; j < N; j++)
        {
            pressure[0, j] = pressure[1, j];
            pressure[N-1, j] = pressure[N-2, j];
        }
    }

    /// <summary>
    /// Hız sınır koşullarını uygular
    /// </summary>
    private void ApplyVelocityBoundaryConditions()
    {
        for (int i = 0; i < N; i++)
        {
            velocityX[i, 0] = -velocityX[i, 1];
            velocityX[i, N-1] = -velocityX[i, N-2];
            velocityY[i, 0] = -velocityY[i, 1];
            velocityY[i, N-1] = -velocityY[i, N-2];
        }
        for (int j = 0; j < N; j++)
        {
            velocityX[0, j] = -velocityX[1, j];
            velocityX[N-1, j] = -velocityX[N-2, j];
            velocityY[0, j] = -velocityY[1, j];
            velocityY[N-1, j] = -velocityY[N-2, j];
        }
    }

    /// <summary>
    /// Tüm sınır koşullarını uygular
    /// </summary>
    private void ApplyBoundaryConditions()
    {
        ApplyVelocityBoundaryConditions();
        
        for (int i = 0; i < N; i++)
        {
            density[i, 0] = density[i, 1];
            density[i, N-1] = density[i, N-2];
            paintType[i, 0] = paintType[i, 1];
            paintType[i, N-1] = paintType[i, N-2];
        }
        for (int j = 0; j < N; j++)
        {
            density[0, j] = density[1, j];
            density[N-1, j] = density[N-2, j];
            paintType[0, j] = paintType[1, j];
            paintType[N-1, j] = paintType[N-2, j];
        }
    }

    /// <summary>
    /// Adveksiyon (taşıma) uygular
    /// </summary>
    private void Advection()
    {
        // Hız alanını taşı
        for (int i = 1; i < N - 1; i++)
        {
            for (int j = 1; j < N - 1; j++)
            {
                float x = i - timeStep * N / simulationScale * velocityX[i, j];
                float y = j - timeStep * N / simulationScale * velocityY[i, j];
                x = Mathf.Clamp(x, 0.5f, N - 1.5f);
                y = Mathf.Clamp(y, 0.5f, N - 1.5f);
                int i0 = Mathf.FloorToInt(x);
                int j0 = Mathf.FloorToInt(y);
                float s1 = x - i0;
                float s0 = 1 - s1;
                float t1 = y - j0;
                float t0 = 1 - t1;
                
                velocityX[i, j] =
                    s0 * (t0 * velocityXPrev[i0, j0] + t1 * velocityXPrev[i0, j0+1]) +
                    s1 * (t0 * velocityXPrev[i0+1, j0] + t1 * velocityXPrev[i0+1, j0+1]);
                velocityY[i, j] =
                    s0 * (t0 * velocityYPrev[i0, j0] + t1 * velocityYPrev[i0, j0+1]) +
                    s1 * (t0 * velocityYPrev[i0+1, j0] + t1 * velocityYPrev[i0+1, j0+1]);
            }
        }
        
        // Yoğunluğu ve boya tipini taşı
        for (int i = 1; i < N - 1; i++)
        {
            for (int j = 1; j < N - 1; j++)
            {
                float x = i - timeStep * N / simulationScale * velocityX[i, j];
                float y = j - timeStep * N / simulationScale * velocityY[i, j];
                x = Mathf.Clamp(x, 0.5f, N - 1.5f);
                y = Mathf.Clamp(y, 0.5f, N - 1.5f);
                int i0 = Mathf.FloorToInt(x);
                int j0 = Mathf.FloorToInt(y);
                float s1 = x - i0;
                float s0 = 1 - s1;
                float t1 = y - j0;
                float t0 = 1 - t1;
                
                density[i, j] =
                    s0 * (t0 * densityPrev[i0, j0] + t1 * densityPrev[i0, j0+1]) +
                    s1 * (t0 * densityPrev[i0+1, j0] + t1 * densityPrev[i0+1, j0+1]);
                paintType[i, j] =
                    s0 * (t0 * paintTypePrev[i0, j0] + t1 * paintTypePrev[i0, j0+1]) +
                    s1 * (t0 * paintTypePrev[i0+1, j0] + t1 * paintTypePrev[i0+1, j0+1]);
            }
        }
    }

    /// <summary>
    /// Yoğunluk diffüzyonunu uygular
    /// </summary>
    private void ApplyDensityDiffusion()
    {
        float diff = computedDiffusionRate * temperatureFactor * bileNonMixingFactor;
        
        for (int i = 1; i < N - 1; i++)
        {
            for (int j = 1; j < N - 1; j++)
            {
                // Yoğunluk diffüzyonu
                density[i, j] = (densityPrev[i, j] +
                    diff * (densityPrev[i+1, j] + densityPrev[i-1, j] +
                           densityPrev[i, j+1] + densityPrev[i, j-1])) /
                    (1 + 4 * diff);
                
                // Boya tipi diffüzyonu (karışmazlık faktörü ile)
                // Öd sayesinde boyalar karışmaz
                paintType[i, j] = (paintTypePrev[i, j] +
                    (diff * bileNonMixingFactor) * (paintTypePrev[i+1, j] + paintTypePrev[i-1, j] +
                           paintTypePrev[i, j+1] + paintTypePrev[i, j-1])) /
                    (1 + 4 * diff * bileNonMixingFactor);
            }
        }
    }

    /// <summary>
    /// Boya ekler
    /// </summary>
    public void AddPaint(Vector2 worldPosition, Color paintColor, float amount = 1f, float radius = 0.1f, int paintTypeId = 0)
    {
        Vector2 gridPos = WorldToGrid(worldPosition);
        int centerX = Mathf.FloorToInt(gridPos.x);
        int centerY = Mathf.FloorToInt(gridPos.y);
        int radiusGrid = Mathf.Max(1, Mathf.FloorToInt(radius * N / simulationScale));
        
        for (int i = Mathf.Max(0, centerX - radiusGrid); i <= Mathf.Min(N-1, centerX + radiusGrid); i++)
        {
            for (int j = Mathf.Max(0, centerY - radiusGrid); j <= Mathf.Min(N-1, centerY + radiusGrid); j++)
            {
                float dist = Mathf.Sqrt(Mathf.Pow(i - centerX, 2) + Mathf.Pow(j - centerY, 2));
                if (dist <= radiusGrid)
                {
                    float falloff = 1 - (dist / radiusGrid);
                    density[i, j] += amount * falloff * paintDensity;
                    paintType[i, j] = paintTypeId;
                    
                    // Boya eklenirken hafif bir dağılım efekti
                    float angle = Random.Range(0f, Mathf.PI * 2f);
                    float speed = amount * 0.1f * falloff;
                    velocityX[i, j] += Mathf.Cos(angle) * speed;
                    velocityY[i, j] += Mathf.Sin(angle) * speed;
                }
            }
        }
        needsTextureUpdate = true;
    }

    /// <summary>
    /// Kuvvet ekler (fırça sürükleme, vs.)
    /// </summary>
    public void AddForce(Vector2 worldPosition, Vector2 force, float radius = 0.1f)
    {
        Vector2 gridPos = WorldToGrid(worldPosition);
        int centerX = Mathf.FloorToInt(gridPos.x);
        int centerY = Mathf.FloorToInt(gridPos.y);
        int radiusGrid = Mathf.Max(1, Mathf.FloorToInt(radius * N / simulationScale));
        Vector2 gridForce = new Vector2(force.x * timeStep * N / simulationScale, force.y * timeStep * N / simulationScale);
        
        for (int i = Mathf.Max(0, centerX - radiusGrid); i <= Mathf.Min(N-1, centerX + radiusGrid); i++)
        {
            for (int j = Mathf.Max(0, centerY - radiusGrid); j <= Mathf.Min(N-1, centerY + radiusGrid); j++)
            {
                float dist = Mathf.Sqrt(Mathf.Pow(i - centerX, 2) + Mathf.Pow(j - centerY, 2));
                if (dist <= radiusGrid)
                {
                    float falloff = 1 - (dist / radiusGrid);
                    velocityX[i, j] += gridForce.x * falloff;
                    velocityY[i, j] += gridForce.y * falloff;
                }
            }
        }
        needsTextureUpdate = true;
    }

    /// <summary>
    /// Dünya koordinatını grid koordinatına çevirir
    /// </summary>
    private Vector2 WorldToGrid(Vector2 worldPos)
    {
        Vector2 localPos = worldPos - (Vector2)transform.position;
        localPos.x = (localPos.x / simulationScale + 0.5f) * N;
        localPos.y = (localPos.y / simulationScale + 0.5f) * N;
        return localPos;
    }

    /// <summary>
    /// Belirli bir konumdaki yoğunluğu döndürür
    /// </summary>
    public float GetDensityAtPosition(Vector2 worldPosition)
    {
        Vector2 gridPos = WorldToGrid(worldPosition);
        int x = Mathf.FloorToInt(gridPos.x);
        int y = Mathf.FloorToInt(gridPos.y);
        if (x >= 0 && x < N && y >= 0 && y < N) return density[x, y];
        return 0f;
    }

    /// <summary>
    /// Belirli bir konumdaki hızı döndürür
    /// </summary>
    public Vector2 GetVelocityAtPosition(Vector2 worldPosition)
    {
        Vector2 gridPos = WorldToGrid(worldPosition);
        int x = Mathf.FloorToInt(gridPos.x);
        int y = Mathf.FloorToInt(gridPos.y);
        if (x >= 0 && x < N && y >= 0 && y < N) return new Vector2(velocityX[x, y], velocityY[x, y]);
        return Vector2.zero;
    }

    /// <summary>
    /// Belirli bir konumdaki boya tipini döndürür
    /// </summary>
    public int GetPaintTypeAtPosition(Vector2 worldPosition)
    {
        Vector2 gridPos = WorldToGrid(worldPosition);
        int x = Mathf.FloorToInt(gridPos.x);
        int y = Mathf.FloorToInt(gridPos.y);
        if (x >= 0 && x < N && y >= 0 && y < N) return Mathf.FloorToInt(paintType[x, y]);
        return 0;
    }

    /// <summary>
    /// Kitre oranını ayarlar
    /// </summary>
    public void SetKitreRatio(float ratio)
    {
        kitreRatio = Mathf.Clamp(ratio, 0f, 0.02f);
        UpdateComputedParameters();
    }

    /// <summary>
    /// Öd oranını ayarlar
    /// </summary>
    public void SetBileRatio(float ratio)
    {
        bileRatio = Mathf.Clamp(ratio, 0f, 0.005f);
        UpdateComputedParameters();
    }

    /// <summary>
    /// Su derinliğini ayarlar
    /// </summary>
    public void SetWaterDepth(float depth)
    {
        waterDepth = Mathf.Clamp(depth, 0.005f, 0.02f);
        UpdateComputedParameters();
    }

    /// <summary>
    /// Sıcaklığı ayarlar
    /// </summary>
    public void SetTemperature(float temp)
    {
        temperature = Mathf.Clamp(temp, 20f, 25f);
        UpdateComputedParameters();
    }

    /// <summary>
    /// Display texture'ını günceller
    /// </summary>
    private void UpdateDisplayTexture()
    {
        for (int x = 0; x < N; x++)
        {
            for (int y = 0; y < N; y++)
            {
                // Yoğunluğu normalize et
                float d = Mathf.Clamp01(density[x, y] / paintDensity);
                
                // Boya tipine göre renk belirle
                int type = Mathf.FloorToInt(paintType[x, y]);
                Color baseColor = GetColorForPaintType(type);
                
                // Yoğunluğa göre transparency ayarla
                Color finalColor = new Color(
                    baseColor.r * d + (1 - baseColor.r) * (1 - d) * 0.5f,
                    baseColor.g * d + (1 - baseColor.g) * (1 - d) * 0.5f,
                    baseColor.b * d + (1 - baseColor.b) * (1 - d) * 0.5f,
                    d
                );
                
                displayTexture.SetPixel(x, N - 1 - y, finalColor);
            }
        }
        displayTexture.Apply();
    }

    /// <summary>
    /// Boya tipine göre renk döndürür
    /// </summary>
    private Color GetColorForPaintType(int type)
    {
        // Önceden tanımlı renkler
        Color[] colors = new Color[]
        {
            new Color(0.85f, 0.15f, 0.15f), // Kırmızı
            new Color(0.15f, 0.35f, 0.85f), // Mavi
            new Color(0.95f, 0.85f, 0.15f), // Sarı
            new Color(0.15f, 0.65f, 0.35f), // Yeşil
            new Color(0.10f, 0.10f, 0.10f), // Siyah
            new Color(0.95f, 0.95f, 0.95f), // Beyaz
            new Color(0.95f, 0.5f, 0.75f),  // Pembe
            new Color(0.65f, 0.15f, 0.85f), // Mor
            new Color(0.95f, 0.55f, 0.15f), // Turuncu
            new Color(0.45f, 0.45f, 0.45f)  // Gri
        };
        
        if (type >= 0 && type < colors.Length)
            return colors[type];
        
        // Varsayılan renk
        return Color.white;
    }

    /// <summary>
    /// Display texture'ını döndürür
    /// </summary>
    public Texture2D GetDisplayTexture()
    {
        return displayTexture;
    }

    /// <summary>
    /// Simülasyonu temizler
    /// </summary>
    public void ClearSimulation()
    {
        System.Array.Clear(velocityX, 0, velocityX.Length);
        System.Array.Clear(velocityY, 0, velocityY.Length);
        System.Array.Clear(density, 0, density.Length);
        System.Array.Clear(paintType, 0, paintType.Length);
        System.Array.Clear(pressure, 0, pressure.Length);
        needsTextureUpdate = true;
    }

    /// <summary>
    /// Çözünürlüğü döndürür
    /// </summary>
    public int GetResolution() { return N; }

    /// <summary>
    /// Hesaplanan viskoziteyi döndürür
    /// </summary>
    public float GetComputedViscosity() { return computedViscosity; }

    /// <summary>
    /// Hesaplanan yüzey gerilimini döndürür
    /// </summary>
    public float GetComputedSurfaceTension() { return computedSurfaceTension; }

    /// <summary>
    /// Hesaplanan diffüzyon oranını döndürür
    /// </summary>
    public float GetComputedDiffusionRate() { return computedDiffusionRate; }
}
