using Game.Scripts.Core.Settings;
using Game.Scripts.UI.Base;
using Game.Scripts.UI.Base.Components;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.SettingsUI
{
    public class SettingsMenu : Menu
    {
        [Header("General")]
        [SerializeField] private ControlBarWithTabs controlBar;
        [SerializeField] private Button buttonBackMenu;

        [Header("Settings")]
        [SerializeField] private SettingsGame _game;

        private MenuManager _menuManager;
        
        private void Awake()
        {
            _menuManager = FindObjectOfType<MenuManager>();
            
            _game.Enable();
        }

        private void OnDestroy()
        {
            _game.Disable();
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

            public void Enable()
            {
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
                #endregion
            }

            public void Disable()
            {
#if UNITY_STANDALONE
                discordRP.onValueChanged.RemoveListener(GameConfig.Settings.SetDiscordRichPresence);
#endif

                counterFPS.onValueChanged.RemoveListener(GameConfig.Settings.SetFPSCounter);
            }
        }

        [System.Serializable]
        private class SettingsMods
        {
            [SerializeField] private Dropdown language;

            public void Enable()
            {
                
            }
            
            public void Disable()
            {
                
            }
        }
    }
}
