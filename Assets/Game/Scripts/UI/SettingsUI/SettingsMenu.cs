using System;
using System.Collections.Generic;
using System.Linq;
using Game.Scripts.Core.Localization;
using Game.Scripts.Core.MenuManagement;
using Game.Scripts.Core.Settings;
using Game.Scripts.UI.Base.Components;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.SettingsUI
{
    public class SettingsMenu : Menu
    {
        [Header("General")]
        [SerializeField] private TabGroup tabGroupHeader;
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

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                tabGroupHeader.SelectPreviousTab();
            }
            else if (Input.GetKeyDown(KeyCode.E))
            {
                tabGroupHeader.SelectNextTab();
            }
        }

        public void Button_Back()
        {
            _menuManager.ShowLast();
        }

        [System.Serializable]
        private class SettingsGame
        {
            [SerializeField] private Dropdown languages;
            [SerializeField] private Toggle counterFPS;
            [SerializeField] private Toggle discordRP;

            public void Enable()
            {
                if (GameLocalization.Instance.Languages != null && GameLocalization.Instance.Languages.Count > 0)
                {
                    languages.AddOptions(GameLocalization.GetAvailableLanguageNames());

                    languages.value = GameLocalization.Instance.Languages.FindIndex(lang =>
                        lang.Name == GameLocalization.Instance.CurrentLanguage.Name);
                }
                
                counterFPS.isOn = GameConfig.Settings.FPSEnabled;
                
#if UNITY_STANDALONE
                discordRP.isOn = GameConfig.Settings.DiscordRichPresence;
                discordRP.onValueChanged.AddListener(GameConfig.Settings.SetDiscordRichPresence);
#else
                Destroy(discordRP.transform.parent.gameObject);
#endif
                
                languages.onValueChanged.AddListener(SetLanguageById);
                counterFPS.onValueChanged.AddListener(GameConfig.Settings.SetFPSCounter);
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
#if UNITY_STANDALONE
            [SerializeField] private Dropdown dropdownDisplayModes;
            [SerializeField] private Dropdown dropdownResolutions;
            [SerializeField] private Toggle toggleVSync;
            [SerializeField] private Dropdown dropdownFPS;

            private List<Resolution> _resolutions;
#endif
            public void Enable()
            {
#if UNITY_STANDALONE
                dropdownDisplayModes.options.Clear();
                dropdownResolutions.options.Clear();

                _resolutions = Screen.resolutions.Reverse().ToList();

                dropdownDisplayModes.AddOptions(new List<string> {"Windowed", "Fullscreen"});
                dropdownResolutions.AddOptions(_resolutions.Select(res => $"{res.width}x{res.height}").ToList());

                dropdownDisplayModes.value = Screen.fullScreen ? 1 : 0;
                dropdownResolutions.value = _resolutions.FindIndex(res =>
                    res.width == Screen.currentResolution.width &&
                    res.height == Screen.currentResolution.height);

                dropdownResolutions.interactable = !Screen.fullScreen;

                dropdownDisplayModes.onValueChanged.AddListener(SetDisplayModeById);
                dropdownResolutions.onValueChanged.AddListener(SetResolutionById);
#else
                Destroy(dropdownDisplayModes.transform.parent.gameObject);
                Destroy(dropdownResolutions.transform.parent.gameObject);
#endif

                toggleVSync.isOn = GameConfig.Settings.VSync;
                dropdownFPS.value = dropdownFPS.options.FindIndex(fps => 
                    fps.text == Application.targetFrameRate.ToString());
                
                toggleVSync.onValueChanged.AddListener(GameConfig.Settings.SetVSync);
                dropdownFPS.onValueChanged.AddListener(SetFPS);
            }

            public void Disable()
            {
#if UNITY_STANDALONE
                dropdownDisplayModes.onValueChanged.RemoveListener(SetDisplayModeById);
                dropdownResolutions.onValueChanged.RemoveListener(SetResolutionById);
#endif
                toggleVSync.onValueChanged.RemoveListener(GameConfig.Settings.SetVSync);
                dropdownFPS.onValueChanged.RemoveListener(SetFPS);
            }

#if UNITY_STANDALONE
            private void SetResolutionById(int id)
            {
                GameConfig.Settings.SetScreenResolution(_resolutions[id].width, _resolutions[id].height);
            }

            private void SetDisplayModeById(int id)
            {
                var fullscreen = dropdownDisplayModes.value == 1;

                dropdownResolutions.interactable = !fullscreen;

                if (fullscreen)
                {
                    dropdownResolutions.value = 0;
                }

                GameConfig.Settings.SetFullScreen(fullscreen);
            }
#endif

            private void SetFPS(int id)
            {
                GameConfig.Settings.SetFPS(int.Parse(dropdownFPS.options[id].text));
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
