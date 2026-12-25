using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace EbruArtGame.Features
{
    [Serializable]
    public class GalleryState
    {
        public List<ArtworkRecord> artworks = new List<ArtworkRecord>();
    }

    [Serializable]
    public class LessonState
    {
        public List<LessonProgress> rows = new List<LessonProgress>();
    }

    /// <summary>
    /// Connects the gameplay systems to persistent gallery, lesson, score and shop features.
    /// All sharing links are local file links; no artwork is uploaded without a separate integration.
    /// </summary>
    [DisallowMultipleComponent]
    public class EbruFeatureManager : MonoBehaviour
    {
        private const string GalleryKey = "EbruArtGame.Gallery";
        private const string ProgressKey = "EbruArtGame.Progress";
        private const string AchievementsKey = "EbruArtGame.Achievements";
        private const string ShopKey = "EbruArtGame.Shop";
        private const string LessonsKey = "EbruArtGame.Lessons";

        public PaintManager paintManager;
        public PaperTransfer paperTransfer;
        public EbruGameManager gameManager;

        public GalleryState gallery = new GalleryState();
        public PlayerProgress progress = new PlayerProgress();
        public AchievementSystem achievements = new AchievementSystem();
        public ShopState shop = new ShopState();
        public List<LessonProgress> lessonProgress = new List<LessonProgress>();

        public bool challengeActive;
        public bool timeExpired;
        public float timeRemaining;
        public ScoreResult lastChallengeScore;

        public event Action<ScoreResult> TimedChallengeEnded;
        public event Action<List<AchievementDefinition>> AchievementsUnlocked;

        private void Awake()
        {
            if (paintManager == null) paintManager = FindObjectOfType<PaintManager>();
            if (paperTransfer == null) paperTransfer = FindObjectOfType<PaperTransfer>();
            if (gameManager == null) gameManager = FindObjectOfType<EbruGameManager>();
            Load();
            EnsureLessonRows();
        }

        private void Update()
        {
            if (!challengeActive || timeExpired) return;
            timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);
            if (timeRemaining <= 0f)
            {
                timeExpired = true;
                challengeActive = false;
            }
        }

        public void Load()
        {
            gallery = ReadState<GalleryState>(GalleryKey) ?? new GalleryState();
            progress = ReadState<PlayerProgress>(ProgressKey) ?? new PlayerProgress();
            achievements = ReadState<AchievementSystem>(AchievementsKey) ?? new AchievementSystem();
            shop = ReadState<ShopState>(ShopKey) ?? new ShopState();
            LessonState savedLessons = ReadState<LessonState>(LessonsKey);
            lessonProgress = savedLessons != null && savedLessons.rows != null
                ? savedLessons.rows
                : new List<LessonProgress>();
            NormalizeState();
        }

        public void Save()
        {
            NormalizeState();
            PlayerPrefs.SetString(GalleryKey, JsonUtility.ToJson(gallery));
            PlayerPrefs.SetString(ProgressKey, JsonUtility.ToJson(progress));
            PlayerPrefs.SetString(AchievementsKey, JsonUtility.ToJson(achievements));
            PlayerPrefs.SetString(ShopKey, JsonUtility.ToJson(shop));
            PlayerPrefs.SetString(LessonsKey, JsonUtility.ToJson(new LessonState { rows = lessonProgress }));
            PlayerPrefs.Save();
        }

        private static T ReadState<T>(string key) where T : class
        {
            if (!PlayerPrefs.HasKey(key)) return null;
            try
            {
                return JsonUtility.FromJson<T>(PlayerPrefs.GetString(key));
            }
            catch (ArgumentException)
            {
                return null;
            }
        }

        private void NormalizeState()
        {
            if (gallery == null) gallery = new GalleryState();
            if (gallery.artworks == null) gallery.artworks = new List<ArtworkRecord>();
            if (progress == null) progress = new PlayerProgress();
            if (progress.patterns == null) progress.patterns = new List<string>();
            if (progress.colors == null) progress.colors = new List<string>();
            if (achievements == null) achievements = new AchievementSystem();
            if (achievements.unlocked == null) achievements.unlocked = new List<string>();
            if (shop == null) shop = new ShopState();
            if (shop.ownedIds == null) shop.ownedIds = new List<string>();
            if (shop.history == null) shop.history = new List<PurchaseRecord>();
            EnsureLessonRows();
        }

        private void EnsureLessonRows()
        {
            if (lessonProgress == null) lessonProgress = new List<LessonProgress>();
            foreach (LessonDefinition lesson in LessonCatalog.Create())
            {
                if (lessonProgress.Exists(row => row.id == lesson.id)) continue;
                lessonProgress.Add(new LessonProgress { id = lesson.id, currentStep = 0, completed = false });
            }
        }

        public ArtworkRecord RegisterArtwork(Texture2D texture, string artworkName, ArtworkCategory category)
        {
            if (texture == null) throw new ArgumentNullException("texture");
            string folder = Path.Combine(Application.persistentDataPath, "Gallery");
            Directory.CreateDirectory(folder);
            string id = Guid.NewGuid().ToString("N");
            string name = string.IsNullOrWhiteSpace(artworkName) ? "Ebru " + (gallery.artworks.Count + 1) : artworkName.Trim();
            string smallPath = Path.Combine(folder, id + "_1024.png");
            string largePath = Path.Combine(folder, id + "_2048.png");
            SavePng(texture, smallPath, 1024);
            SavePng(texture, largePath, 2048);

            ArtworkRecord record = new ArtworkRecord
            {
                id = id,
                name = name,
                createdUtc = DateTime.UtcNow.ToString("o"),
                category = category,
                favorite = false,
                pngPath = smallPath,
                png2048Path = largePath,
                bath = ReadBath()
            };
            gallery.artworks.Add(record);
            progress.gallerySaved = gallery.artworks.Count;
            Save();
            EvaluateAchievements();
            return record;
        }

        public ArtworkRecord SaveArtwork(Texture2D texture, string artworkName, ArtworkCategory category, string patternType, PatternMetrics metrics)
        {
            ArtworkRecord record = RegisterArtwork(texture, artworkName, category);
            progress.artworksCompleted++;
            progress.gallerySaved = gallery.artworks.Count;
            AddPattern(patternType);
            RecordScore(patternType, metrics);
            Save();
            EvaluateAchievements();
            return record;
        }

        public ScoreResult RecordScore(string patternType, PatternMetrics metrics)
        {
            ScoreResult score = ScoreCalculator.Calculate(metrics);
            AddPattern(patternType);
            progress.highScore = Mathf.Max(progress.highScore, score.total);
            progress.experience += score.total + 10;
            Save();
            EvaluateAchievements();
            return score;
        }

        public void RecordColorUse(string colorName)
        {
            if (string.IsNullOrWhiteSpace(colorName)) return;
            if (!progress.colors.Contains(colorName)) progress.colors.Add(colorName);
            Save();
            EvaluateAchievements();
        }

        public void RecordAkkasePrint()
        {
            progress.akkasePrints++;
            Save();
            EvaluateAchievements();
        }

        private void AddPattern(string patternType)
        {
            if (string.IsNullOrWhiteSpace(patternType)) return;
            if (!progress.patterns.Contains(patternType)) progress.patterns.Add(patternType);
        }

        private BathSnapshot ReadBath()
        {
            if (paintManager == null)
                return new BathSnapshot { kitreRatio = 0.01f, bileRatio = 0.003f, waterDepth = 0.01f, temperature = 22f };
            return new BathSnapshot
            {
                kitreRatio = paintManager.GetKitreRatio(),
                bileRatio = paintManager.GetBileRatio(),
                waterDepth = paintManager.GetWaterDepth(),
                temperature = paintManager.GetTemperature()
            };
        }

        public bool RenameArtwork(string id, string newName)
        {
            ArtworkRecord record = FindArtwork(id);
            if (record == null || string.IsNullOrWhiteSpace(newName)) return false;
            record.name = newName.Trim();
            Save();
            return true;
        }

        public bool ToggleFavorite(string id)
        {
            ArtworkRecord record = FindArtwork(id);
            if (record == null) return false;
            record.favorite = !record.favorite;
            progress.favoriteArtworks = gallery.artworks.FindAll(item => item.favorite).Count;
            Save();
            EvaluateAchievements();
            return record.favorite;
        }

        public bool DeleteArtwork(string id)
        {
            ArtworkRecord record = FindArtwork(id);
            if (record == null) return false;
            DeleteFileIfPresent(record.pngPath);
            DeleteFileIfPresent(record.png2048Path);
            gallery.artworks.Remove(record);
            progress.gallerySaved = gallery.artworks.Count;
            progress.favoriteArtworks = gallery.artworks.FindAll(item => item.favorite).Count;
            Save();
            return true;
        }

        public string GetShareLink(string id)
        {
            ArtworkRecord record = FindArtwork(id);
            if (record == null || string.IsNullOrEmpty(record.pngPath)) return string.Empty;
            return new Uri(record.pngPath).AbsoluteUri;
        }

        public ArtworkRecord FindArtwork(string id)
        {
            return gallery.artworks.Find(item => item.id == id);
        }

        public bool CompleteLessonStep(string lessonId)
        {
            LessonDefinition definition = LessonCatalog.Create().Find(item => item.id == lessonId);
            LessonProgress row = lessonProgress.Find(item => item.id == lessonId);
            if (definition == null || row == null || row.completed) return false;
            row.currentStep = Mathf.Min(row.currentStep + 1, definition.steps.Length);
            if (row.currentStep >= definition.steps.Length)
            {
                row.completed = true;
                progress.lessonsCompleted = lessonProgress.FindAll(item => item.completed).Count;
            }
            Save();
            EvaluateAchievements();
            return row.completed;
        }

        public bool Purchase(string itemId)
        {
            ShopItem item = ShopCatalog.Create().Find(entry => entry.id == itemId);
            if (item == null || !ShopService.TryPurchase(shop, item)) return false;
            progress.shopPurchases = shop.history.Count;
            Save();
            EvaluateAchievements();
            return true;
        }

        public void AddVirtualCurrency(int amount)
        {
            shop.coins = Mathf.Max(0, shop.coins + amount);
            Save();
        }

        public void StartTimedChallenge(int seconds)
        {
            if (seconds != 60 && seconds != 120 && seconds != 180)
                throw new ArgumentOutOfRangeException("seconds", "Choose 60, 120 or 180 seconds.");
            timeRemaining = seconds;
            timeExpired = false;
            challengeActive = true;
            lastChallengeScore = null;
        }

        public ScoreResult EndTimedChallenge(string patternType, PatternMetrics metrics)
        {
            if (!challengeActive && !timeExpired) return null;
            ScoreResult score = RecordScore(patternType, metrics);
            progress.timedChallenges++;
            lastChallengeScore = score;
            challengeActive = false;
            timeExpired = false;
            Save();
            EvaluateAchievements();
            if (TimedChallengeEnded != null) TimedChallengeEnded(score);
            return score;
        }

        public PlayerLevel GetLevel()
        {
            return ProgressRules.GetLevel(progress.experience);
        }

        public List<AchievementDefinition> GetUnlockedAchievements()
        {
            List<AchievementDefinition> result = new List<AchievementDefinition>();
            foreach (AchievementDefinition definition in AchievementCatalog.Create())
                if (achievements.unlocked.Contains(definition.id)) result.Add(definition);
            return result;
        }

        public List<string> GetPatternSuggestions(PatternMetrics metrics)
        {
            return PatternAssistant.SuggestColors(metrics);
        }

        private void EvaluateAchievements()
        {
            List<AchievementDefinition> unlocked = achievements.Evaluate(progress);
            if (unlocked.Count > 0 && AchievementsUnlocked != null) AchievementsUnlocked(unlocked);
        }

        private static void DeleteFileIfPresent(string path)
        {
            if (!string.IsNullOrEmpty(path) && File.Exists(path)) File.Delete(path);
        }

        private static void SavePng(Texture2D source, string path, int resolution)
        {
            RenderTexture temporary = RenderTexture.GetTemporary(resolution, resolution, 0, RenderTextureFormat.ARGB32);
            RenderTexture previous = RenderTexture.active;
            Texture2D copy = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
            try
            {
                Graphics.Blit(source, temporary);
                RenderTexture.active = temporary;
                copy.ReadPixels(new Rect(0f, 0f, resolution, resolution), 0, 0);
                copy.Apply();
                File.WriteAllBytes(path, copy.EncodeToPNG());
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(temporary);
                if (copy != null) Destroy(copy);
            }
        }
    }

    /// <summary>
    /// Deterministic pattern helper. It does not call a model or claim to be ML-Agents.
    /// </summary>
    public static class PatternAssistant
    {
        public static List<string> SuggestColors(PatternMetrics metrics)
        {
            List<string> result = new List<string>();
            if (metrics == null || metrics.colorCount < 3)
            {
                result.Add("Kırmızı");
                result.Add("Mavi");
                result.Add("Sarı");
                return result;
            }
            if (metrics.colorCount < 6) result.Add("Yeşil");
            if (metrics.coverage < 0.45f) result.Add("Turuncu");
            if (metrics.symmetry < 0.55f) result.Add("Mor");
            if (result.Count == 0) result.Add("Turkuaz");
            return result;
        }

        public static string SuggestPattern(PatternMetrics metrics)
        {
            if (metrics == null || metrics.colorCount < 4) return "Battal";
            if (metrics.symmetry < 0.45f) return "Gelgit";
            if (metrics.coverage < 0.35f) return "Tarakli";
            return "Cicek";
        }

        public static List<string> FindMissingAreas(Texture2D texture)
        {
            List<string> result = new List<string>();
            if (texture == null) return result;
            string[] names = { "sol üst", "sağ üst", "sol alt", "sağ alt" };
            for (int region = 0; region < 4; region++)
            {
                int startX = region % 2 == 0 ? 0 : texture.width / 2;
                int startY = region < 2 ? texture.height / 2 : 0;
                int covered = 0;
                int total = 0;
                for (int y = startY; y < startY + texture.height / 2; y += 4)
                {
                    for (int x = startX; x < startX + texture.width / 2; x += 4)
                    {
                        Color color = texture.GetPixel(x, y);
                        total++;
                        if (color.a > 0.05f && (color.r < 0.96f || color.g < 0.96f || color.b < 0.96f)) covered++;
                    }
                }
                if (total > 0 && (float)covered / total < 0.20f) result.Add(names[region]);
            }
            return result;
        }
    }
}
