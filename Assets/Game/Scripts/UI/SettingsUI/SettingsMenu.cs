using Game.Scripts.Core.Localization;
using Game.Scripts.Core.Settings;
using Game.Scripts.UI.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.SettingsUI
{
    public class SettingsMenu : Menu
    {
        [Header("General")]
        [SerializeField] private Button buttonBackMenu;

        [Header("Settings")]
        [SerializeField] private SettingsGame _gameSettings;

        private MenuManager _menuManager;

        private void Awake()
        {
            _menuManager = FindObjectOfType<MenuManager>();
            
            _gameSettings.Enable();
        }

        private void OnDestroy()
        {
            _gameSettings.Disable();
        }

        private void OnEnable()
        {
            buttonBackMenu.interactable = _menuManager != null && _menuManager.HasLast();
        }

        public void Button_Back()
        {
            _menuManager.ShowLast();
        }

        [System.Serializable]
        private class SettingsGame
        {
            [SerializeField] private Toggle discordRP;
            [SerializeField] private Toggle counterFPS;
            [SerializeField] private Dropdown languages;

            public void Enable()
            {
                if (GameLocalization.Languages != null && GameLocalization.Languages.Count > 0)
                {
                    languages.AddOptions(GameLocalization.GetAvailableLanguages());

                    languages.value = GameLocalization.Languages
                        .FindIndex(locale => locale == GameLocalization.CurrentLanguage);
                }

                #region Toggles
#if UNITY_STANDALONE
                discordRP.isOn = GameConfig.Settings.DiscordRichPresence;
#else
                discordRP.isOn = false;
                Destroy(discordRP.transform.parent.gameObject);
#endif
                counterFPS.isOn = GameConfig.Settings.FPSEnabled;
                #endregion

                #region Actions
#if UNITY_STANDALONE
                discordRP.onValueChanged.AddListener(GameConfig.Settings.SetDiscordRichPresence);
#endif
                counterFPS.onValueChanged.AddListener(GameConfig.Settings.SetFPSCounter);
                languages.onValueChanged.AddListener(SetLanguageById);
                #endregion
            }

            public void Disable()
            {
#if UNITY_STANDALONE
                discordRP.onValueChanged.RemoveListener(GameConfig.Settings.SetDiscordRichPresence);
#endif

                counterFPS.onValueChanged.RemoveListener(GameConfig.Settings.SetFPSCounter);
                languages.onValueChanged.RemoveListener(SetLanguageById);
            }

            private void SetLanguageById(int id)
            {
                GameConfig.Settings.SetLanguage(GameLocalization.Languages[id].LanguageName);
            }
        }

        [System.Serializable]
        private class SettingsMods
        {
            public void Enable()
            {
                
            }
            
            public void Disable()
            {
                
            }
        }
    }
}
