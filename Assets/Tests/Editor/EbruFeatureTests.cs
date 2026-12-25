#if UNITY_INCLUDE_TESTS
using NUnit.Framework;
using UnityEngine;
using EbruArtGame.Features;

namespace EbruArtGame.Tests
{
    public class EbruFeatureTests
    {
        [Test]
        public void ScoreCalculator_UsesRequestedWeights()
        {
            PatternMetrics metrics = new PatternMetrics
            {
                colorCount = 8,
                patternType = "Cicek",
                coverage = 0.8f,
                symmetry = 0.5f,
                verticalDistribution = 0.5f
            };
            ScoreResult result = ScoreCalculator.Calculate(metrics);
            float expected = result.complexity * 0.40f + result.colorDiversity * 0.20f
                + result.areaUsage * 0.20f + result.symmetry * 0.20f;
            Assert.AreEqual(Mathf.RoundToInt(expected), result.total);
            Assert.AreEqual(80f, result.areaUsage, 0.01f);
            Assert.AreEqual(50f, result.symmetry, 0.01f);
        }

        [Test]
        public void ShopService_PurchasesOnceAndTracksHistory()
        {
            ShopState state = new ShopState();
            ShopItem item = ShopCatalog.Create()[0];
            int startingCoins = state.coins;
            Assert.IsTrue(ShopService.TryPurchase(state, item));
            Assert.IsFalse(ShopService.TryPurchase(state, item));
            Assert.AreEqual(startingCoins - item.price, state.coins);
            Assert.AreEqual(1, state.history.Count);
            Assert.AreEqual(item.id, state.history[0].itemId);
        }

        [Test]
        public void AchievementSystem_UnlocksOnlyOnce()
        {
            PlayerProgress progress = new PlayerProgress();
            progress.patterns.Add("Battal");
            AchievementSystem system = new AchievementSystem();
            Assert.IsTrue(system.Evaluate(progress).Exists(item => item.id == "first_battal"));
            Assert.IsFalse(system.Evaluate(progress).Exists(item => item.id == "first_battal"));
            Assert.AreEqual(1, system.unlocked.FindAll(id => id == "first_battal").Count);
        }

        [Test]
        public void LessonCatalog_HasFourStages()
        {
            Assert.AreEqual(4, LessonCatalog.Create().Count);
            Assert.IsTrue(LessonCatalog.Create().TrueForAll(lesson => lesson.steps.Length >= 3));
        }

        [Test]
        public void Similarity_IdenticalTexturesScoreOneHundred()
        {
            Texture2D texture = new Texture2D(8, 8, TextureFormat.RGBA32, false);
            texture.SetPixels(new Color[64].Fill(Color.red));
            texture.Apply();
            Assert.AreEqual(100f, ScoreCalculator.CalculateSimilarity(texture, texture), 0.01f);
            Object.DestroyImmediate(texture);
        }
    }

    internal static class TestArrayExtensions
    {
        public static T[] Fill<T>(this T[] array, T value)
        {
            for (int i = 0; i < array.Length; i++) array[i] = value;
            return array;
        }
    }
}
#endif
