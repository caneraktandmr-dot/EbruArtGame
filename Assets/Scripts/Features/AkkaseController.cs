using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EbruArtGame.Features
{
    /// <summary>
    /// Simulates repeated paper prints from the existing PaperTransfer capture.
    /// Gum Arabic is represented as a transfer-strength setting, not a chemistry simulation.
    /// </summary>
    [DisallowMultipleComponent]
    public class AkkaseController : MonoBehaviour
    {
        [Range(2, 4)] public int printCount = 2;
        [Range(0f, 1f)] public float gumArabicAmount = 0.5f;
        public PaperTransfer paperTransfer;
        public EbruFeatureManager featureManager;

        public readonly List<Texture2D> prints = new List<Texture2D>();
        public int completedPrints { get; private set; }
        public event Action<int> PrintCompleted;

        private Coroutine runningRoutine;

        private void Awake()
        {
            if (paperTransfer == null) paperTransfer = FindObjectOfType<PaperTransfer>();
            if (featureManager == null) featureManager = FindObjectOfType<EbruFeatureManager>();
        }

        public void StartAkkase()
        {
            if (runningRoutine != null || paperTransfer == null) return;
            runningRoutine = StartCoroutine(RunPrints());
        }

        public void StopAkkase()
        {
            if (runningRoutine == null) return;
            StopCoroutine(runningRoutine);
            runningRoutine = null;
        }

        private IEnumerator RunPrints()
        {
            completedPrints = 0;
            prints.Clear();
            for (int i = 0; i < printCount; i++)
            {
                paperTransfer.ResetPaper();
                paperTransfer.StartTransfer();
                float elapsed = 0f;
                while (paperTransfer.GetCapturedPattern() == null && elapsed < 15f)
                {
                    elapsed += Time.deltaTime;
                    yield return null;
                }

                Texture2D captured = paperTransfer.GetCapturedPattern();
                if (captured != null)
                {
                    Texture2D print = CreatePrint(captured, gumArabicAmount, i);
                    prints.Add(print);
                    completedPrints++;
                    if (featureManager != null) featureManager.RecordAkkasePrint();
                    if (PrintCompleted != null) PrintCompleted(completedPrints);
                }
                yield return new WaitForSeconds(0.25f);
            }
            runningRoutine = null;
        }

        public static Texture2D CreatePrint(Texture2D source, float transferStrength, int printIndex)
        {
            if (source == null) throw new ArgumentNullException("source");
            Texture2D result = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
            Color[] pixels = source.GetPixels();
            float strength = Mathf.Clamp01(transferStrength) * (1f - printIndex * 0.08f);
            for (int i = 0; i < pixels.Length; i++)
            {
                Color color = pixels[i];
                result.SetPixel(i % result.width, i / result.width, new Color(
                    Mathf.Lerp(0.96f, color.r, strength),
                    Mathf.Lerp(0.94f, color.g, strength),
                    Mathf.Lerp(0.88f, color.b, strength),
                    Mathf.Lerp(0.75f, color.a, strength)
                ));
            }
            result.Apply();
            return result;
        }
    }
}
