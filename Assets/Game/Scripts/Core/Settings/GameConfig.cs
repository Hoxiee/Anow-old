using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Game.Scripts.Core.Settings
{
    public static class GameConfig
    {
        #region GAME SETTINGS
        // Language
        internal static string Language { get; private set; } = DefaultLanguage;
        // DataPacks 
        internal static string DataPackFolder { get; private set; } = DefaultDataPackFolder;
        #endregion
        
        #region GAME CONFIG
        internal static List<string> AllLanguages => new List<string> { "en", "ru" };
        internal static string DefaultLanguage => "en";
        internal static string DefaultDataPackFolder => Path.Combine(Application.dataPath, "Datapacks");
        internal static float DefaultFramerate => 5f;
        internal static float DefaultSpeedModifier => 10f;
        internal static float DefaultDashingTime => .2f;
        internal static float DefaultCooldownDash => .5f;
        internal static float DefaultCooldownDefenceRegeneration => 3f;
        #endregion

        internal static void SetLanguage(string lang)
        {
            Language = AllLanguages.Contains(lang)
                ? lang
                : DefaultLanguage;
        }

        internal static void SetDataPackFolder(string path)
        {
            // TODO: Add auto-selection relative to absolute path.
            var regex = new Regex(@"^(([a-zA-Z]{1}:[\\/]{1,2})?[\\/\w\s]*?)\s*$");
            var matched = regex.Match(path);
            
            DataPackFolder = !matched.Success 
                ? DefaultDataPackFolder
                : matched.Groups[2].Success
                    ? matched.Value
                    : Path.Combine(Application.dataPath, matched.Value);
        }
    }
}