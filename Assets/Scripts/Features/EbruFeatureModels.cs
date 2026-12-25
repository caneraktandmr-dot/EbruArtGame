using System;
using System.Collections.Generic;
using UnityEngine;

namespace EbruArtGame.Features
{
    public enum ArtworkCategory
    {
        Traditional,
        Modern,
        Experiment
    }

    [Serializable]
    public class BathSnapshot
    {
        public float kitreRatio;
        public float bileRatio;
        public float waterDepth;
        public float temperature;
    }

    [Serializable]
    public class ArtworkRecord
    {
        public string id;
        public string name;
        public string createdUtc;
        public ArtworkCategory category;
        public bool favorite;
        public string pngPath;
        public string png2048Path;
        public BathSnapshot bath;
    }

    [Serializable]
    public class PatternMetrics
    {
        public int colorCount;
        public string patternType = "Battal";
        public float coverage;
        public float symmetry;
        public float verticalDistribution;
    }

    [Serializable]
    public class ScoreResult
    {
        public int total;
        public float complexity;
        public float colorDiversity;
        public float areaUsage;
        public float symmetry;
    }

    public static class ScoreCalculator
    {
        public static ScoreResult Calculate(PatternMetrics metrics)
        {
            if (metrics == null) metrics = new PatternMetrics();

            float colorScore = Mathf.Clamp01((metrics.colorCount - 1) / 7f);
            float patternScore = GetPatternScore(metrics.patternType) / 40f;
            float distribution = Mathf.Clamp01(metrics.verticalDistribution);
            float complexity = Mathf.Clamp01(
                colorScore * 0.45f + patternScore * 0.35f + distribution * 0.20f
            ) * 100f;
            float colors = colorScore * 100f;
            float area = Mathf.Clamp01(metrics.coverage) * 100f;
            float symmetry = Mathf.Clamp01(metrics.symmetry) * 100f;

            return new ScoreResult
            {
                complexity = complexity,
                colorDiversity = colors,
                areaUsage = area,
                symmetry = symmetry,
                total = Mathf.RoundToInt(complexity * 0.40f + colors * 0.20f + area * 0.20f + symmetry * 0.20f)
            };
        }

        public static int GetPatternScore(string patternType)
        {
            switch ((patternType ?? string.Empty).ToLowerInvariant())
            {
                case "battal": return 10;
                case "gelgit": return 20;
                case "tarakli":
                case "taraklı":
                case "tarama": return 30;
                case "cicek":
                case "çiçek": return 40;
                case "serpmeli": return 20;
                default: return 0;
            }
        }

        public static PatternMetrics FromTexture(Texture2D texture, string patternType)
        {
            PatternMetrics metrics = new PatternMetrics
            {
                patternType = patternType,
                colorCount = 0,
                coverage = 0f,
                symmetry = 0f,
                verticalDistribution = 0f
            };
            if (texture == null || texture.width == 0 || texture.height == 0) return metrics;

            HashSet<int> colors = new HashSet<int>();
            int sampled = 0;
            int covered = 0;
            float symmetryTotal = 0f;
            int symmetrySamples = 0;
            float[] bandCoverage = new float[4];
            int[] bandTotals = new int[4];
            int step = Mathf.Max(1, Mathf.Min(texture.width, texture.height) / 64);

            for (int y = 0; y < texture.height; y += step)
            {
                int band = Mathf.Clamp(y * 4 / texture.height, 0, 3);
                for (int x = 0; x < texture.width; x += step)
                {
                    Color color = texture.GetPixel(x, y);
                    sampled++;
                    bandTotals[band]++;
                    int key = (Mathf.RoundToInt(color.r * 15f) << 8)
                        | (Mathf.RoundToInt(color.g * 15f) << 4)
                        | Mathf.RoundToInt(color.b * 15f);
                    colors.Add(key);
                    bool isCovered = color.a > 0.05f && (color.r < 0.96f || color.g < 0.96f || color.b < 0.96f);
                    if (isCovered)
                    {
                        covered++;
                        bandCoverage[band] += 1f;
                    }

                    Color mirror = texture.GetPixel(texture.width - 1 - x, y);
                    symmetryTotal += 1f - (Mathf.Abs(color.r - mirror.r) + Mathf.Abs(color.g - mirror.g) + Mathf.Abs(color.b - mirror.b)) / 3f;
                    symmetrySamples++;
                }
            }

            metrics.colorCount = colors.Count;
            metrics.coverage = sampled == 0 ? 0f : (float)covered / sampled;
            metrics.symmetry = symmetrySamples == 0 ? 0f : Mathf.Clamp01(symmetryTotal / symmetrySamples);
            float min = 1f;
            float max = 0f;
            for (int i = 0; i < 4; i++)
            {
                float value = bandTotals[i] == 0 ? 0f : bandCoverage[i] / bandTotals[i];
                min = Mathf.Min(min, value);
                max = Mathf.Max(max, value);
            }
            metrics.verticalDistribution = max <= 0f ? 0f : Mathf.Clamp01(1f - (max - min));
            return metrics;
        }

