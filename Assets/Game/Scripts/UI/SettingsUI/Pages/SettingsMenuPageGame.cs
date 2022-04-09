using Game.Scripts.Core.Localization;
using Game.Scripts.Core.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.SettingsUI.Pages
{
    public class SettingsMenuPageGame : MonoBehaviour
    {
        [SerializeField] private Dropdown dropdownLanguages;
        [SerializeField] private Toggle toggleFPSCounter;
        [SerializeField] private Toggle toggleDiscordRP;

        private void Awake()
        {
            InitLanguages();
            InitFpsCounter();
            InitDiscordRP();
        }

        private void InitLanguages()
        {
            if (GameLocalization.Languages != null && GameLocalization.Languages.Count > 0)
            {
                dropdownLanguages.AddOptions(GameLocalization.GetAvailableLanguageNames());

                dropdownLanguages.value = GameLocalization.Languages.FindIndex(lang =>
                    lang.Name == GameLocalization.CurrentLanguage.Name);
                
                dropdownLanguages.onValueChanged.AddListener(SetLanguageById);
            }

            static void SetLanguageById(int id)
            {
                GameConfig.Settings.SetLanguage(GameLocalization.Languages[id].Name);
            }
        }

        private void InitFpsCounter()
        {
            toggleFPSCounter.isOn = GameConfig.Settings.FPSEnabled;
            toggleFPSCounter.onValueChanged.AddListener(GameConfig.Settings.SetFPSCounter);
        }

        private void InitDiscordRP()
        {
#if UNITY_STANDALONE
            toggleDiscordRP.isOn = GameConfig.Settings.DiscordRichPresence;
            toggleDiscordRP.onValueChanged.AddListener(GameConfig.Settings.SetDiscordRichPresence);
#else
            Destroy(toggleDiscordRP.transform.parent.gameObject);
#endif
        }
    }
}