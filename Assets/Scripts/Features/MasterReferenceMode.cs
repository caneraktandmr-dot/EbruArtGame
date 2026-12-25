using UnityEngine;

namespace EbruArtGame.Features
{
    /// <summary>
    /// Reference-image practice mode with pixel-based similarity.
    /// Reference textures can be supplied by the user; procedural samples are original generated patterns.
    /// </summary>
    [DisallowMultipleComponent]
    public class MasterReferenceMode : MonoBehaviour
    {
        public Texture2D referencePattern;
        public Texture2D currentPattern;
        [Range(0f, 100f)] public float similarity;

        public void SetReference(Texture2D texture)
        {
            referencePattern = texture;
            similarity = 0f;
        }

        public float Compare(Texture2D candidate)
        {
            currentPattern = candidate;
            similarity = ScoreCalculator.CalculateSimilarity(referencePattern, candidate);
            return similarity;
        }

        public float CompareCurrent()
        {
            return Compare(currentPattern);
        }

        public static Texture2D CreateProceduralReference(string patternType, int resolution = 256)
        {
            resolution = Mathf.Clamp(resolution, 32, 2048);
            Texture2D texture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    float u = (float)x / resolution;
                    float v = (float)y / resolution;
                    float wave = Mathf.Sin((u * 8f + v * 3f) * Mathf.PI) * 0.5f + 0.5f;
                    float rings = Mathf.Sin(Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.5f)) * 35f) * 0.5f + 0.5f;
                    float comb = Mathf.Sin((u + v * 0.25f) * 45f) * 0.5f + 0.5f;
                    float value;
                    Color color;
                    switch ((patternType ?? string.Empty).ToLowerInvariant())
                    {
                        case "gelgit":
                            value = wave;
                            color = Color.Lerp(new Color(0.05f, 0.25f, 0.65f), new Color(0.95f, 0.35f, 0.15f), value);
                            break;
                        case "tarakli":
                        case "tarama":
                            value = comb;
                            color = Color.Lerp(new Color(0.1f, 0.45f, 0.35f), new Color(0.95f, 0.85f, 0.2f), value);
                            break;
                        case "cicek":
                        case "çiçek":
                            value = rings;
                            color = Color.Lerp(new Color(0.65f, 0.1f, 0.35f), new Color(0.98f, 0.75f, 0.25f), value);
                            break;
                        default:
                            value = rings * 0.65f + wave * 0.35f;
                            color = Color.Lerp(new Color(0.12f, 0.35f, 0.7f), new Color(0.9f, 0.25f, 0.2f), value);
                            break;
                    }
                    texture.SetPixel(x, y, color);
                }
            }
            texture.Apply();
            return texture;
        }
    }
}