        public static float CalculateSimilarity(Texture2D first, Texture2D second)
        {
            if (first == null || second == null) return 0f;
            const int samples = 64;
            float difference = 0f;
            for (int y = 0; y < samples; y++)
            {
                for (int x = 0; x < samples; x++)
                {
                    float u = (x + 0.5f) / samples;
                    float v = (y + 0.5f) / samples;
                    Color a = first.GetPixelBilinear(u, v);
                    Color b = second.GetPixelBilinear(u, v);
                    difference += (Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b)) / 3f;
                }
            }
            return Mathf.Clamp01(1f - difference / (samples * samples)) * 100f;
        }
    }

    public enum PlayerLevel
    {
        Chirak,
        Kalfa,
        Usta,
        EbruZen
    }

    public static class ProgressRules
    {
        public static PlayerLevel GetLevel(int experience)
        {
            if (experience >= 3000) return PlayerLevel.EbruZen;
            if (experience >= 1500) return PlayerLevel.Usta;
            if (experience >= 500) return PlayerLevel.Kalfa;
            return PlayerLevel.Chirak;
        }
    }

    [Serializable]
    public class PlayerProgress
    {
        public int experience;
        public int highScore;
        public int artworksCompleted;
        public int gallerySaved;
        public int timedChallenges;
        public int akkasePrints;
        public int shopPurchases;
        public int lessonsCompleted;
        public int favoriteArtworks;
        public int speedRunArtworks;
        public List<string> patterns = new List<string>();
        public List<string> colors = new List<string>();
    }

    [Serializable]
    public class AchievementDefinition
    {
        public string id;
        public string name;
        public string description;
    }

    public static class AchievementCatalog
    {
        public static List<AchievementDefinition> Create()
        {
            return new List<AchievementDefinition>
            {
                new AchievementDefinition { id = "first_battal", name = "İlk Battal", description = "İlk Battal desenini tamamla" },
                new AchievementDefinition { id = "first_gelgit", name = "İlk Gelgit", description = "İlk Gelgit desenini tamamla" },
                new AchievementDefinition { id = "first_tarakli", name = "İlk Taraklı", description = "İlk Taraklı desenini tamamla" },
                new AchievementDefinition { id = "first_cicek", name = "İlk Çiçek", description = "İlk Çiçek desenini tamamla" },
                new AchievementDefinition { id = "ten_artworks", name = "On Eser", description = "10 eser tamamla" },
                new AchievementDefinition { id = "score_100", name = "Yüzlük Desen", description = "100 puanlık desen yap" },
                new AchievementDefinition { id = "all_colors", name = "Palet Ustası", description = "20 farklı renk kullan" },
                new AchievementDefinition { id = "five_in_five_minutes", name = "Hızlı Atölye", description = "5 dakikada 5 desen tamamla" },
                new AchievementDefinition { id = "first_lesson", name = "İlk Ders", description = "Eğitim modülünü tamamla" },
                new AchievementDefinition { id = "all_lessons", name = "Dört Ders", description = "Tüm dersleri tamamla" },
                new AchievementDefinition { id = "first_favorite", name = "Favori", description = "Bir eseri favorilere ekle" },
                new AchievementDefinition { id = "gallery_ten", name = "Galeri Kurucusu", description = "Galeriye 10 eser kaydet" },
                new AchievementDefinition { id = "shop_first", name = "İlk Alışveriş", description = "Dükkandan bir bileşen al" },
                new AchievementDefinition { id = "shop_five", name = "Atölye Tedariği", description = "Beş bileşen al" },
                new AchievementDefinition { id = "akkase_first", name = "İlk Baskı", description = "İlk akkase baskısını al" },
                new AchievementDefinition { id = "akkase_four", name = "Dört Baskı", description = "Dört akkase baskısı al" },
                new AchievementDefinition { id = "timed_first", name = "Zamanla Yarış", description = "Bir zamanlı meydan okumayı bitir" },
                new AchievementDefinition { id = "timed_three", name = "Zaman Ustası", description = "Üç zamanlı meydan okumayı bitir" },
                new AchievementDefinition { id = "xp_1000", name = "Deneyim Biriktirici", description = "1000 deneyim puanı topla" },
                new AchievementDefinition { id = "zen_level", name = "Ebru Zen", description = "Ebru Zen seviyesine ulaş" }
            };
        }
    }

    [Serializable]
    public class AchievementSystem
    {
        public List<string> unlocked = new List<string>();

        public List<AchievementDefinition> Evaluate(PlayerProgress progress)
        {
            List<AchievementDefinition> result = new List<AchievementDefinition>();
            if (progress == null) return result;
            if (unlocked == null) unlocked = new List<string>();
            List<string> patterns = progress.patterns ?? new List<string>();
            List<string> colors = progress.colors ?? new List<string>();

            foreach (AchievementDefinition definition in AchievementCatalog.Create())
            {
                if (unlocked.Contains(definition.id) || !IsUnlocked(definition.id, progress, patterns, colors)) continue;
                unlocked.Add(definition.id);
                result.Add(definition);
            }
            return result;
        }

        private static bool IsUnlocked(string id, PlayerProgress p, List<string> patterns, List<string> colors)
        {
            switch (id)
            {
                case "first_battal": return patterns.Contains("Battal");
                case "first_gelgit": return patterns.Contains("Gelgit");
                case "first_tarakli": return patterns.Contains("Tarakli") || patterns.Contains("Taraklı") || patterns.Contains("Tarama");
                case "first_cicek": return patterns.Contains("Cicek") || patterns.Contains("Çiçek");
                case "ten_artworks": return p.artworksCompleted >= 10;
                case "score_100": return p.highScore >= 100;
                case "all_colors": return colors.Count >= 20;
                case "five_in_five_minutes": return p.speedRunArtworks >= 5;
                case "first_lesson": return p.lessonsCompleted >= 1;
                case "all_lessons": return p.lessonsCompleted >= 4;
                case "first_favorite": return p.favoriteArtworks >= 1;
                case "gallery_ten": return p.gallerySaved >= 10;
                case "shop_first": return p.shopPurchases >= 1;
                case "shop_five": return p.shopPurchases >= 5;
                case "akkase_first": return p.akkasePrints >= 1;
                case "akkase_four": return p.akkasePrints >= 4;
                case "timed_first": return p.timedChallenges >= 1;
                case "timed_three": return p.timedChallenges >= 3;
                case "xp_1000": return p.experience >= 1000;
                case "zen_level": return ProgressRules.GetLevel(p.experience) == PlayerLevel.EbruZen;
                default: return false;
            }
        }
    }

    public enum ShopCategory
    {
        Color,
        Brush,
        Tray
    }

    [Serializable]
    public class ShopItem
    {
        public string id;
        public string name;
        public ShopCategory category;
        public int price;
        public string colorHex;
        public float brushSize;
        public float traySize;
    }

    [Serializable]
    public class PurchaseRecord
    {
        public string itemId;
        public string itemName;
        public int price;
        public string purchasedUtc;
    }

    [Serializable]
    public class ShopState
    {
        public int coins = 1000;
        public List<string> ownedIds = new List<string>();
        public List<PurchaseRecord> history = new List<PurchaseRecord>();
    }

    public static class ShopCatalog
    {
        public static List<ShopItem> Create()
        {
            List<ShopItem> items = new List<ShopItem>();
            string[] names = { "Altın", "Gümüş", "Neon Pembe", "Neon Yeşil", "Neon Mavi", "Turkuaz", "Lazur", "Mercan", "Hardal", "Zeytin", "Mor", "Fuşya", "Turuncu", "Beyaz", "Siyah", "Gri", "Kırmızı", "Mavi", "Sarı", "Yeşil" };
            string[] hex = { "#FFD700", "#C0C0C0", "#FF2E88", "#39FF14", "#00F0FF", "#40E0D0", "#2E5AAC", "#F08080", "#C29B30", "#6B8E23", "#800080", "#FF00FF", "#FF7F00", "#FFFFFF", "#000000", "#808080", "#FF0000", "#0000FF", "#FFFF00", "#008000" };
            for (int i = 0; i < names.Length; i++)
            {
                items.Add(new ShopItem { id = "color_" + (i + 1), name = names[i], category = ShopCategory.Color, price = 100 + i * 10, colorHex = hex[i] });
            }
            string[] brushes = { "Küçük Fırça", "Orta Fırça", "Büyük Fırça", "İnce Fırça", "Kalın Fırça" };
            float[] sizes = { 0.25f, 0.5f, 1f, 0.15f, 1.5f };
            for (int i = 0; i < brushes.Length; i++)
            {
                items.Add(new ShopItem { id = "brush_" + (i + 1), name = brushes[i], category = ShopCategory.Brush, price = 150 + i * 50, brushSize = sizes[i] });
            }
            string[] trays = { "Küçük Tepsi", "Orta Tepsi", "Büyük Tepsi" };
            float[] traySizes = { 3f, 5f, 8f };
            for (int i = 0; i < trays.Length; i++)
            {
                items.Add(new ShopItem { id = "tray_" + (i + 1), name = trays[i], category = ShopCategory.Tray, price = 250 + i * 150, traySize = traySizes[i] });
            }
            return items;
        }
    }

    public static class ShopService
    {
        public static bool TryPurchase(ShopState state, ShopItem item)
        {
            if (state == null || item == null) return false;
            if (state.ownedIds == null) state.ownedIds = new List<string>();
            if (state.history == null) state.history = new List<PurchaseRecord>();
            if (state.ownedIds.Contains(item.id) || state.coins < item.price) return false;

            state.coins -= item.price;
            state.ownedIds.Add(item.id);
            state.history.Add(new PurchaseRecord
            {
                itemId = item.id,
                itemName = item.name,
                price = item.price,
                purchasedUtc = DateTime.UtcNow.ToString("o")
            });
            return true;
        }
    }

    public enum LessonId
    {
        Battal,
        Gelgit,
        Tarakli,
        Cicek
    }

    [Serializable]
    public class LessonDefinition
    {
        public string id;
        public string title;
        public string description;
        public string[] steps;
    }

    [Serializable]
    public class LessonProgress
    {
        public string id;
        public int currentStep;
        public bool completed;
    }

    public static class LessonCatalog
    {
        public static List<LessonDefinition> Create()
        {
            return new List<LessonDefinition>
            {
                new LessonDefinition { id = "Battal", title = "Battal Ebru", description = "Temel serpme tekniği", steps = new[] { "Kitreli banyoyu hazırla", "Renkleri yüzeye serp", "Deseni kağıda aktar" } },
                new LessonDefinition { id = "Gelgit", title = "Gelgit Ebru", description = "Çizgi çizme tekniği", steps = new[] { "Battal zemin oluştur", "Uç ile dalgalı çizgiler çek", "Kağıda aktar" } },
                new LessonDefinition { id = "Tarakli", title = "Taraklı Ebru", description = "Tarak kullanımı", steps = new[] { "Gelgit zemini hazırla", "Tarakı tek yönde çek", "Ters yönde tekrarla ve aktar" } },
                new LessonDefinition { id = "Cicek", title = "Çiçek Ebru", description = "Motif oluşturma", steps = new[] { "Merkez damlasını bırak", "Halka motifleri oluştur", "Motifleri kağıda aktar" } }
            };
        }
    }
}
