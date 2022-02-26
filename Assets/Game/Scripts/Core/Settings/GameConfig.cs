using System;
using System.IO;
using Game.Scripts.Core.Localization;
using UnityEngine;

namespace Game.Scripts.Core.Settings
{
    public static class GameConfig
    {
        #region GAME CONFIG
        internal static float DefaultSpeedModifier => 10f;
        internal static float DefaultDashingTime => 0.2f;
        internal static float DefaultAnimationFramerate => 8f;
        #endregion

        internal static class Settings
        {
            internal static Action LanguageUpdated, DiscordRPUpdated, FPSCounterUpdated;

            internal static string ModFolder { get; } = Path.Combine(
                Application.platform == RuntimePlatform.Android
                    ? Application.persistentDataPath
                    : Application.dataPath,
                "Mods");
            internal static GameLocalization.Locale Language { get; private set; } = GameLocalization.Locale.Ru;
            internal static bool DiscordRichPresence { get; private set; } = true;
            internal static bool FPSEnabled { get; private set; } = true;

            internal static void SetLanguage(GameLocalization.Locale lang)
            {
                Language = lang;
                
                LanguageUpdated?.Invoke();
            }
            
            internal static void SetDiscordRichPresence(bool enabled)
            {
                DiscordRichPresence = enabled;

                DiscordRPUpdated?.Invoke();
            }

            internal static void SetFPSCounter(bool enabled)
            {
                FPSEnabled = enabled;

                FPSCounterUpdated?.Invoke();
            }
        }
    }
}