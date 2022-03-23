using Game.Scripts.Core.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.Core.Localization
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Text))]
    public class LocalizedText : MonoBehaviour
    {
        [SerializeField] private string key;
        [Space]
        [SerializeField] private TextType textType;
        
        private Text _text;

        private void Awake()
        {
            _text = GetComponent<Text>();

            GameConfig.Settings.LanguageUpdated += Localize;
        }

        private void OnEnable()
        {
            Localize();
        }

        private void OnDestroy()
        {
            GameConfig.Settings.LanguageUpdated -= Localize;
        }

        public void ChangeKey(string newKey)
        {
            key = newKey;
            
            Localize();
        }

        private void Localize()
        {
            var value = GameLocalization.GetLocalizedString(key);
            if (string.IsNullOrEmpty(value) == false)
            {
                _text.text = textType switch
                {
                    TextType.Lower => value.ToLowerInvariant(),
                    TextType.Upper => value.ToUpperInvariant(),
                    _ => value
                };
            }
        }

        private enum TextType
        {
            Normal,
            Lower,
            Upper
        }
    }
}