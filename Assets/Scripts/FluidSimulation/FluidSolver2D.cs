using UnityEngine;

/// <summary>
/// 2D Fluid Solver for Ebru (Marbling) Simulation
/// Based on Stable Fluids method with additions for surface tension, paint behavior,
/// and traditional Ebru physics (kitre, bile/od)
/// 
/// Research-based parameters from traditional Ebru art:
/// - Surface tension: 0.03-0.07 N/m (reduced by kitre)
/// - Viscosity: 1.0-10.0 cP (increased by kitre)
/// - Kitre ratio: 0.5-2% (by weight)
/// - Bile ratio: 0.1-0.5% (by weight)
/// - Water depth: 0.5-2.0 cm
/// - Temperature: 20-25C
/// </summary>
public class FluidSolver2D : MonoBehaviour
{
    [Header("Simulation Settings")]
    public int resolution = 128;
    public float simulationScale = 10f;
    [Range(0.01f, 0.1f)]
    public float timeStep = 0.05f;
    public int solverIterations = 20;
    
    [Header("Water Properties")]
    [Tooltip("Pure water viscosity. Research: 0.001 Pa.s = 1 cP")]
    public float waterViscosity = 0.001f;
    
    [Tooltip("Pure water surface tension. Research: 0.072 N/m, reduced by kitre to 0.03-0.07")]
    public float waterSurfaceTension = 0.072f;
    
    [Tooltip("Water density")]
    public float waterDensity = 1000f;
    
    [Header("Kitre Properties")]
    [Tooltip("Kitre ratio by weight. Research: 0.5-2% = 0.005-0.02")]
    [Range(0f, 0.02f)]
    public float kitreRatio = 0.01f;
    
    [Tooltip("Maximum viscosity from kitre. Research: 1-10 cP")]
    public float maxKitreViscosity = 0.01f;
    
    [Tooltip("Kitre effect on surface tension")]
    public float kitreSurfaceTensionMod = 0.04f;
    
    [Tooltip("Kitre density")]
    public float kitreDensity = 1010f;
    
    [Header("Bile (Oed) Properties")]
    [Tooltip("Bile ratio by weight. Research: 0.1-0.5% = 0.001-0.005")]
    [Range(0f, 0.005f)]
    public float bileRatio = 0.003f;
    
    [Tooltip("Bile non-mixing factor")]
    [Range(0f, 1f)]
    public float bileNonMixingFactor = 0.9f;
    
    [Header("Paint Properties")]
    [Tooltip("Paint viscosity multiplier")]
    public float paintViscosityMultiplier = 1.5f;
    
    [Tooltip("Paint surface tension")]
    public float paintSurfaceTension = 0.05f;
    
    [Tooltip("Paint density relative to water")]
    public float paintDensity = 1.2f;
    
    [Tooltip("Density difference. Research: 0.3 (boya/su)")]
    public float densityDiff = 0.3f;
    
    [Header("Diffusion")]
    [Tooltip("Base diffusion rate. Research: 0.01")]
    public float diffusion = 0.01f;
    
    public float densityDiffusion = 0.0f;
    
    [Header("Bath Settings")]
    [Tooltip("Water depth in meters. Research: 0.005-0.02 m (0.5-2 cm)")]
    [Range(0.005f, 0.02f)]
    public float waterDepth = 0.01f;
    
    [Tooltip("Temperature in Celsius. Research: 20-25C")]
    [Range(20f, 25f)]
    public float temperature = 22f;
    
    [Header("Numerical Coefficients")]
    public float viscosityCoefficient = 0.05f;
    public float surfaceTensionCoefficient = 0.03f;
    
    [Header("Debug")]
    public bool showDebugInfo = false;
    public bool pauseSimulation = false;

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

    private int N => resolution;
    private float dx => simulationScale / N;
    
    private float computedViscosity;
    private float computedSurfaceTension;
    private float temperatureFactor;

