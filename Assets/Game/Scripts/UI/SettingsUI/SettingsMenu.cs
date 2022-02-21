using System;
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
        
        [Header("Settings Game")]
        [SerializeField] private Toggle discordRP;
        [SerializeField] private Toggle counterFPS;

        private MenuManager _menuManager;
        
        private void Awake()
        {
            _menuManager = FindObjectOfType<MenuManager>();
            
#if UNITY_STANDALONE
            discordRP.isOn = GameConfig.Settings.DiscordRichPresence;
            discordRP.onValueChanged.AddListener(GameConfig.Settings.SetDiscordRichPresence);
#else
            Destroy(_toggleDiscordRichPresence.transform.parent.gameObject);
#endif
            
            counterFPS.isOn = GameConfig.Settings.FPSEnabled;
            counterFPS.onValueChanged.AddListener(GameConfig.Settings.SetFPSCounter);
        }

        private void OnDestroy()
        {
#if UNITY_STANDALONE
            discordRP.onValueChanged.RemoveListener(GameConfig.Settings.SetDiscordRichPresence);
#endif

            counterFPS.onValueChanged.RemoveListener(GameConfig.Settings.SetFPSCounter);
        }

        private void OnEnable()
        {
            buttonBackMenu.interactable = _menuManager != null && _menuManager.HasLast();
        }

        public void Button_Back()
        {
            _menuManager.ShowLast();
        }
    }
}
