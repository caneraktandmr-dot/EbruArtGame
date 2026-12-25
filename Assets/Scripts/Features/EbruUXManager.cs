using System.Collections.Generic;
using UnityEngine;

namespace EbruArtGame.Features
{
    /// <summary>
    /// Small built-in audio, theme and localization layer. Audio clips are generated locally;
    /// no external media or network service is required.
    /// </summary>
    [DisallowMultipleComponent]
    public class EbruUXManager : MonoBehaviour
    {
        public string language = "en";
        public string theme = "dark";
        public bool muted;
        [Range(0f, 1f)] public float volume = 0.8f;

        private AudioSource effectsSource;
        private AudioSource musicSource;
        private readonly Dictionary<string, AudioClip> clipCache = new Dictionary<string, AudioClip>();
        private Dictionary<string, Dictionary<string, string>> translations;

        private void Awake()
        {
            language = PlayerPrefs.GetString("EbruArtGame.Language", "en");
            theme = PlayerPrefs.GetString("EbruArtGame.Theme", "dark");
            muted = PlayerPrefs.GetInt("EbruArtGame.Muted", 0) == 1;
            volume = PlayerPrefs.GetFloat("EbruArtGame.Volume", 0.8f);
            translations = CreateTranslations();
            effectsSource = gameObject.AddComponent<AudioSource>();
            musicSource = gameObject.AddComponent<AudioSource>();
            effectsSource.playOnAwake = false;
            musicSource.playOnAwake = false;
            ApplyVolume();
        }

        public void SetLanguage(string code)
        {
            if (!translations.ContainsKey(code)) code = "en";
            language = code;
            PlayerPrefs.SetString("EbruArtGame.Language", code);
            PlayerPrefs.Save();
        }

        public string Translate(string key)
        {
            if (translations == null) translations = CreateTranslations();
            Dictionary<string, string> selected;
            string value;
            if (translations.TryGetValue(language, out selected) && selected.TryGetValue(key, out value)) return value;
            if (translations["en"].TryGetValue(key, out value)) return value;
            return key;
        }

        public void SetTheme(string themeName)
        {
            theme = themeName == "light" || themeName == "colorful" ? themeName : "dark";
            PlayerPrefs.SetString("EbruArtGame.Theme", theme);
            PlayerPrefs.Save();
        }

        public Color GetThemeBackground()
        {
            if (theme == "light") return new Color(0.96f, 0.95f, 0.91f);
            if (theme == "colorful") return new Color(0.16f, 0.10f, 0.24f);
            return new Color(0.055f, 0.065f, 0.08f);
        }

        public Color GetThemeAccent()
        {
            if (theme == "light") return new Color(0.15f, 0.35f, 0.55f);
            if (theme == "colorful") return new Color(1f, 0.45f, 0.75f);
            return new Color(0.35f, 0.75f, 0.95f);
        }

        public void SetVolume(float value)
        {
            volume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat("EbruArtGame.Volume", volume);
            ApplyVolume();
            PlayerPrefs.Save();
        }

        public void SetMuted(bool value)
        {
            muted = value;
            PlayerPrefs.SetInt("EbruArtGame.Muted", value ? 1 : 0);
            ApplyVolume();
            PlayerPrefs.Save();
        }

        public void PlayEffect(string effectName)
        {
            if (muted || volume <= 0f) return;
            AudioClip clip = GetClip(effectName);
            if (clip != null && effectsSource != null) effectsSource.PlayOneShot(clip, volume);
        }

        public void SetBackgroundMusic(bool enabled)
        {
            if (musicSource == null) return;
            if (!enabled || muted)
            {
                musicSource.Stop();
                return;
            }
            AudioClip clip = GetClip("music");
            if (clip == null) return;
            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.volume = volume * 0.35f;
            if (!musicSource.isPlaying) musicSource.Play();
        }

        private void ApplyVolume()
        {
            if (effectsSource != null) effectsSource.volume = muted ? 0f : volume;
            if (musicSource != null)
            {
                musicSource.volume = muted ? 0f : volume * 0.35f;
                if (muted) musicSource.Stop();
            }
        }

        private AudioClip GetClip(string effectName)
        {
            if (clipCache.ContainsKey(effectName)) return clipCache[effectName];
            const int sampleRate = 22050;
            const int seconds = 2;
            int count = sampleRate * seconds;
            float[] data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Clamp01(1f - t / seconds);
                float value = 0f;
                switch (effectName)
                {
                    case "water":
                        value = Mathf.Sin(2f * Mathf.PI * 170f * t) * 0.18f + (Random.value - 0.5f) * 0.08f;
                        break;
                    case "brush":
                        value = (Random.value - 0.5f) * 0.32f * envelope;
                        break;
                    case "paper":
                        value = (Random.value - 0.5f) * 0.22f * Mathf.Clamp01(1f - t * 2f);
                        break;
                    case "success":
                        value = Mathf.Sin(2f * Mathf.PI * (440f + 220f * t) * t) * 0.25f * envelope;
                        break;
                    default:
                        value = (Mathf.Sin(2f * Mathf.PI * 110f * t) + Mathf.Sin(2f * Mathf.PI * 165f * t)) * 0.08f * envelope;
                        break;
                }
                data[i] = value;
            }
            AudioClip clip = AudioClip.Create(effectName, count, 1, sampleRate, false);
            clip.SetData(data, 0);
            clipCache[effectName] = clip;
            return clip;
        }

        private static Dictionary<string, Dictionary<string, string>> CreateTranslations()
        {
            return new Dictionary<string, Dictionary<string, string>>
            {
                ["en"] = Rows("Gallery", "Education", "Score", "Achievements", "Shop", "Settings", "Save", "Dark", "Light"),
                ["tr"] = Rows("Galeri", "Eğitim", "Puan", "Başarımlar", "Dükkan", "Ayarlar", "Kaydet", "Koyu", "Açık"),
                ["ar"] = Rows("المعرض", "التعليم", "النتيجة", "الإنجازات", "المتجر", "الإعدادات", "حفظ", "داكن", "فاتح"),
                ["fa"] = Rows("گالری", "آموزش", "امتیاز", "دستاوردها", "فروشگاه", "تنظیمات", "ذخیره", "تیره", "روشن"),
                ["fr"] = Rows("Galerie", "Éducation", "Score", "Réussites", "Boutique", "Paramètres", "Enregistrer", "Sombre", "Clair"),
                ["it"] = Rows("Galleria", "Istruzione", "Punteggio", "Successi", "Negozio", "Impostazioni", "Salva", "Scuro", "Chiaro"),
                ["zh"] = Rows("画廊", "课程", "分数", "成就", "商店", "设置", "保存", "深色", "浅色"),
                ["ja"] = Rows("ギャラリー", "教育", "スコア", "実績", "ショップ", "設定", "保存", "ダーク", "ライト")
            };
        }

        private static Dictionary<string, string> Rows(params string[] values)
        {
            string[] keys = { "gallery", "education", "score", "achievements", "shop", "settings", "save", "dark", "light" };
            Dictionary<string, string> result = new Dictionary<string, string>();
            for (int i = 0; i < keys.Length; i++) result[keys[i]] = values[i];
            return result;
        }
    }
}
