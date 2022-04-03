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
        private static GameLocalization _instance;

        internal static Language CurrentLanguage { get; private set; }
        internal static List<Language> Languages { get; } = new List<Language>();

        private void Awake()
        {
            if (_instance == false)
            {
                _instance = this;
                transform.SetParent(null);
                DontDestroyOnLoad(_instance);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
            
            LoadLanguages(false);
            
            GameConfig.Settings.LanguageUpdated += OnLanguageUpdated;
        }
        
        private void OnDestroy()
        {
            GameConfig.Settings.LanguageUpdated -= OnLanguageUpdated;
        }

        public static List<string> GetAvailableLanguageNames()
        {
            return Languages.Select(lang => lang.Name).ToList();
        }

        public static string GetLocalizedString(string key)
        {
            var value = CurrentLanguage.Keys.ContainsKey(key)
                ? CurrentLanguage.GetString(key)
                : Languages.Find(lang => lang.Name == GameConfig.DefaultLanguage).GetString(key);

            return value;
        }

        private static void OnLanguageUpdated()
        {
            var languageIndex = Languages.Select(lang => lang.Name).Contains(GameConfig.Settings.Language)
                ? Languages.FindIndex(lang => lang.Name == GameConfig.Settings.Language)
                : Languages.FindIndex(lang => lang.Name == GameConfig.DefaultLanguage);
            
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

            if (loadKeys || loadedLanguage.Name == GameConfig.Settings.Language ||
                loadedLanguage.Name == GameConfig.DefaultLanguage)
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
                Name = name.ToLower();
                Keys = new Dictionary<string, string>();
                
                _languageFilePath = languageFilePath;
            }

            public void LoadKeys()
            {
                if (string.IsNullOrEmpty(_languageFilePath)) return;
                
                Keys = YamlDeserializer
                    .TryDeserialize<Dictionary<string, string>>(new FileInfo(_languageFilePath).OpenText());
                
                #if UNITY_EDITOR && _debugMode == true
                Debug.Log($"[<color=lime>LOCALIZATION</color>] Loaded keys - <color=yellow>{Name}</color>");
                #endif
            }

            public string GetString(string key)
            {
                var value = Keys != null 
                    ? Keys.ContainsKey(key) 
                        ? Keys[key] 
                        : null 
                    : null;
                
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