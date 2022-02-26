using Game.Scripts.Core.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.Core.Localization
{
    [RequireComponent(typeof(Text))]
    public class LocalizedText : MonoBehaviour
    {
        [SerializeField] private string key;
        
        private Text _text;

        private void Awake()
        {
            _text = GetComponent<Text>();

            GameConfig.Settings.LanguageUpdated += Localize;
        }

        private void Start()
        {
            Localize();
        }

        private void OnDestroy()
        {
            GameConfig.Settings.LanguageUpdated -= Localize;
        }

        private void Localize()
        {
            if (string.IsNullOrEmpty(GameLocalization.GetLocalizedString(key)) == false)
            {
                _text.text = GameLocalization.GetLocalizedString(key);
            }
        }
    }
}