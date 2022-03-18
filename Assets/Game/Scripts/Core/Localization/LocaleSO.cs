using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.Core.Localization
{
    [CreateAssetMenu(menuName = "Anow/Localization/Locale", fileName = "Locale", order = 0)]
    public class LocaleSOs : ScriptableObject
    {
        [SerializeField] private string languageName;
        [SerializeField] private List<LocaleItem> keys;

        public string LanguageName => languageName;
        public List<LocaleItem> Items => keys;

        public void AddItem(string key, string value)
        {
            keys.Add(new LocaleItem(key, value));
        }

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

            public LocaleItem(string newKey, string newValue)
            {
                key = newKey;
                value = newValue;
            }
        }
    }
}