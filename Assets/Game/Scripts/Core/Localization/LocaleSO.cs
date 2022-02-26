using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.Core.Localization
{
    [CreateAssetMenu(menuName = "Anow/Localization/Locale", fileName = "Locale", order = 0)]
    public class LocaleSO : ScriptableObject
    {
        [SerializeField] private GameLocalization.Locale languageLocale;
        [SerializeField] private string languageName;
        [SerializeField] private List<LocaleItem> keys;

        public GameLocalization.Locale LanguageLocale => languageLocale;
        public string LanguageName => languageName;

        public string GetString(string key)
        {
            return keys.Find(locale => locale.Key == key).Value;
        }
        
        [System.Serializable]
        public struct LocaleItem
        {
            [SerializeField] private string key;
            [SerializeField] private string value;

            public string Key => key;
            public string Value => value;
        }
    }
}