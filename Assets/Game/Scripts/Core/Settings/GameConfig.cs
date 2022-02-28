using System;
using System.IO;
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

            #region GAME
            
            internal static string ModFolder { get; } = Path.Combine(Application.platform == RuntimePlatform.Android 
                    ? Application.persistentDataPath
                    : Application.dataPath,
                "Mods");
            internal static string Language { get; private set; } = "English";
            internal static bool DiscordRichPresence { get; private set; } = true;
            internal static bool FPSEnabled { get; private set; } = true;
            
            #endregion

            #region VIDEO

            

            #endregion

            internal static void SetLanguage(string lang)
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