    private void Awake()
    {
        InitializeSimulation();
        UpdateComputedParameters();
    }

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

    private void UpdateComputedParameters()
    {
        float kitreFactor = kitreRatio / 0.02f;
        computedViscosity = Mathf.Lerp(waterViscosity, maxKitreViscosity, kitreFactor);
        computedSurfaceTension = Mathf.Lerp(waterSurfaceTension, waterSurfaceTension - kitreSurfaceTensionMod, kitreFactor);
        temperatureFactor = 1f + 0.05f * (temperature - 22f);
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

    public void StepSimulation()
    {
        System.Array.Copy(velocityX, velocityXPrev, velocityX.Length);
        System.Array.Copy(velocityY, velocityYPrev, velocityY.Length);
        System.Array.Copy(density, densityPrev, density.Length);
        System.Array.Copy(paintType, paintTypePrev, paintType.Length);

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

    private void AddExternalForces()
    {
        for (int i = 0; i < N; i++)
        {
            for (int j = 0; j < N; j++)
            {
                velocityY[i, j] += -0.001f * density[i, j] * Time.deltaTime / timeStep;
            }
        }
    }

    private void ApplyViscosity()
    {
        float vis = computedViscosity * viscosityCoefficient;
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
    }

    private void ApplySurfaceTension()
    {
        float tension = computedSurfaceTension * surfaceTensionCoefficient;
        for (int i = 1; i < N - 1; i++)
        {
            for (int j = 1; j < N - 1; j++)
            {
                float curvature = GetCurvature(i, j);
                float forceScale = tension * curvature * density[i, j];
                velocityX[i, j] += -forceScale * (velocityX[i+1, j] - velocityX[i-1, j] +
                                              velocityX[i, j+1] - velocityX[i, j-1]) * 0.5f * Time.deltaTime;
                velocityY[i, j] += -forceScale * (velocityY[i+1, j] - velocityY[i-1, j] +
                                              velocityY[i, j+1] - velocityY[i, j-1]) * 0.5f * Time.deltaTime;
            }
        }
    }

    private float GetCurvature(int i, int j)
    {
        float d2x = velocityX[i+1, j] - 2 * velocityX[i, j] + velocityX[i-1, j];
        float d2y = velocityY[i, j+1] - 2 * velocityY[i, j] + velocityY[i, j-1];
        return Mathf.Sqrt(d2x * d2x + d2y * d2y);
    }

    private void Project()
    {
        for (int i = 1; i < N - 1; i++)
        {
            for (int j = 1; j < N - 1; j++)
            {
                divergence[i, j] = -0.5f * dx / timeStep *
                    ((velocityX[i+1, j] - velocityX[i-1, j]) +
                     (velocityY[i, j+1] - velocityY[i, j-1]));
            }
        }
        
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
        
        for (int i = 1; i < N - 1; i++)
        {
            for (int j = 1; j < N - 1; j++)
            {
                velocityX[i, j] -= 0.5f * timeStep / dx * (pressure[i+1, j] - pressure[i-1, j]);
                velocityY[i, j] -= 0.5f * timeStep / dx * (pressure[i, j+1] - pressure[i, j-1]);
            }
        }
    }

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

    private void ApplyBoundaryConditions()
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

    private void Advection()
    {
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

    private void ApplyDensityDiffusion()
    {
        float diff = diffusion * temperatureFactor;
        for (int i = 1; i < N - 1; i++)
        {
            for (int j = 1; j < N - 1; j++)
            {
                density[i, j] = (densityPrev[i, j] +
                    diff * (densityPrev[i+1, j] + densityPrev[i-1, j] +
                           densityPrev[i, j+1] + densityPrev[i, j-1])) /
                    (1 + 4 * diff);
                
                paintType[i, j] = (paintTypePrev[i, j] +
                    (diff * bileNonMixingFactor) * (paintTypePrev[i+1, j] + paintTypePrev[i-1, j] +
                           paintTypePrev[i, j+1] + paintTypePrev[i, j-1])) /
                    (1 + 4 * diff * bileNonMixingFactor);
            }
        }
    }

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
                    float angle = Random.Range(0f, Mathf.PI * 2f);
                    float speed = amount * 0.1f * falloff;
                    velocityX[i, j] += Mathf.Cos(angle) * speed;
                    velocityY[i, j] += Mathf.Sin(angle) * speed;
                }
            }
        }
        needsTextureUpdate = true;
    }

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

    private Vector2 WorldToGrid(Vector2 worldPos)
    {
        Vector2 localPos = worldPos - (Vector2)transform.position;
        localPos.x = (localPos.x / simulationScale + 0.5f) * N;
        localPos.y = (localPos.y / simulationScale + 0.5f) * N;
        return localPos;
    }

    public float GetDensityAtPosition(Vector2 worldPosition)
    {
        Vector2 gridPos = WorldToGrid(worldPosition);
        int x = Mathf.FloorToInt(gridPos.x);
        int y = Mathf.FloorToInt(gridPos.y);
        if (x >= 0 && x < N && y >= 0 && y < N) return density[x, y];
        return 0f;
    }

    public Vector2 GetVelocityAtPosition(Vector2 worldPosition)
    {
        Vector2 gridPos = WorldToGrid(worldPosition);
        int x = Mathf.FloorToInt(gridPos.x);
        int y = Mathf.FloorToInt(gridPos.y);
        if (x >= 0 && x < N && y >= 0 && y < N) return new Vector2(velocityX[x, y], velocityY[x, y]);
        return Vector2.zero;
    }

    public int GetPaintTypeAtPosition(Vector2 worldPosition)
    {
        Vector2 gridPos = WorldToGrid(worldPosition);
        int x = Mathf.FloorToInt(gridPos.x);
        int y = Mathf.FloorToInt(gridPos.y);
        if (x >= 0 && x < N && y >= 0 && y < N) return Mathf.FloorToInt(paintType[x, y]);
        return 0;
    }

    public void SetKitreRatio(float ratio)
    {
        kitreRatio = Mathf.Clamp(ratio, 0f, 0.02f);
        UpdateComputedParameters();
    }

    public void SetWaterDepth(float depth)
    {
        waterDepth = Mathf.Clamp(depth, 0.005f, 0.02f);
    }

    public void SetBileRatio(float ratio)
    {
        bileRatio = Mathf.Clamp(ratio, 0f, 0.005f);
    }

    public void SetTemperature(float temp)
    {
        temperature = Mathf.Clamp(temp, 20f, 25f);
        UpdateComputedParameters();
    }

    private void UpdateDisplayTexture()
    {
        for (int x = 0; x < N; x++)
        {
            for (int y = 0; y < N; y++)
            {
                float d = Mathf.Clamp01(density[x, y] / paintDensity);
                float intensity = d;
                Color color = new Color(
                    intensity * 0.8f + 0.2f,
                    intensity * 0.3f + 0.2f,
                    intensity * 0.5f + 0.4f
                );
                displayTexture.SetPixel(x, N - 1 - y, color);
            }
        }
        displayTexture.Apply();
    }

    public Texture2D GetDisplayTexture()
    {
        return displayTexture;
    }

    public void ClearSimulation()
    {
        System.Array.Clear(velocityX, 0, velocityX.Length);
        System.Array.Clear(velocityY, 0, velocityY.Length);
        System.Array.Clear(density, 0, density.Length);
        System.Array.Clear(paintType, 0, paintType.Length);
        System.Array.Clear(pressure, 0, pressure.Length);
        needsTextureUpdate = true;
    }

    public int GetResolution() { return N; }
    public float GetComputedViscosity() { return computedViscosity; }
    public float GetComputedSurfaceTension() { return computedSurfaceTension; }
}
