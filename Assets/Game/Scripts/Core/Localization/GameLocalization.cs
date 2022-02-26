using System;
using System.Collections.Generic;
using System.Linq;
using Game.Scripts.Core.Settings;
using UnityEngine;
using YamlDotNet.Serialization;

namespace Game.Scripts.Core.Localization
{
    public class GameLocalization : MonoBehaviour
    {
        [SerializeField] private List<LocaleSO> languages;

        public static LocaleSO CurrentLanguage { get; private set; }
        public static List<LocaleSO> Languages { get; private set; }

        private void Awake()
        {
            Languages = languages;
            
            OnLanguageUpdated();

            GameConfig.Settings.LanguageUpdated += OnLanguageUpdated;
        }

        private void OnDestroy()
        {
            GameConfig.Settings.LanguageUpdated -= OnLanguageUpdated;
        }

        public static void AddLanguage(LocaleSO locale)
        {
            Languages.Add(locale);
        }
        
        public static void RemoveLanguage(LocaleSO locale)
        {
            Languages.Remove(locale);
        }

        public static List<string> GetAvailableLanguages()
        {
            return Languages.Select(locale => locale.LanguageName).ToList();
        }

        public static string GetLocalizedString(string key)
        {
            return CurrentLanguage.GetString(key);
        }

        private void OnLanguageUpdated()
        {
            // CurrentLanguage = Languages.Find(locale => locale.LanguageLocale == GameConfig.Settings.Language);
            CurrentLanguage = Languages.Find(locale => locale.LanguageName == GameConfig.Settings.Language);
        }

        public enum Locale
        {
            [YamlMember(Alias = "en")]
            En,
            [YamlMember(Alias = "ru")]
            Ru,
        }
    }
}