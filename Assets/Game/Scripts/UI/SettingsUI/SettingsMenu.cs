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

        private void Awake()
        {
#if UNITY_STANDALONE
            _toggleDiscordRichPresence.isOn = GameConfig.Settings.DiscordRichPresence;
            _toggleDiscordRichPresence.onValueChanged.AddListener(GameConfig.Settings.SetDiscordRichPresence);
#else
            Destroy(_toggleDiscordRichPresence.transform.parent.gameObject);
#endif
            
            _toggleFPSCounter.isOn = GameConfig.Settings.FPSEnabled;
            _toggleFPSCounter.onValueChanged.AddListener(GameConfig.Settings.SetFPSCounter);
        }

        private void OnDestroy()
        {
#if UNITY_STANDALONE
            _toggleDiscordRichPresence.onValueChanged.RemoveListener(GameConfig.Settings.SetDiscordRichPresence);
#endif
            
            _toggleFPSCounter.onValueChanged.RemoveListener(GameConfig.Settings.SetFPSCounter);
        }
    }
}
