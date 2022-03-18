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
        public static GameLocalization Instance { get; private set; }

        public Language CurrentLanguage { get; private set; }
        public List<Language> Languages { get; } = new List<Language>();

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
            
            if (Instance.Languages.Count > 0)
            {
                OnLanguageUpdated();
                
                GameConfig.Settings.LanguageUpdated += OnLanguageUpdated;
            }
        }

        private void OnDestroy()
        {
            GameConfig.Settings.LanguageUpdated -= OnLanguageUpdated;
        }

        public static List<string> GetAvailableLanguageNames()
        {
            return Instance.Languages.Select(locale => locale.Name).ToList();
        }

        public static string GetLocalizedString(string key)
        {
            return Instance.CurrentLanguage.GetString(key);
        }

        private void OnLanguageUpdated()
        {
            var language = GetAvailableLanguageNames().Contains(GameConfig.Settings.Language)
                ? Languages.Find(lang => lang.Name == GameConfig.Settings.Language)
                : Languages.Find(lang => lang.Name == "English");

            Debug.LogWarning(language.Name);

            if (language.Keys.Count == 0)
            {
                language.LoadKeys();
            }

            Instance.CurrentLanguage = language;
        }

        private static void LoadLanguages(bool loadKeys = true)
        {
            foreach (var langFile in new DirectoryInfo(Path.Combine(Application.streamingAssetsPath, "Localization"))
                .GetFiles("*.yaml"))
            {
                var lang = LoadLanguage(langFile, loadKeys);

                Instance.Languages.Add(lang);
            }
        }

        private static Language LoadLanguage(FileInfo langFile, bool loadKeys = true)
        {
            var loadedLanguage = new Language(Path.GetFileNameWithoutExtension(langFile.Name), langFile.FullName);

            if (loadKeys)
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
                
                Keys = YamlDeserializer.TryDeserialize<Dictionary<string, string>>(
                    new FileInfo(_languageFilePath).OpenText());
            }

            public string GetString(string key)
            {
                var value = Keys.ContainsKey(key) ? Keys[key] : null;
                
                #if UNITY_EDITOR
                if (value == null)
                {
                    Debug.LogWarning($"Key <color=yellow>{key}</color> cannot exists");
                }
                #endif
                
                return value;
            }
        }
    }
}