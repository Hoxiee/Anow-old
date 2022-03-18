using System.Collections.Generic;
using System.Linq;
using Game.Scripts.Core.Settings;
using UnityEngine;

namespace Game.Scripts.Core.Localization
{
    public class GameLocalization : MonoBehaviour
    {
        public static GameLocalization Instance { get; private set; }
        
        [SerializeField] private List<LocaleSO> languages = new List<LocaleSO>();

        public LocaleSO CurrentLanguage { get; private set; }
        public List<LocaleSO> Languages { get; private set; }

        private void Awake()
        {
            if (Languages == null && Instance == false)
            {
                Languages = languages;

                Instance = this;
                DontDestroyOnLoad(Instance);
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            if (Languages.Count > 0)
            {
                OnLanguageUpdated();
            }

            GameConfig.Settings.LanguageUpdated += OnLanguageUpdated;
        }

        private void OnDestroy()
        {
            GameConfig.Settings.LanguageUpdated -= OnLanguageUpdated;
        }

        public static List<string> GetAvailableLanguages()
        {
            return Instance.Languages.Select(locale => locale.LanguageName).ToList();
        }

        public static string GetLocalizedString(string key)
        {
            return Instance.CurrentLanguage != null
                ? Instance.CurrentLanguage.GetString(key)
                : null;
        }

        private void OnLanguageUpdated()
        {
            var langList = GetAvailableLanguages();

            CurrentLanguage = langList.Count > 0
                ? langList.Contains(GameConfig.Settings.Language)
                    ? Languages.Find(locale => locale.LanguageName == GameConfig.Settings.Language)
                    : Languages[0]
                : null;
        }
    }
}