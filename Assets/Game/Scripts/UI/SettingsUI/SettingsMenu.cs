using System.Collections.Generic;
using System.Linq;
using Game.Scripts.Core.Localization;
using Game.Scripts.Core.MenuManagement;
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
        [SerializeField] private SettingsControl _controlSettings;
        [SerializeField] private SettingsVideo _videoSettings;
        [SerializeField] private SettingsSound _soundSettings;
        [SerializeField] private SettingsMods _modsSettings;

        private MenuManager _menuManager;

        private void Awake()
        {
            _menuManager = FindObjectOfType<MenuManager>();
            
            _gameSettings.Enable();
            _controlSettings.Enable();
            _videoSettings.Enable();
            _soundSettings.Enable();
            _modsSettings.Enable();
        }

        private void OnDestroy()
        {
            _gameSettings.Disable();
            _controlSettings.Disable();
            _videoSettings.Disable();
            _soundSettings.Disable();
            _modsSettings.Disable();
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
                if (GameLocalization.Instance.Languages != null && GameLocalization.Instance.Languages.Count > 0)
                {
                    languages.AddOptions(GameLocalization.GetAvailableLanguageNames());

                    languages.value = GameLocalization.Instance.Languages
                        .FindIndex(locale => locale.Name == GameLocalization.Instance.CurrentLanguage.Name);
                }
                

#if UNITY_STANDALONE
                discordRP.isOn = GameConfig.Settings.DiscordRichPresence;
#else
                Destroy(discordRP.transform.parent.gameObject);
#endif
                counterFPS.isOn = GameConfig.Settings.FPSEnabled;
                
                
#if UNITY_STANDALONE
                discordRP.onValueChanged.AddListener(GameConfig.Settings.SetDiscordRichPresence);
#endif
                counterFPS.onValueChanged.AddListener(GameConfig.Settings.SetFPSCounter);
                languages.onValueChanged.AddListener(SetLanguageById);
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
                GameConfig.Settings.SetLanguage(GameLocalization.Instance.Languages[id].Name);
            }
        }

        [System.Serializable]
        private class SettingsControl
        {
            public void Enable()
            {
                
            }
            
            public void Disable()
            {
                
            }
        }

        [System.Serializable]
        private class SettingsVideo
        {
            [SerializeField] private Dropdown dropdownDisplayModes;
            [SerializeField] private Dropdown dropdownResolutions;
            
            public void Enable()
            {
                var resolutionsString = Screen.resolutions
                    .Reverse()
                    .Select(resolution => $"{resolution.width}x{resolution.height}")
                    .ToList();
                dropdownResolutions.AddOptions(resolutionsString);
                dropdownResolutions.value = resolutionsString.FindIndex(res =>
                    res == $"{Screen.currentResolution.width}x{Screen.currentResolution.height}");
                
                // dropdownResolutions.onValueChanged.AddListener(SetResolutionById);
            }
            
            public void Disable()
            {
                // dropdownResolutions.onValueChanged.RemoveListener(SetResolutionById);
            }
        }

        [System.Serializable]
        private class SettingsSound
        {
            public void Enable()
            {
                
            }
            
            public void Disable()
            {
                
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
