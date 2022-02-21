using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Game.Scripts.Core.Settings
{
    public static class GameConfig
    {
        #region GAME CONFIG
        internal static List<string> AllLanguages => new List<string> {"en", "ru"};
        internal static string DefaultLanguage => "en";
        internal static string DefaultDataPackFolder => Path.Combine(
            Application.platform == RuntimePlatform.Android
                ? Application.persistentDataPath
                : Application.dataPath,
            "Datapacks");
        internal static float DefaultSpeedModifier => 10f;
        internal static float DefaultDashingTime => 0.2f;
        internal static float DefaultAnimationFramerate => 8f;
        #endregion

        internal static class Settings
        {
            internal static Action LanguageUpdated, DataPackFolderUpdated, DiscordRichPresenceUpdated, FPSCounterUpdated;
            
            internal static string Language { get; private set; } = DefaultLanguage;
            internal static string DataPackFolder { get; private set; } = DefaultDataPackFolder;
            internal static bool DiscordRichPresence { get; private set; } = true;
            internal static bool FPSEnabled { get; private set; } = true;

            internal static void SetLanguage(string lang)
            {
                Language = AllLanguages.Contains(lang)
                    ? lang
                    : DefaultLanguage;

                LanguageUpdated?.Invoke();
            }

            internal static void SetDataPackFolder(string path)
            {
                // TODO: Add auto-selection relative or absolute path.
                var regex = new Regex(@"^(([a-zA-Z]{1}:[\\/]{1,2})?[\\/\w\s]*?)\s*$");
                var matched = regex.Match(path);

                DataPackFolder = !matched.Success
                    ? DefaultDataPackFolder
                    : matched.Groups[2].Success
                        ? matched.Value
                        : Path.Combine(Application.dataPath, matched.Value);

                DataPackFolderUpdated?.Invoke();
            }

            internal static void SetDiscordRichPresence(bool enabled)
            {
                DiscordRichPresence = enabled;

                DiscordRichPresenceUpdated?.Invoke();
            }

            internal static void SetFPSCounter(bool enabled)
            {
                FPSEnabled = enabled;

                FPSCounterUpdated?.Invoke();
            }
        }
    }
}