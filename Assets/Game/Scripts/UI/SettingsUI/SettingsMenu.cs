using Game.Scripts.Core.Settings;
using Game.Scripts.UI.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.SettingsUI
{
    public class SettingsMenu : Menu
    {
        [SerializeField] private Toggle _toggleDiscordRichPresence;
        [SerializeField] private Toggle _toggleFPSCounter;

        private void OnEnable()
        {
            _toggleDiscordRichPresence.isOn = GameConfig.Settings.DiscordRichPresence;
            _toggleFPSCounter.isOn = GameConfig.Settings.FPSEnabled;
            
            _toggleDiscordRichPresence.onValueChanged.AddListener(GameConfig.Settings.SetDiscordRichPresence);
            _toggleFPSCounter.onValueChanged.AddListener(GameConfig.Settings.SetFPSCounter);
        }

        private void OnDisable()
        {
            _toggleDiscordRichPresence.onValueChanged.RemoveListener(GameConfig.Settings.SetDiscordRichPresence);
            _toggleFPSCounter.onValueChanged.RemoveListener(GameConfig.Settings.SetFPSCounter);
        }
    }
}
