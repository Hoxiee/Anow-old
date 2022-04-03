using System;
using System.IO;
using System.Linq;
using Game.Scripts.Core.Localization;
using UnityEngine;

namespace Game.Scripts.Core.Settings
{
    public class GameConfig : MonoBehaviour
    {
        private static GameConfig _instance;
        
        #region GAME CONFIG
        internal static string DefaultLanguage => "english".ToLower();
        internal static float DefaultSpeedModifier => 10f;
        internal static float DefaultDashingTime => 0.2f;
        internal static float DefaultAnimationFramerate => 8f;
        
#if UNITY_STANDALONE
        internal static string ModFolder => Path.Combine(Application.dataPath, "Mods");
#elif UNITY_ANDROID
        internal static string ModFolder => Path.Combine(Application.persistentDataPath, "Mods");
#endif
        #endregion

        private void Awake()
        {
            if (_instance == false)
            {
                _instance = this;
                transform.SetParent(null);
                DontDestroyOnLoad(_instance);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        private void Start()
        {
            InitSettings();
        }

        private static void InitSettings()
        {
            Settings.SetLanguage(PlayerPrefs.GetString("Settings.Language", DefaultLanguage));
            Settings.SetDiscordRichPresence(PlayerPrefs.GetInt("Settings.DiscordRP", 1) != 0);
            Settings.SetFPSCounter(PlayerPrefs.GetInt("Settings.FPSCounter", 0) != 0);
            Settings.SetVSync(PlayerPrefs.GetInt("Settings.VSync", 0) != 0);
            Settings.SetFPS(PlayerPrefs.GetInt("Settings.FPS", 60));
        }

        internal static class Settings
        {
            internal static Action LanguageUpdated, DiscordRPUpdated, FPSCounterUpdated;
            internal static Action ResolutionUpdated, ScreenModeUpdated, VSyncUpdated, FPSUpdated;

            #region GAME
            
            internal static string Language { get; private set; }
            internal static bool DiscordRichPresence { get; private set; }
            internal static bool FPSEnabled { get; private set; }

            #endregion

            #region VIDEO
            
            internal static bool VSync { get; private set; }

            #endregion

            internal static void SetLanguage(string lang)
            {
                lang = GameLocalization.Languages.Find(language => language.Name == lang).Name.ToLower();

                Language = string.IsNullOrEmpty(lang)
                    ? "english"
                    : lang;

                PlayerPrefs.SetString("Settings.Language", Language);

                LanguageUpdated?.Invoke();
            }

            internal static void SetDiscordRichPresence(bool enabled)
            {
                DiscordRichPresence = enabled;

                PlayerPrefs.SetInt("Settings.DiscordRP", DiscordRichPresence ? 1 : 0);
                
                DiscordRPUpdated?.Invoke();
            }

            internal static void SetFPSCounter(bool enabled)
            {
                FPSEnabled = enabled;

                PlayerPrefs.SetInt("Settings.FPSCounter", FPSEnabled ? 1 : 0);
                
                FPSCounterUpdated?.Invoke();
            }

            internal static void SetScreenResolution(int width, int height)
            {
                Screen.SetResolution(width, height, Screen.fullScreen);

                ResolutionUpdated?.Invoke();
            }

            internal static void SetFullScreen(bool fullscreen)
            {
                if (fullscreen)
                {
                    var lastResolution = Screen.resolutions.Last();
                    Screen.SetResolution(lastResolution.width, lastResolution.height, true);
                }
                else
                {
                    Screen.SetResolution(Screen.width, Screen.height, false);
                }

                ScreenModeUpdated?.Invoke();
            }

            internal static void SetVSync(bool enabled)
            {
                VSync = enabled;

                QualitySettings.vSyncCount = VSync ? 1 : 0;
                
                PlayerPrefs.SetInt("Settings.VSync", QualitySettings.vSyncCount);
                
                VSyncUpdated?.Invoke();
            }

            internal static void SetFPS(int fps)
            {
                Application.targetFrameRate = fps > 14 && fps < 1000 ? fps : 60;

                PlayerPrefs.SetInt("Settings.FPS", Application.targetFrameRate);
                
                FPSUpdated?.Invoke();
            }
        }
    }
}