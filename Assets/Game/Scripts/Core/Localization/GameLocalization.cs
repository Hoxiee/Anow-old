using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Scripts.Core.Settings;
using Game.Scripts.Core.Tools;
using UnityEngine;

namespace Game.Scripts.Core.Localization
{
    public class GameLocalization : MonoBehaviour
    {
        internal static GameLocalization Instance { get; private set; }

        internal static Language CurrentLanguage { get; private set; }
        internal static List<Language> Languages { get; } = new List<Language>();

        private const string DefaultLanguage = "English";

        private void Awake()
        {
            if (Instance == false)
            {
                Instance = this;
                DontDestroyOnLoad(Instance);
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            LoadLanguages(false);

            if (Languages.Count > 0)
            {
                GameConfig.Settings.LanguageUpdated += OnLanguageUpdated;
            }
        }

        private void OnDestroy()
        {
            GameConfig.Settings.LanguageUpdated -= OnLanguageUpdated;
        }

        public static List<string> GetAvailableLanguageNames()
        {
            return Languages.Select(locale => locale.Name).ToList();
        }

        public static string GetLocalizedString(string key)
        {
            var value = 
                CurrentLanguage.GetString(key) ?? 
                Languages.Find(lang => lang.Name == DefaultLanguage).GetString(key);

            return value;
        }

        private static void OnLanguageUpdated()
        {
            var languageIndex = GetAvailableLanguageNames().Contains(GameConfig.Settings.Language)
                ? Languages.FindIndex(lang => lang.Name == GameConfig.Settings.Language)
                : Languages.FindIndex(lang => lang.Name == DefaultLanguage);
            
            if (Languages[languageIndex].Keys.Count == 0)
            {
                var language = Languages[languageIndex];
                language.LoadKeys();
                Languages[languageIndex] = language;
            }
            
            CurrentLanguage = Languages[languageIndex];
        }

        private static void LoadLanguages(bool loadKeys = true)
        {
            foreach (var langFile in new DirectoryInfo(Path.Combine(Application.streamingAssetsPath, "Localization"))
                .GetFiles("*.yaml"))
            {
                var lang = LoadLanguage(langFile, loadKeys);

                Languages.Add(lang);
            }
        }

        private static Language LoadLanguage(FileInfo langFile, bool loadKeys = true)
        {
            var loadedLanguage = new Language(Path.GetFileNameWithoutExtension(langFile.Name), langFile.FullName);

            if (loadKeys || loadedLanguage.Name == GameConfig.Settings.Language || loadedLanguage.Name == DefaultLanguage)
            {
                loadedLanguage.LoadKeys();
            }

            return loadedLanguage;
        }

        public struct Language
        {
            public string Name { get; }
            public Dictionary<string, string> Keys { get; private set; }

            private readonly string _languageFilePath;

            public Language(string name, string languageFilePath)
            {
                Name = name;
                Keys = new Dictionary<string, string>();
                
                _languageFilePath = languageFilePath;
            }

            public void LoadKeys()
            {
                if (string.IsNullOrEmpty(_languageFilePath)) return;
                
                Keys = YamlDeserializer
                    .TryDeserialize<Dictionary<string, string>>(new FileInfo(_languageFilePath).OpenText());
            }

            public string GetString(string key)
            {
                var value = Keys.ContainsKey(key) ? Keys[key] : null;
                
                #if UNITY_EDITOR
                if (value == null)
                {
                    Debug.LogWarning($"[{Name}] Key <color=yellow>{key}</color> cannot exists");
                }
                #endif

                return value;
            }
        }
    }
}