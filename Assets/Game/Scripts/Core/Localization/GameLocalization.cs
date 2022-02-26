using System.Collections.Generic;
using System.Linq;
using Game.Scripts.Core.Settings;
using UnityEngine;

namespace Game.Scripts.Core.Localization
{
    public class GameLocalization : MonoBehaviour
    {
        [SerializeField] private List<LocaleSO> languages = new List<LocaleSO>();

        public static LocaleSO CurrentLanguage { get; private set; }
        public static List<LocaleSO> Languages { get; private set; }

        private void Awake()
        {
            if (Languages != null)
            {
                Destroy(gameObject);
                return;
            }

            Languages = languages;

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
            return Languages.Select(locale => locale.LanguageName).ToList();
        }

        public static string GetLocalizedString(string key)
        {
            return CurrentLanguage != null
                ? CurrentLanguage.GetString(key)
                : null;
        }

        private static void OnLanguageUpdated()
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